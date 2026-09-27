// Урок 018. Chunk-компоненты: данные на весь чанк.
// Один экземпляр на чанк (до ~128 сущностей), а не на сущность. Удобно для «сводки»: границы группы,
// флаг «в чанке что-то изменилось», чтобы целиком пропускать чанки. Встречаются редко —
// обычно их использует сам движок (например, границы чанка для отсечения в Entities Graphics).

using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace GasStation.Lessons.L018
{
    public struct ChunkBounds : IComponentData
    {
        public float3 Min;
        public float3 Max;
    }

    public struct BoundsTracked : IComponentData { }

    public partial struct ChunkBoundsSystem : ISystem
    {
        public void OnCreate(ref SystemState state) => state.RequireForUpdate<BoundsTracked>();

        public void OnUpdate(ref SystemState state)
        {
            // Чанкам без ChunkBounds добавляем его (структурное изменение — только для новых чанков).
            var missing = SystemAPI.QueryBuilder().WithAll<BoundsTracked, LocalTransform>().WithNoneChunkComponent<ChunkBounds>().Build();
            state.EntityManager.AddChunkComponentData(missing, new ChunkBounds());

            var query = SystemAPI.QueryBuilder().WithAll<BoundsTracked, LocalTransform>().WithAllChunkComponentRW<ChunkBounds>().Build();

            var transformHandle = SystemAPI.GetComponentTypeHandle<LocalTransform>(true);
            var boundsHandle = SystemAPI.GetComponentTypeHandle<ChunkBounds>();
            var chunks = query.ToArchetypeChunkArray(Unity.Collections.Allocator.Temp);
            foreach (var chunk in chunks)
            {
                var transforms = chunk.GetNativeArray(ref transformHandle);
                var bounds = new ChunkBounds { Min = float.MaxValue, Max = float.MinValue };
                for (int i = 0; i < transforms.Length; i++)
                {
                    bounds.Min = math.min(bounds.Min, transforms[i].Position);
                    bounds.Max = math.max(bounds.Max, transforms[i].Position);
                }
                chunk.SetChunkComponentData(ref boundsHandle, bounds);
            }
        }
    }
}
