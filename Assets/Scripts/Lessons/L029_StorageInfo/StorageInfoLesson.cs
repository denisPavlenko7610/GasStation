// Урок 029. EntityStorageInfoLookup — «жива ли сущность» внутри job.
// SystemAPI.Exists в job недоступен. EntityStorageInfoLookup.Exists(entity) — аналог для jobs,
// а indexer даёт чанк и индекс сущности в нём (продвинутые случаи).

using Unity.Burst;
using Unity.Entities;

namespace GasStation.Lessons.L029
{
    public struct Owner : IComponentData
    {
        public Entity Value;
    }

    [BurstCompile]
    public partial struct OrphanJob : IJobEntity
    {
        [Unity.Collections.ReadOnly] public EntityStorageInfoLookup Storage;

        private void Execute(ref Owner owner)
        {
            if (owner.Value != Entity.Null && !Storage.Exists(owner.Value))
                owner.Value = Entity.Null;
        }
    }

    [BurstCompile]
    public partial struct OrphanSystem : ISystem
    {
        public void OnCreate(ref SystemState state) => state.RequireForUpdate<Owner>();

        [BurstCompile]
        public void OnUpdate(ref SystemState state) =>
            new OrphanJob { Storage = SystemAPI.GetEntityStorageInfoLookup() }.ScheduleParallel();
    }
}
