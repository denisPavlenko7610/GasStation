// Урок 017. Cleanup-компоненты: реакция на уничтожение.
// Если у сущности есть ICleanupComponentData, DestroyEntity не удаляет её сразу: снимает все обычные компоненты,
// а сущность с cleanup-компонентами остаётся. Система видит «мертвеца» (есть Cleanup, нет живого компонента),
// освобождает ресурсы и удаляет cleanup — только тогда сущность исчезает.
// Применение: освободить нативную память, убрать GameObject-«двойника», снять регистрацию.

using Unity.Entities;

namespace GasStation.Lessons.L017
{
    public struct Tracked : IComponentData { }

    public struct TrackedCleanup : ICleanupComponentData
    {
        public int RegistryId;
    }

    public partial struct TrackingSystem : ISystem
    {
        public void OnCreate(ref SystemState state) => state.RequireAnyForUpdate(
            SystemAPI.QueryBuilder().WithAll<Tracked>().Build(),
            SystemAPI.QueryBuilder().WithAll<TrackedCleanup>().Build());

        public void OnUpdate(ref SystemState state)
        {
            var em = state.EntityManager;

            // Новые: есть Tracked, ещё нет cleanup → регистрируем.
            var added = SystemAPI.QueryBuilder().WithAll<Tracked>().WithNone<TrackedCleanup>().Build();
            em.AddComponent<TrackedCleanup>(added);

            // Уничтоженные: cleanup остался, Tracked снят DestroyEntity → «отписываем» и добиваем.
            var destroyed = SystemAPI.QueryBuilder().WithAll<TrackedCleanup>().WithNone<Tracked>().Build();
            em.RemoveComponent<TrackedCleanup>(destroyed); // после этого сущность действительно удаляется
        }
    }
    // Ловушка: cleanup-компоненты не копируются при Instantiate и не запекаются в префаб.
}
