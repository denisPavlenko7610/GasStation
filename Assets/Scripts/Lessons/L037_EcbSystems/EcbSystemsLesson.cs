// Урок 037. ECB-системы — правильный способ.
// Встроенные точки воспроизведения: BeginSimulation/EndSimulation/BeginPresentation EntityCommandBufferSystem
// (+ Begin/EndInitialization, BeginFixedStep/EndFixedStep). Берёшь ECB из синглтона системы — она сама
// дождётся твоих jobs и выполнит команды в своей точке кадра. Никаких Complete() в твоей системе.
// Эффект: изменения видны со следующей точки (обычно конец симуляции) — учитывай задержку.

using Unity.Burst;
using Unity.Entities;

namespace GasStation.Lessons.L037
{
    public struct Health : IComponentData { public float Value; }
    public struct Dead : IComponentData { }

    [BurstCompile]
    [WithNone(typeof(Dead))] // фильтр-атрибут ставится на саму job, не на Execute
    public partial struct DeathJob : IJobEntity
    {
        public EntityCommandBuffer.ParallelWriter Ecb;

        private void Execute([ChunkIndexInQuery] int sortKey, Entity entity, in Health health)
        {
            if (health.Value <= 0f)
                Ecb.AddComponent<Dead>(sortKey, entity); // тег смерти; удалит другая система позже
        }
    }

    [BurstCompile]
    public partial struct DeathSystem : ISystem
    {
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<Health>();
            state.RequireForUpdate<EndSimulationEntityCommandBufferSystem.Singleton>();
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            var ecb = SystemAPI.GetSingleton<EndSimulationEntityCommandBufferSystem.Singleton>()
                .CreateCommandBuffer(state.WorldUnmanaged);
            new DeathJob { Ecb = ecb.AsParallelWriter() }.ScheduleParallel();
            // Не вызываем Complete и Playback: система ECB сделает это в конце SimulationSystemGroup.
        }
    }
}
