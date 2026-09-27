// Урок 014. DynamicBuffer — список на сущности.
// Первые InternalBufferCapacity элементов лежат в чанке; больше — буфер переезжает в кучу (доступ дороже).
// Любое структурное изменение инвалидирует полученный буфер — после него бери заново.

using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace GasStation.Lessons.L014
{
    [InternalBufferCapacity(8)]
    public struct Waypoint : IBufferElementData
    {
        public float3 Position;
    }

    public struct PathFollower : IComponentData
    {
        public int Index;
        public float Speed;
    }

    [BurstCompile]
    [UpdateBefore(typeof(TransformSystemGroup))]
    public partial struct PathFollowSystem : ISystem
    {
        public void OnCreate(ref SystemState state) => state.RequireForUpdate<PathFollower>();

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            float dt = SystemAPI.Time.DeltaTime;
            // Буфер в запросе — просто DynamicBuffer<T>, без RefRW.
            foreach (var (transform, follower, path) in
                     SystemAPI.Query<RefRW<LocalTransform>, RefRW<PathFollower>, DynamicBuffer<Waypoint>>())
            {
                if (path.Length == 0)
                    continue;

                float3 target = path[follower.ValueRO.Index].Position;
                float3 position = transform.ValueRO.Position;
                float step = follower.ValueRO.Speed * dt;
                if (math.distance(position, target) <= step)
                    follower.ValueRW.Index = (follower.ValueRO.Index + 1) % path.Length;
                transform.ValueRW.Position = position + math.normalizesafe(target - position) * step;
            }
        }
    }

    // Бейкер: var buffer = AddBuffer<Waypoint>(entity); buffer.Add(new Waypoint { Position = p });
    // Вне запроса: SystemAPI.GetBuffer<Waypoint>(entity); в jobs — BufferLookup<Waypoint>.
}
