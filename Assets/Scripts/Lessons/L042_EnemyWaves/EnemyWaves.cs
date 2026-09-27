// Урок 042. Практика: волны врагов без GC и лишних sync points.
// Собирает модуль 4: префаб в синглтоне, спавн пачкой через ECB, движение в IJobEntity,
// смерть по таймеру через ECB-систему. Всё Burst, ни одного Complete в своих системах.

using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace GasStation.Lessons.L042
{
    public struct WaveSpawner : IComponentData
    {
        public Entity EnemyPrefab;
        public int PerWave;
        public float Interval;
        public float Timer;
        public int Wave;
        public Random Random;
    }

    public struct Enemy : IComponentData
    {
        public float Speed;
        public float TimeToLive;
    }

    [BurstCompile]
    public partial struct WaveSpawnSystem : ISystem
    {
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<WaveSpawner>();
            state.RequireForUpdate<BeginSimulationEntityCommandBufferSystem.Singleton>();
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            var spawner = SystemAPI.GetSingletonRW<WaveSpawner>();
            spawner.ValueRW.Timer -= SystemAPI.Time.DeltaTime;
            if (spawner.ValueRO.Timer > 0f)
                return;

            spawner.ValueRW.Timer = spawner.ValueRO.Interval;
            spawner.ValueRW.Wave++;
            var ecb = SystemAPI.GetSingleton<BeginSimulationEntityCommandBufferSystem.Singleton>().CreateCommandBuffer(state.WorldUnmanaged);
            int count = spawner.ValueRO.PerWave + spawner.ValueRO.Wave * 2; // волны растут
            for (int i = 0; i < count; i++)
            {
                var enemy = ecb.Instantiate(spawner.ValueRO.EnemyPrefab);
                float angle = spawner.ValueRW.Random.NextFloat(0f, 2f * math.PI);
                ecb.SetComponent(enemy, LocalTransform.FromPosition(new float3(math.cos(angle), 0f, math.sin(angle)) * 25f));
                ecb.AddComponent(enemy, new Enemy { Speed = spawner.ValueRW.Random.NextFloat(2f, 5f), TimeToLive = 12f });
            }
        }
    }

    [BurstCompile]
    public partial struct EnemyMoveJob : IJobEntity
    {
        public float DeltaTime;
        public EntityCommandBuffer.ParallelWriter Ecb;

        private void Execute([ChunkIndexInQuery] int sortKey, Entity entity, ref LocalTransform transform, ref Enemy enemy)
        {
            // Идут к центру (0,0,0) и «умирают» по таймеру.
            transform.Position += math.normalizesafe(-transform.Position) * enemy.Speed * DeltaTime;
            enemy.TimeToLive -= DeltaTime;
            if (enemy.TimeToLive <= 0f || math.lengthsq(transform.Position) < 1f)
                Ecb.DestroyEntity(sortKey, entity);
        }
    }

    [BurstCompile]
    [UpdateBefore(typeof(TransformSystemGroup))]
    public partial struct EnemyMoveSystem : ISystem
    {
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<Enemy>();
            state.RequireForUpdate<EndSimulationEntityCommandBufferSystem.Singleton>();
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            var ecb = SystemAPI.GetSingleton<EndSimulationEntityCommandBufferSystem.Singleton>().CreateCommandBuffer(state.WorldUnmanaged);
            new EnemyMoveJob { DeltaTime = SystemAPI.Time.DeltaTime, Ecb = ecb.AsParallelWriter() }.ScheduleParallel();
        }
    }
}
