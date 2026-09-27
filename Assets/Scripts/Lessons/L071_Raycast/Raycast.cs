// Урок 071. Raycast и overlap-запросы.
// Мир физики доступен через синглтон PhysicsWorldSingleton → CollisionWorld: CastRay, SphereCast,
// OverlapSphere, CalculateDistance. Можно из Burst и jobs (ReadOnly).
// Ответ — индекс тела и Entity. Вызывать ПОСЛЕ построения мира в кадре (любой момент после PhysicsInitializeGroup;
// в обычной SimulationSystemGroup — мир с прошлого фиксированного шага, это нормально).

using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;

namespace GasStation.Lessons.L071
{
    public struct GroundProbe : IComponentData
    {
        public float3 From;
        public bool Hit;
        public float3 HitPoint;
        public Entity HitEntity;
    }

    [BurstCompile]
    public partial struct GroundProbeSystem : ISystem
    {
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<GroundProbe>();
            state.RequireForUpdate<PhysicsWorldSingleton>();
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            var world = SystemAPI.GetSingleton<PhysicsWorldSingleton>().CollisionWorld;

            foreach (var probe in SystemAPI.Query<RefRW<GroundProbe>>())
            {
                var input = new RaycastInput
                {
                    Start = probe.ValueRO.From,
                    End = probe.ValueRO.From + new float3(0f, -100f, 0f),
                    Filter = CollisionFilter.Default // все слои (урок 073)
                };
                probe.ValueRW.Hit = world.CastRay(input, out RaycastHit hit);
                probe.ValueRW.HitPoint = hit.Position;
                probe.ValueRW.HitEntity = hit.Entity;
            }

            // Все тела в сфере радиусом 3 вокруг начала координат.
            var hits = new NativeList<DistanceHit>(state.WorldUpdateAllocator);
            world.OverlapSphere(float3.zero, 3f, ref hits, CollisionFilter.Default);
        }
    }
}
