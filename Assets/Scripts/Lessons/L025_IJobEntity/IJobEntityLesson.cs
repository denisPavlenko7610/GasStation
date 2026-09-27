// Урок 025. IJobEntity — перебор сущностей в jobs.
// Execute(ref ..., in ...) — ref = запись, in = чтение; компоненты-параметры задают запрос.
// Run — главный поток; Schedule — один рабочий поток; ScheduleParallel — по чанкам на всех ядрах.
// [BurstCompile] ставить явно (по умолчанию job не Burst). Внешние данные — поля структуры.
// Зависимости передаются через state.Dependency автоматически (урок 052).

using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace GasStation.Lessons.L025
{
    public struct Spin : IComponentData
    {
        public float Speed;
    }

    [BurstCompile]
    [WithNone(typeof(Disabled))]            // атрибуты фильтров, аналог .WithNone<>()
    public partial struct SpinJob : IJobEntity
    {
        public float DeltaTime;

        // [EntityIndexInQuery] — порядковый номер сущности в запросе (для ECB sortKey, раскладки массивов).
        private void Execute([EntityIndexInQuery] int index, ref LocalTransform transform, in Spin spin)
        {
            transform = transform.RotateY(spin.Speed * DeltaTime * (1f + (index % 3) * 0.1f));
        }
    }

    [BurstCompile]
    [UpdateBefore(typeof(TransformSystemGroup))]
    public partial struct SpinSystem : ISystem
    {
        public void OnCreate(ref SystemState state) => state.RequireForUpdate<Spin>();

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            new SpinJob { DeltaTime = SystemAPI.Time.DeltaTime }.ScheduleParallel();
            // Своим запросом: new SpinJob{...}.ScheduleParallel(query); ждать результат здесь же — .Run().
        }
    }
    // Когда что: <1000 сущностей и простая логика — SystemAPI.Query; много сущностей — ScheduleParallel.
    // Проверяй в Profiler > Timeline: у мелких jobs накладные расходы на планирование больше выгоды.
}
