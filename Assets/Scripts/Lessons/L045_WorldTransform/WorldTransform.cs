// Урок 045. Актуальная мировая позиция посреди кадра.
// LocalToWorld обновляется в TransformSystemGroup (начало симуляции). Если система после неё сдвинула
// родителя, LocalToWorld ребёнка устарел до следующего кадра. Точная позиция «прямо сейчас» —
// TransformHelpers.ComputeWorldTransformMatrix: проходит по цепочке Parent и собирает матрицу.
// Дороже чтения LocalToWorld — используй там, где задержка в кадр недопустима (прицел, крепление оружия).

using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace GasStation.Lessons.L045
{
    public struct Muzzle : IComponentData
    {
        public float3 CurrentWorldPosition;
    }

    [BurstCompile]
    public partial struct MuzzleJob : IJobEntity
    {
        [Unity.Collections.ReadOnly] public ComponentLookup<LocalTransform> Transforms;
        [Unity.Collections.ReadOnly] public ComponentLookup<Parent> Parents;
        [Unity.Collections.ReadOnly] public ComponentLookup<PostTransformMatrix> Scales;

        private void Execute(Entity entity, ref Muzzle muzzle)
        {
            TransformHelpers.ComputeWorldTransformMatrix(entity, out float4x4 world, ref Transforms, ref Parents, ref Scales);
            muzzle.CurrentWorldPosition = world.Translation();
        }
    }

    [BurstCompile]
    [UpdateInGroup(typeof(LateSimulationSystemGroup))] // уже после TransformSystemGroup
    public partial struct MuzzleSystem : ISystem
    {
        public void OnCreate(ref SystemState state) => state.RequireForUpdate<Muzzle>();

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            new MuzzleJob
            {
                Transforms = SystemAPI.GetComponentLookup<LocalTransform>(true),
                Parents = SystemAPI.GetComponentLookup<Parent>(true),
                Scales = SystemAPI.GetComponentLookup<PostTransformMatrix>(true)
            }.ScheduleParallel();
        }
    }
}
