// Урок 054. Native-контейнеры и аллокаторы.
// Контейнеры в неуправляемой памяти (без GC): NativeArray, NativeList, NativeHashMap, NativeParallelMultiHashMap,
// NativeQueue, NativeReference, NativeStream. Их можно передавать в jobs.
// Аллокаторы (кто и когда освобождает):
//   Allocator.Temp — до конца кадра, только главный поток или внутри job; Dispose не обязателен.
//   Allocator.TempJob — до 4 кадров, для передачи в jobs; Dispose обязателен.
//   Allocator.Persistent — пока не освободишь сам (OnDestroy системы).
//   state.WorldUpdateAllocator — память на 2 обновления мира, освобождается автоматически; удобно для jobs систем.
// Утечка: в редакторе «A Native Collection has not been disposed» — включи Jobs > Leak Detection > Full Stack Traces.

using Unity.Burst;
using Unity.Collections;
using Unity.Entities;

namespace GasStation.Lessons.L054
{
    public struct Item : IComponentData { public int TypeId; }

    [BurstCompile]
    public partial struct ItemCountSystem : ISystem
    {
        // Живёт всё время системы → Persistent, освобождаем в OnDestroy.
        private NativeHashMap<int, int> _countByType;

        public void OnCreate(ref SystemState state)
        {
            _countByType = new NativeHashMap<int, int>(16, Allocator.Persistent);
            state.RequireForUpdate<Item>();
        }

        public void OnDestroy(ref SystemState state) => _countByType.Dispose();

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            _countByType.Clear();
            foreach (var item in SystemAPI.Query<RefRO<Item>>())
            {
                _countByType.TryGetValue(item.ValueRO.TypeId, out int count);
                _countByType[item.ValueRO.TypeId] = count + 1;
            }

            // Временный список на кадр — без Dispose и без утечек.
            var rare = new NativeList<int>(state.WorldUpdateAllocator);
            foreach (var pair in _countByType)
                if (pair.Value < 3)
                    rare.Add(pair.Key);
        }
    }
}
