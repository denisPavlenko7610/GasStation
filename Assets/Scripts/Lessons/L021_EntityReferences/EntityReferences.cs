// Урок 021. Ссылки на сущности.
// Entity = Index + Version. После DestroyEntity индекс переиспользуется с новой Version,
// поэтому старая ссылка не «попадёт» в чужую сущность, но станет недействительной: проверяй Exists.
// Ссылки в компонентах и буферах автоматически перешиваются при запекании, Instantiate
// (внутри LinkedEntityGroup) и загрузке подсцен. В NativeArray/NativeHashMap — НЕ перешиваются.

using Unity.Burst;
using Unity.Entities;
using Unity.Transforms;

namespace GasStation.Lessons.L021
{
    public struct Target : IComponentData
    {
        public Entity Value;
    }

    [BurstCompile]
    public partial struct TargetValidationSystem : ISystem
    {
        public void OnCreate(ref SystemState state) => state.RequireForUpdate<Target>();

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            foreach (var target in SystemAPI.Query<RefRW<Target>>())
            {
                var t = target.ValueRO.Value;
                // Exists: сущность жива. HasComponent: у неё есть нужные данные (могли снять).
                if (t == Entity.Null || !SystemAPI.Exists(t) || !SystemAPI.HasComponent<LocalTransform>(t))
                    target.ValueRW.Value = Entity.Null; // цель пропала — ищем новую (урок 057)
            }
        }
    }
}
