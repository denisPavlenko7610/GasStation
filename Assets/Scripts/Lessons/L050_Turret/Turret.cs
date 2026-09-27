// Урок 050. Практика: турель поворачивает ствол к ближайшей цели.
// Собирает модуль 5: иерархия (башня — ребёнок основания), поворот ребёнка в локальных координатах,
// поиск ближайшего в job, цели двигаются. Сцена L050_Turret.

using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace GasStation.Lessons.L050
{
    public struct Turret : IComponentData
    {
        public Entity Head;     // дочерняя сущность, которую поворачиваем
        public float TurnSpeed;
    }

    public struct TurretTarget : IComponentData
    {
        public float Phase;
    }

    [BurstCompile]
    [UpdateBefore(typeof(TransformSystemGroup))]
    public partial struct TurretSystem : ISystem
    {
        private EntityQuery _targets;

        public void OnCreate(ref SystemState state)
        {
            _targets = SystemAPI.QueryBuilder().WithAll<TurretTarget, LocalTransform>().Build();
            state.RequireForUpdate<Turret>();
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            float t = (float)SystemAPI.Time.ElapsedTime;
            float dt = SystemAPI.Time.DeltaTime;

            // Цели кружат (корневые сущности: LocalTransform = мировые координаты).
            foreach (var (transform, target) in SystemAPI.Query<RefRW<LocalTransform>, RefRO<TurretTarget>>())
            {
                float a = t * 0.5f + target.ValueRO.Phase;
                transform.ValueRW.Position = new float3(math.cos(a) * 8f, 1f, math.sin(a * 1.3f) * 8f);
            }

            var targetPositions = _targets.ToComponentDataArray<LocalTransform>(Allocator.Temp);

            foreach (var (turret, baseWorld) in SystemAPI.Query<RefRO<Turret>, RefRO<LocalToWorld>>())
            {
                float3 origin = baseWorld.ValueRO.Position;
                float best = float.MaxValue;
                float3 aim = origin + baseWorld.ValueRO.Forward;
                foreach (var target in targetPositions)
                {
                    float d = math.distancesq(origin, target.Position);
                    if (d < best) { best = d; aim = target.Position; }
                }

                // Голова — ребёнок: её поворот задаётся ОТНОСИТЕЛЬНО основания. Переводим мировое направление в локальное.
                float3 worldDir = aim - origin;
                worldDir.y = 0f;
                quaternion baseRotation = baseWorld.ValueRO.Rotation;
                float3 localDir = math.mul(math.inverse(baseRotation), worldDir);
                var desired = quaternion.LookRotationSafe(localDir, math.up());

                var head = SystemAPI.GetComponentRW<LocalTransform>(turret.ValueRO.Head);
                head.ValueRW.Rotation = math.slerp(head.ValueRO.Rotation, desired, 1f - math.exp(-turret.ValueRO.TurnSpeed * dt));
            }
        }
    }
}
