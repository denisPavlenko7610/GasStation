// Урок 028. ComponentLookup / BufferLookup — случайный доступ из jobs.
// SystemAPI.GetComponent работает на главном потоке. В job нужен lookup: поле-«словарь» Entity -> компонент.
// Получать через SystemAPI.GetComponentLookup<T>(isReadOnly) в OnUpdate (кэшируется генератором).
// В параллельной job писать в lookup нельзя (две сущности могут писать в одну цель) —
// только [ReadOnly]; запись в чужие сущности — через ECB или отдельной однопоточной job.

using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace GasStation.Lessons.L028
{
    public struct Follow : IComponentData
    {
        public Entity Leader;
        public float Distance;
    }

    [BurstCompile]
    public partial struct FollowJob : IJobEntity
    {
        [ReadOnly] public ComponentLookup<LocalTransform> Transforms;

        private void Execute(ref LocalTransform transform, in Follow follow)
        {
            // TryGetComponent — безопасно, если лидер пропал или без трансформа.
            if (!Transforms.TryGetComponent(follow.Leader, out var leader))
                return;
            float3 offset = transform.Position - leader.Position;
            transform.Position = leader.Position + math.normalizesafe(offset) * follow.Distance;
        }
    }

    [BurstCompile]
    [UpdateBefore(typeof(TransformSystemGroup))]
    public partial struct FollowSystem : ISystem
    {
        public void OnCreate(ref SystemState state) => state.RequireForUpdate<Follow>();

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            // Ловушка: job пишет LocalTransform и читает его же через lookup — safety system запретит
            // параллельный запуск (aliasing). Отсюда Schedule() (один поток) и ограничение: лидер не должен быть ведомым.
            new FollowJob { Transforms = SystemAPI.GetComponentLookup<LocalTransform>(true) }.Schedule();
        }
    }
}
