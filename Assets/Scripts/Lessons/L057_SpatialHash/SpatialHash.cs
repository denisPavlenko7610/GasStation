// Урок 057. Пространственное хеширование — быстрый поиск соседей.
// «Каждый с каждым» — O(n²): на 10 000 объектов это 100 млн проверок. Решение: разложить объекты по клеткам
// сетки (NativeParallelMultiHashMap<ячейка, сущность>) и проверять только соседние клетки.
// Шаг 1: параллельно заполнить хеш-карту. Шаг 2: параллельно искать в своей и 8 соседних клетках.

using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace GasStation.Lessons.L057
{
    public struct Neighbourly : IComponentData
    {
        public int NeighbourCount;
    }

    public static class Grid
    {
        public const float CellSize = 2f;
        public static int Hash(float3 p) => (int)math.hash(new int2(math.floor(p.xz / CellSize)));
        public static int Hash(int2 cell) => (int)math.hash(cell);
    }

    [BurstCompile]
    [WithAll(typeof(Neighbourly))]
    public partial struct FillGridJob : IJobEntity
    {
        public NativeParallelMultiHashMap<int, float3>.ParallelWriter Map;

        private void Execute(in LocalTransform transform) => Map.Add(Grid.Hash(transform.Position), transform.Position);
    }

    [BurstCompile]
    public partial struct CountNeighboursJob : IJobEntity
    {
        [ReadOnly] public NativeParallelMultiHashMap<int, float3> Map;
        public float Radius;

        private void Execute(in LocalTransform transform, ref Neighbourly neighbourly)
        {
            int count = 0;
            int2 cell = (int2)math.floor(transform.Position.xz / Grid.CellSize);
            for (int dx = -1; dx <= 1; dx++)
            for (int dy = -1; dy <= 1; dy++)
            {
                if (!Map.TryGetFirstValue(Grid.Hash(cell + new int2(dx, dy)), out float3 other, out var it))
                    continue;
                do
                {
                    if (math.distancesq(other, transform.Position) < Radius * Radius)
                        count++;
                } while (Map.TryGetNextValue(out other, ref it));
            }
            neighbourly.NeighbourCount = count - 1; // минус себя
        }
    }

    [BurstCompile]
    public partial struct NeighbourSystem : ISystem
    {
        private EntityQuery _query;

        public void OnCreate(ref SystemState state)
        {
            _query = SystemAPI.QueryBuilder().WithAll<Neighbourly, LocalTransform>().Build();
            state.RequireForUpdate(_query);
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            var map = new NativeParallelMultiHashMap<int, float3>(_query.CalculateEntityCount(), state.WorldUpdateAllocator);
            state.Dependency = new FillGridJob { Map = map.AsParallelWriter() }.ScheduleParallel(state.Dependency);
            state.Dependency = new CountNeighboursJob { Map = map, Radius = Grid.CellSize }.ScheduleParallel(state.Dependency);
            // map на WorldUpdateAllocator — освободится сам после завершения jobs.
        }
    }
}
