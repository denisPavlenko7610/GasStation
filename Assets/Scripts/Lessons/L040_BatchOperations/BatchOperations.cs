// Урок 040. Массовые операции.
// Вместо цикла по одной сущности — один вызов на пачку: в разы быстрее и одна структурная перестройка.

using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace GasStation.Lessons.L040
{
    public struct Swarm : IComponentData { public Entity Prefab; public int Count; public bool Spawned; }
    public struct SwarmMember : IComponentData { }
    public struct Frozen : IComponentData { }

    [BurstCompile]
    public partial struct SwarmSpawnSystem : ISystem
    {
        public void OnCreate(ref SystemState state) => state.RequireForUpdate<Swarm>();

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            var swarm = SystemAPI.GetSingletonRW<Swarm>();
            if (swarm.ValueRO.Spawned)
                return;
            swarm.ValueRW.Spawned = true;
            var prefab = swarm.ValueRO.Prefab;
            int count = swarm.ValueRO.Count;

            // 1) Инстанцировать N копий за один вызов.
            var entities = state.EntityManager.Instantiate(prefab, count, Allocator.Temp);

            // 2) Добавить компонент всем из массива / по запросу за один вызов.
            state.EntityManager.AddComponent<SwarmMember>(entities);

            // 3) Выставить данные: цикл по SetComponentData без структурных изменений — дёшево.
            for (int i = 0; i < entities.Length; i++)
                state.EntityManager.SetComponentData(entities[i], LocalTransform.FromPosition(new float3(i % 100, 0f, i / 100)));

            // 4) По запросу: заморозить всех, удалить всех.
            var members = SystemAPI.QueryBuilder().WithAll<SwarmMember>().Build();
            state.EntityManager.AddComponent<Frozen>(members);
            // state.EntityManager.DestroyEntity(members);
        }
    }
}
