// Урок 002. Системы.
// Сцена L002_Baking: планеты летают вокруг покачивающегося Солнца.
// В Play Mode открой SubScene и поменяй surfaceRadius у Sun — орбиты пересчитаются (зависимость бейкера);
// у OrbitSettings в Inspector'е сущности нет LocalTransform, у StaticRock — только LocalToWorld.
//
// Порядок: TransformSystemGroup (считает LocalToWorld для рендера) стоит в начале SimulationSystemGroup.
// Система без атрибутов идёт после неё — движение видно с задержкой в кадр. Поэтому [UpdateBefore].

using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace GasStation.Lessons.L002
{
    [BurstCompile]
    [UpdateBefore(typeof(TransformSystemGroup))]
    public partial struct BobSystem : ISystem
    {
        [BurstCompile]
        public void OnCreate(ref SystemState state) => state.RequireForUpdate<Bob>();

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            float time = (float)SystemAPI.Time.ElapsedTime;
            foreach (var (transform, bob) in SystemAPI.Query<RefRW<LocalTransform>, RefRO<Bob>>())
                transform.ValueRW.Position.y = bob.ValueRO.BaseY +
                                               math.sin(time * bob.ValueRO.Frequency * 2f * math.PI) * bob.ValueRO.Amplitude;
        }
    }

    [BurstCompile]
    [UpdateBefore(typeof(TransformSystemGroup))]
    [UpdateAfter(typeof(BobSystem))]
    public partial struct OrbitSystem : ISystem
    {
        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<Orbit>();
            state.RequireForUpdate<OrbitSettings>(); // иначе GetSingleton бросит исключение
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            float deltaTime = SystemAPI.Time.DeltaTime * SystemAPI.GetSingleton<OrbitSettings>().TimeScale;

            foreach (var (transform, orbit) in SystemAPI.Query<RefRW<LocalTransform>, RefRW<Orbit>>())
            {
                if (!SystemAPI.Exists(orbit.ValueRO.Center))
                    continue;

                // Случайный доступ к другой сущности. LocalTransform, а не LocalToWorld: тот ещё прошлокадровый.
                float3 center = SystemAPI.GetComponent<LocalTransform>(orbit.ValueRO.Center).Position;

                orbit.ValueRW.Angle += orbit.ValueRO.RadiansPerSecond * deltaTime;
                float angle = orbit.ValueRO.Angle;
                transform.ValueRW.Position = center + new float3(math.cos(angle), 0f, math.sin(angle)) * orbit.ValueRO.Radius;
            }

            // Фильтр по тегу: Planet не читаем, поэтому он в WithAll.
            foreach (var transform in SystemAPI.Query<RefRW<LocalTransform>>().WithAll<Planet>())
                transform.ValueRW = transform.ValueRO.RotateY(2f * deltaTime);
        }
    }
}
