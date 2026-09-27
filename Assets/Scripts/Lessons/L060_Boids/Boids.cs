// Урок 060. Практика: стая (boids) на jobs + Burst.
// Собирает модуль 6: массовый спавн (040), пространственный хеш (057), параллельные jobs с цепочкой
// зависимостей (052), WorldUpdateAllocator (054). Сцена L060_Boids: 5000 рыбок держатся стаей в сфере.
// Правила boids: разделение (не толкаться), выравнивание (лететь как соседи), сплочённость (к центру соседей).

using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace GasStation.Lessons.L060
{
    public struct BoidSpawner : IComponentData
    {
        public Entity Prefab;
        public int Count;
    }

    public struct Boid : IComponentData
    {
        public float3 Velocity;
    }

    public struct BoidSample
    {
        public float3 Position;
        public float3 Velocity;
    }

    [BurstCompile]
    public partial struct BoidSpawnSystem : ISystem
    {
        public void OnCreate(ref SystemState state) => state.RequireForUpdate<BoidSpawner>();

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            var spawnerEntity = SystemAPI.GetSingletonEntity<BoidSpawner>();
            var spawner = SystemAPI.GetComponent<BoidSpawner>(spawnerEntity);
            var boids = state.EntityManager.Instantiate(spawner.Prefab, spawner.Count, Allocator.Temp);
            var random = Random.CreateFromIndex(42);
            foreach (var entity in boids)
            {
                state.EntityManager.SetComponentData(entity, LocalTransform.FromPositionRotationScale(
                    random.NextFloat3(-15f, 15f), quaternion.identity, 0.3f));
                state.EntityManager.AddComponentData(entity, new Boid { Velocity = random.NextFloat3Direction() * 4f });
            }
            state.EntityManager.DestroyEntity(spawnerEntity); // одноразовый спавнер
        }
    }

    [BurstCompile]
    [WithAll(typeof(Boid))]
    public partial struct FillJob : IJobEntity
    {
        public NativeParallelMultiHashMap<int, BoidSample>.ParallelWriter Map;
        public float CellSize;

        private void Execute(in LocalTransform transform, in Boid boid) =>
            Map.Add((int)math.hash((int3)math.floor(transform.Position / CellSize)),
                new BoidSample { Position = transform.Position, Velocity = boid.Velocity });
    }

    [BurstCompile]
    public partial struct SteerJob : IJobEntity
    {
        [ReadOnly] public NativeParallelMultiHashMap<int, BoidSample> Map;
        public float CellSize;
        public float DeltaTime;

        private void Execute(ref LocalTransform transform, ref Boid boid)
        {
            float3 p = transform.Position;
            float3 separation = 0f, alignment = 0f, center = 0f;
            int count = 0;

            // Соседи — только в своей ячейке (упрощение: на границах ячеек стая слегка «рвётся»).
            if (Map.TryGetFirstValue((int)math.hash((int3)math.floor(p / CellSize)), out var other, out var it))
            {
                do
                {
                    float3 d = p - other.Position;
                    float distSq = math.lengthsq(d);
                    if (distSq < 1e-4f)
                        continue; // это я
                    separation += d / math.max(distSq, 0.25f);
                    alignment += other.Velocity;
                    center += other.Position;
                    count++;
                } while (Map.TryGetNextValue(out other, ref it));
            }

            // Держаться в сфере радиусом ~20: за её пределами сильно тянет назад.
            float3 steer = math.lengthsq(p) > 400f ? -p * 0.5f : -p * 0.02f;
            if (count > 0)
                steer += separation * 1.5f + (alignment / count - boid.Velocity) * 0.5f + (center / count - p) * 0.3f;

            boid.Velocity = math.normalizesafe(boid.Velocity + steer * DeltaTime) * 5f;
            transform.Position = p + boid.Velocity * DeltaTime;
            transform.Rotation = quaternion.LookRotationSafe(boid.Velocity, math.up());
        }
    }

    [BurstCompile]
    [UpdateBefore(typeof(TransformSystemGroup))]
    public partial struct BoidSystem : ISystem
    {
        private EntityQuery _boids;

        public void OnCreate(ref SystemState state)
        {
            _boids = SystemAPI.QueryBuilder().WithAll<Boid, LocalTransform>().Build();
            state.RequireForUpdate(_boids);
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            const float cellSize = 3f;
            var map = new NativeParallelMultiHashMap<int, BoidSample>(_boids.CalculateEntityCount(), state.WorldUpdateAllocator);
            state.Dependency = new FillJob { Map = map.AsParallelWriter(), CellSize = cellSize }.ScheduleParallel(state.Dependency);
            state.Dependency = new SteerJob { Map = map, CellSize = cellSize, DeltaTime = SystemAPI.Time.DeltaTime }.ScheduleParallel(state.Dependency);
        }
    }
}
