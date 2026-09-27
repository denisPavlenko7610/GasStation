// Урок 010. Baking-системы и временные компоненты бейкинга.
// Baker видит только свой GameObject. Обработку «после всех бейкеров» (связи, суммы по детям) делает
// система с фильтром BakingSystem — она работает только в мире бейкинга, в редакторе.
// [TemporaryBakingType] — компонент живёт только во время бейкинга и в рантайм не попадает.

using Unity.Entities;
using UnityEngine;

namespace GasStation.Lessons.L010
{
    public struct TowerHeight : IComponentData
    {
        public int Floors;
    }

    [TemporaryBakingType]
    public struct FloorCountRequest : IComponentData
    {
        public int ChildCount;
    }

    public class TowerAuthoring : MonoBehaviour
    {
        private class Baker : Baker<TowerAuthoring>
        {
            public override void Bake(TowerAuthoring authoring)
            {
                var entity = GetEntity(TransformUsageFlags.None);
                // GetChildCount регистрирует зависимость от иерархии: добавишь «этаж» — башня перезапечётся.
                AddComponent(entity, new FloorCountRequest { ChildCount = GetChildCount() });
                AddComponent<TowerHeight>(entity);
            }
        }
    }

    [WorldSystemFilter(WorldSystemFilterFlags.BakingSystem)]
    public partial struct TowerBakingSystem : ISystem
    {
        public void OnUpdate(ref SystemState state)
        {
            // В мире бейкинга есть префабы и выключенные сущности — включаем их в запрос явно.
            foreach (var (request, height) in SystemAPI.Query<RefRO<FloorCountRequest>, RefRW<TowerHeight>>()
                         .WithOptions(EntityQueryOptions.IncludePrefab | EntityQueryOptions.IncludeDisabledEntities))
                height.ValueRW.Floors = request.ValueRO.ChildCount + 1;
        }
    }
}
