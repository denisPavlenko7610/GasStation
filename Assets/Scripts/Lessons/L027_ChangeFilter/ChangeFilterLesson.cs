// Урок 027. Change filter: не обрабатывать то, что не менялось.
// У каждого компонента в чанке есть номер версии — он растёт при КАЖДОМ доступе на запись (RefRW, ref, GetNativeArray RW),
// даже если значение не поменялось. WithChangeFilter<T> пропускает чанки, где T не трогали с прошлого запуска системы.
// Детализация — чанк, а не сущность: изменилась одна сущность — обработается весь чанк.
// Ловушка: чтение через RefRW «портит» фильтр — где только читаешь, бери RefRO / in.

using Unity.Burst;
using Unity.Entities;

namespace GasStation.Lessons.L027
{
    public struct Health : IComponentData { public float Value; }
    public struct HealthBarDirty : IComponentData { public float Shown; }

    [BurstCompile]
    public partial struct HealthBarSystem : ISystem
    {
        public void OnCreate(ref SystemState state) => state.RequireForUpdate<Health>();

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            // Полоски обновляются только в чанках, где кто-то писал в Health.
            foreach (var (health, bar) in SystemAPI.Query<RefRO<Health>, RefRW<HealthBarDirty>>().WithChangeFilter<Health>())
                bar.ValueRW.Shown = health.ValueRO.Value;
        }
    }
    // В IJobEntity: атрибут [WithChangeFilter(typeof(Health))]. В IJobChunk: chunk.DidChange(ref handle, LastSystemVersion).
}
