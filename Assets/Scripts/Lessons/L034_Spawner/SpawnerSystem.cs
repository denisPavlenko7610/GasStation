// Урок 034. Спавнер и Random.
// Сцена L034_Spawner: спавнер создаёт кубы по таймеру в случайных точках круга, кубы живут 4 с (удаляет LifetimeSystem из урока 036).
// Random: Unity.Mathematics.Random — struct; храни его В КОМПОНЕНТЕ и записывай обратно,
// иначе каждый кадр будут одни и те же числа. В параллельных jobs — свой Random на сущность/поток (урок 058).

using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using GasStation.Lessons.L033;

namespace GasStation.Lessons.L034
{
    public struct Lifetime : IComponentData
    {
        public float Seconds;
    }

    [BurstCompile]
    public partial struct SpawnerSystem : ISystem
    {
        private EntityQuery _alive;

        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<Spawner>();
            _alive = SystemAPI.QueryBuilder().WithAll<Lifetime>().Build();
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            var spawnerEntity = SystemAPI.GetSingletonEntity<Spawner>();
            var spawner = SystemAPI.GetComponent<Spawner>(spawnerEntity);
            spawner.Timer -= SystemAPI.Time.DeltaTime;

            if (spawner.Timer <= 0f && _alive.CalculateEntityCount() < spawner.Max)
            {
                spawner.Timer = spawner.Interval;
                // Instantiate на главном потоке — структурное изменение (sync point). Для массового спавна — урок 040.
                var entity = state.EntityManager.Instantiate(spawner.Prefab);
                float2 p = spawner.Random.NextFloat2Direction() * spawner.Random.NextFloat(0f, spawner.Radius);
                state.EntityManager.SetComponentData(entity, LocalTransform.FromPositionRotation(
                    new float3(p.x, 6f, p.y), spawner.Random.NextQuaternionRotation()));
                state.EntityManager.AddComponentData(entity, new Lifetime { Seconds = 4f });
            }

            // Спавнер — значение-копия: записываем обратно (вместе с изменённым Random).
            SystemAPI.SetComponent(spawnerEntity, spawner);
        }
    }
}
