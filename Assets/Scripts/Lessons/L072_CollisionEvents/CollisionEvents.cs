// Урок 072. События столкновений и триггеров.
// Нет OnCollisionEnter/OnTriggerEnter. События шага приходят пачкой в job:
//  ITriggerEventsJob.Execute(TriggerEvent) — пересечения с коллайдером isTrigger;
//  ICollisionEventsJob.Execute(CollisionEvent) — контакты тел. Для коллизий у тела должна быть включена
//  галка Provides Contacts на Collider (бейкер ставит CollideRaiseCollisionEvents).
// Это «Stay»-события каждый шаг, а не Enter/Exit: Enter/Exit считай сам (хранить прошлые пары или флаг).
// Писать в сущности из job'а — через ComponentLookup (Schedule, не Parallel) или ECB.

using Unity.Burst;
using Unity.Entities;
using Unity.Physics;
using Unity.Physics.Systems;

namespace GasStation.Lessons.L072
{
    public struct TriggerZone : IComponentData { }

    public struct InZone : IComponentData
    {
        public int Frames; // сколько шагов подряд тело в зоне
    }

    [BurstCompile]
    public struct ZoneJob : ITriggerEventsJob
    {
        [Unity.Collections.ReadOnly] public ComponentLookup<TriggerZone> Zones;
        public ComponentLookup<InZone> Inside;

        public void Execute(TriggerEvent e)
        {
            // Порядок A/B не гарантирован — проверяем оба варианта.
            Entity other = Zones.HasComponent(e.EntityA) ? e.EntityB : Zones.HasComponent(e.EntityB) ? e.EntityA : Entity.Null;
            if (other != Entity.Null && Inside.HasComponent(other))
                Inside.GetRefRW(other).ValueRW.Frames++;
        }
    }

    [BurstCompile]
    [UpdateInGroup(typeof(PhysicsSystemGroup))]
    [UpdateAfter(typeof(PhysicsSimulationGroup))] // события готовы после симуляции
    public partial struct ZoneSystem : ISystem
    {
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<TriggerZone>();
            state.RequireForUpdate<SimulationSingleton>();
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            state.Dependency = new ZoneJob
            {
                Zones = SystemAPI.GetComponentLookup<TriggerZone>(true),
                Inside = SystemAPI.GetComponentLookup<InZone>()
            }.Schedule(SystemAPI.GetSingleton<SimulationSingleton>(), state.Dependency);
        }
    }
}
