// Уроки 101–103 в коде: минимальная сетевая игра «кубики» (Netcode for Entities 6.6).
// Сцена L101_104_Netcode: Play → в одном процессе создаются ServerWorld и ClientWorld (bootstrap рядом),
// клиент подключается, шлёт RPC «в игру», сервер спавнит ghost-куб с владельцем; WASD двигает свой куб
// с предсказанием на клиенте. PlayMode Tools (Window > Multiplayer) — добавить тестовых клиентов и пинг.

using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.NetCode;
using Unity.Transforms;
using UnityEngine.InputSystem;

namespace GasStation.Lessons.Netcode
{
    // Ввод игрока: собирается на клиенте, приходит на сервер, доступен в предсказании обеих сторон (урок 103).
    public struct CubeInput : IInputComponentData
    {
        public int Horizontal;
        public int Vertical;
    }

    public struct NetCube : IComponentData { }

    public struct CubeSpawner : IComponentData
    {
        public Entity Prefab;
    }

    // RPC: клиент просит начать игру. Код сериализации генерирует пакет.
    public struct GoInGameRequest : IRpcCommand { }

    // ---- Клиент: подключились (есть NetworkId) → «в игру» + RPC серверу.
    [BurstCompile]
    [WorldSystemFilter(WorldSystemFilterFlags.ClientSimulation | WorldSystemFilterFlags.ThinClientSimulation)]
    public partial struct GoInGameClientSystem : ISystem
    {
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<CubeSpawner>();
            state.RequireForUpdate(SystemAPI.QueryBuilder().WithAll<NetworkId>().WithNone<NetworkStreamInGame>().Build());
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            var ecb = new EntityCommandBuffer(Allocator.Temp);
            foreach (var (_, connection) in SystemAPI.Query<RefRO<NetworkId>>().WithNone<NetworkStreamInGame>().WithEntityAccess())
            {
                ecb.AddComponent<NetworkStreamInGame>(connection);
                var request = ecb.CreateEntity();
                ecb.AddComponent<GoInGameRequest>(request);
                ecb.AddComponent(request, new SendRpcCommandRequest { TargetConnection = connection });
            }
            ecb.Playback(state.EntityManager);
        }
    }

    // ---- Сервер: получил RPC → соединение «в игре» + ghost-куб для этого игрока.
    [BurstCompile]
    [WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
    public partial struct GoInGameServerSystem : ISystem
    {
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<CubeSpawner>();
            state.RequireForUpdate(SystemAPI.QueryBuilder().WithAll<GoInGameRequest, ReceiveRpcCommandRequest>().Build());
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            var prefab = SystemAPI.GetSingleton<CubeSpawner>().Prefab;
            var ecb = new EntityCommandBuffer(Allocator.Temp);
            foreach (var (receive, requestEntity) in SystemAPI.Query<RefRO<ReceiveRpcCommandRequest>>().WithAll<GoInGameRequest>().WithEntityAccess())
            {
                var connection = receive.ValueRO.SourceConnection;
                ecb.AddComponent<NetworkStreamInGame>(connection);
                int networkId = SystemAPI.GetComponent<NetworkId>(connection).Value;

                // Спавн ghost'ов — только на сервере; клиенты получат их снапшотами (урок 101).
                var cube = ecb.Instantiate(prefab);
                ecb.SetComponent(cube, LocalTransform.FromPosition(new float3(networkId * 2f, 0.5f, 0f)));
                ecb.SetComponent(cube, new GhostOwner { NetworkId = networkId });
                // Ghost исчезнет вместе с соединением игрока.
                ecb.AppendToBuffer(connection, new LinkedEntityGroup { Value = cube });

                ecb.DestroyEntity(requestEntity); // RPC обработан
            }
            ecb.Playback(state.EntityManager);
        }
    }

    // ---- Клиент: ввод с клавиатуры → CubeInput своего куба (GhostOwnerIsLocal).
    [UpdateInGroup(typeof(GhostInputSystemGroup))]
    public partial class CubeInputSystem : SystemBase
    {
        protected override void OnCreate() => RequireForUpdate<NetCube>();

        protected override void OnUpdate()
        {
            var keyboard = Keyboard.current;
            int h = 0, v = 0;
            if (keyboard != null)
            {
                h = (keyboard.dKey.isPressed ? 1 : 0) - (keyboard.aKey.isPressed ? 1 : 0);
                v = (keyboard.wKey.isPressed ? 1 : 0) - (keyboard.sKey.isPressed ? 1 : 0);
            }

            foreach (var input in SystemAPI.Query<RefRW<CubeInput>>().WithAll<GhostOwnerIsLocal>())
                input.ValueRW = new CubeInput { Horizontal = h, Vertical = v };
        }
    }

    // ---- Обе стороны: движение в предсказании (урок 102). Simulate — включён только у тех ghost'ов,
    // которые надо симулировать в текущем тике (своя пересимуляция при откатах).
    [BurstCompile]
    [UpdateInGroup(typeof(PredictedSimulationSystemGroup))]
    public partial struct MoveCubeSystem : ISystem
    {
        public void OnCreate(ref SystemState state) => state.RequireForUpdate<NetCube>();

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            float dt = SystemAPI.Time.DeltaTime; // время тика, детерминировано
            foreach (var (input, transform) in SystemAPI.Query<RefRO<CubeInput>, RefRW<LocalTransform>>().WithAll<Simulate>())
            {
                float3 move = new float3(input.ValueRO.Horizontal, 0f, input.ValueRO.Vertical);
                transform.ValueRW.Position += math.normalizesafe(move) * 5f * dt;
            }
        }
    }
}
