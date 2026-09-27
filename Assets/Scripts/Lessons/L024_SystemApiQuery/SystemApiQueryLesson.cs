// Урок 024. SystemAPI.Query целиком.
// Параметры: RefRW/RefRO<T>, EnabledRefRW/RO<T>, DynamicBuffer<T>, UnityObjectRef-поля внутри компонентов.
// Модификаторы: WithAll/None/Any/Absent/Present/Disabled, WithEntityAccess, WithOptions,
// WithChangeFilter (урок 027), WithSharedComponentFilter (урок 015).
// Выполняется на главном потоке (может быть Burst). Для многопоточности — IJobEntity (урок 025).
// Структурные изменения внутри foreach запрещены (исключение) — копи в ECB (урок 036).

using Unity.Burst;
using Unity.Entities;
using Unity.Transforms;

namespace GasStation.Lessons.L024
{
    public struct Velocity : IComponentData { public Unity.Mathematics.float3 Value; }
    public struct Frozen : IComponentData { }

    [BurstCompile]
    public partial struct MoveSystem : ISystem
    {
        public void OnCreate(ref SystemState state) => state.RequireForUpdate<Velocity>();

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            float dt = SystemAPI.Time.DeltaTime;
            foreach (var (transform, velocity, entity) in SystemAPI
                         .Query<RefRW<LocalTransform>, RefRO<Velocity>>()
                         .WithNone<Frozen>()
                         .WithEntityAccess())
            {
                transform.ValueRW.Position += velocity.ValueRO.Value * dt;
                _ = entity; // нужна для ECB, логов, ссылок
            }

            // WithOptions: включить префабы/выключенные сущности (обычно не нужно).
            foreach (var transform in SystemAPI.Query<RefRO<LocalTransform>>().WithAll<Velocity>()
                         .WithOptions(EntityQueryOptions.IncludeDisabledEntities))
                _ = transform;
        }
    }
}
