// Урок 097. Паттерны: state machine на enableable-компонентах.
// Каждое состояние — enableable-компонент; включён ровно один. Job состояния видит только «своих»
// (параметр ref/in требует ВКЛЮЧЁННЫЙ компонент). Переход — ecb.SetComponentEnabled: без структурных изменений.
// Ловушка (проверено): в одной job нельзя одновременно `in Patrol` и `EnabledRefRW<Patrol>` —
// safety system считает это aliasing и бросает InvalidOperationException. Поэтому переходы через ECB.
// Альтернатива: enum-поле State + switch в одной job (проще, но все сущности в одном цикле).
// Другие паттерны курса: события через буфер-синглтон (083), команды из UI (080), request-компоненты (089).

using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace GasStation.Lessons.L097
{
    public struct Idle : IComponentData, IEnableableComponent { public float Timer; }
    public struct Patrol : IComponentData, IEnableableComponent { public float3 Target; }

    [BurstCompile]
    public partial struct IdleJob : IJobEntity
    {
        public float DeltaTime;
        public EntityCommandBuffer.ParallelWriter Ecb;

        private void Execute([ChunkIndexInQuery] int key, Entity entity, ref Idle idle)
        {
            idle.Timer -= DeltaTime;
            if (idle.Timer > 0f)
                return;
            idle.Timer = 2f; // на следующий вход в Idle
            Ecb.SetComponentEnabled<Idle>(key, entity, false);
            Ecb.SetComponentEnabled<Patrol>(key, entity, true);
        }
    }

    [BurstCompile]
    public partial struct PatrolJob : IJobEntity
    {
        public float DeltaTime;
        public EntityCommandBuffer.ParallelWriter Ecb;

        private void Execute([ChunkIndexInQuery] int key, Entity entity, ref LocalTransform transform, in Patrol patrol)
        {
            float3 to = patrol.Target - transform.Position;
            if (math.lengthsq(to) < 0.25f)
            {
                Ecb.SetComponentEnabled<Patrol>(key, entity, false);
                Ecb.SetComponentEnabled<Idle>(key, entity, true);
                return;
            }
            transform.Position += math.normalizesafe(to) * math.min(3f * DeltaTime, math.length(to));
        }
    }

    [BurstCompile]
    public partial struct StateMachineSystem : ISystem
    {
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<Idle>();
            state.RequireForUpdate<EndSimulationEntityCommandBufferSystem.Singleton>();
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            float dt = SystemAPI.Time.DeltaTime;
            var ecb = SystemAPI.GetSingleton<EndSimulationEntityCommandBufferSystem.Singleton>().CreateCommandBuffer(state.WorldUnmanaged).AsParallelWriter();
            new IdleJob { DeltaTime = dt, Ecb = ecb }.ScheduleParallel();
            new PatrolJob { DeltaTime = dt, Ecb = ecb }.ScheduleParallel();
        }
    }
}
