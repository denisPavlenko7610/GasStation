// Урок 036. EntityCommandBuffer (ECB).
// ECB записывает команды (создать, удалить, добавить компонент...) и выполняет их позже одной пачкой (Playback).
// Можно писать из jobs; в параллельной — через ParallelWriter с sortKey (детерминированный порядок).
// Новое в 6.6: CreateEntity/Instantiate в ECB сразу возвращают НАСТОЯЩУЮ сущность (раньше — временную
// «placeholder» с отрицательным Index). Её можно хранить, но компонентов у неё нет до Playback.
// PlaybackPolicy устарел: ECB воспроизводится ровно один раз.

using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using GasStation.Lessons.L034;

namespace GasStation.Lessons.L036
{
    [BurstCompile]
    public partial struct LifetimeJob : IJobEntity
    {
        public float DeltaTime;
        public EntityCommandBuffer.ParallelWriter Ecb;

        // [ChunkIndexInQuery] — стабильный sortKey для ParallelWriter.
        private void Execute([ChunkIndexInQuery] int chunkIndex, Entity entity, ref Lifetime lifetime)
        {
            lifetime.Seconds -= DeltaTime;
            if (lifetime.Seconds <= 0f)
                Ecb.DestroyEntity(chunkIndex, entity);
        }
    }

    [BurstCompile]
    public partial struct LifetimeSystem : ISystem
    {
        public void OnCreate(ref SystemState state) => state.RequireForUpdate<Lifetime>();

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            // Вариант 1 (здесь): ручной ECB, выполняем в этой же системе после job.
            var ecb = new EntityCommandBuffer(Allocator.TempJob);
            new LifetimeJob { DeltaTime = SystemAPI.Time.DeltaTime, Ecb = ecb.AsParallelWriter() }.ScheduleParallel();
            state.Dependency.Complete(); // ждём job — это sync point, лучше вариант 2 (урок 037)
            ecb.Playback(state.EntityManager);
            ecb.Dispose();
        }
    }
}
