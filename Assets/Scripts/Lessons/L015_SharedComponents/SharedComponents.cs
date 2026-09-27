// Урок 015. Shared-компоненты.
// Значение хранится один раз на чанк; сущности с разными значениями — в разных чанках.
// Плюс: быстрый фильтр по значению (перебираются только нужные чанки).
// Минусы: смена значения — структурное изменение; много разных значений = полупустые чанки.
// Подходит для редко меняющихся групп: команда, уровень, LOD. Managed shared-компоненты в 6.6 устарели.

using Unity.Burst;
using Unity.Entities;

namespace GasStation.Lessons.L015
{
    public struct Team : ISharedComponentData
    {
        public int Id;
    }

    public struct Score : IComponentData
    {
        public int Value;
    }

    [BurstCompile]
    public partial struct TeamScoreSystem : ISystem
    {
        public void OnCreate(ref SystemState state) => state.RequireForUpdate<Team>();

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            foreach (var score in SystemAPI.Query<RefRW<Score>>().WithSharedComponentFilter(new Team { Id = 2 }))
                score.ValueRW.Value++;
        }
    }

    // Смена команды: state.EntityManager.SetSharedComponent(entity, new Team { Id = 1 });
    // Бейкер: AddSharedComponent(entity, new Team { Id = authoring.team });
}
