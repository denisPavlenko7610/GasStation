// Урок 012. Фильтры запросов.
//  WithAll<T>      — компонент есть (и включён), но не читаем его.
//  WithNone<T>     — компонента нет или он выключен.
//  WithAny<A,B>    — есть хотя бы один.
//  WithAbsent<T>   — компонента нет совсем (выключенный не подходит).
//  WithPresent<T>  — компонент есть, включён или нет.
//  WithDisabled<T> — есть и выключен (урок 013).

using Unity.Burst;
using Unity.Entities;

namespace GasStation.Lessons.L012
{
    public struct Enemy : IComponentData { }
    public struct Boss : IComponentData { }
    public struct Flying : IComponentData { }
    public struct Dead : IComponentData { }
    public struct Health : IComponentData { public float Value; }

    [BurstCompile]
    public partial struct QueryFilterExamples : ISystem
    {
        public void OnCreate(ref SystemState state) => state.RequireForUpdate<Enemy>();

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            // Живые обычные враги.
            foreach (var health in SystemAPI.Query<RefRW<Health>>().WithAll<Enemy>().WithNone<Boss, Dead>())
                health.ValueRW.Value = health.ValueRO.Value; // регенерация и т. п.

            // Запрос как объект: проверить пустоту, посчитать, отдать в job — без перебора.
            var deadEnemies = SystemAPI.QueryBuilder().WithAll<Enemy, Dead>().Build();
            if (!deadEnemies.IsEmpty)
                state.EntityManager.DestroyEntity(deadEnemies); // пакетное уничтожение по запросу

            int flyingOrBosses = SystemAPI.QueryBuilder().WithAll<Enemy>().WithAny<Flying, Boss>().Build().CalculateEntityCount();
            _ = flyingOrBosses;
        }
    }
}
