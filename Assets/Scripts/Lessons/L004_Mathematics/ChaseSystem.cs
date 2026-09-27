// Урок 004. Системы на Unity.Mathematics.

using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace GasStation.Lessons.L004
{
    [BurstCompile]
    [UpdateBefore(typeof(TransformSystemGroup))]
    public partial struct ChaseSystem : ISystem
    {
        [BurstCompile]
        public void OnCreate(ref SystemState state) => state.RequireForUpdate<ChaseTarget>();

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            float t = (float)SystemAPI.Time.ElapsedTime;
            float dt = SystemAPI.Time.DeltaTime;

            // Цель: восьмёрка (кривая Лиссажу). math.sin/cos работают и со скалярами, и с float2/3/4.
            float3 targetPosition = float3.zero;
            foreach (var (transform, target) in SystemAPI.Query<RefRW<LocalTransform>, RefRO<ChaseTarget>>())
            {
                float2 s = math.sin(new float2(t, 2f * t) * 0.6f); // покомпонентно: (sin a, sin b)
                transform.ValueRW.Position = target.ValueRO.Center + new float3(s.x, 0f, s.y) * target.ValueRO.Size;
                targetPosition = transform.ValueRO.Position;
            }

            foreach (var (transform, chaser) in SystemAPI.Query<RefRW<LocalTransform>, RefRO<Chaser>>())
            {
                float3 toTarget = targetPosition - transform.ValueRO.Position;
                toTarget.y = 0f;                                          // swizzle-поля можно писать по отдельности
                float distance = math.length(toTarget);
                float3 direction = math.normalizesafe(toTarget);          // normalizesafe: без NaN при нулевой длине

                // Поворот: quaternion.LookRotationSafe + math.slerp. Плавность, не зависящая от FPS: 1 - exp(-k*dt).
                var look = quaternion.LookRotationSafe(direction, math.up());
                transform.ValueRW.Rotation = math.slerp(transform.ValueRO.Rotation, look, 1f - math.exp(-chaser.ValueRO.TurnRate * dt));

                // Движение вперёд по своей оси: math.forward(rotation) = rotation * (0,0,1).
                float step = math.min(chaser.ValueRO.Speed * dt, math.max(0f, distance - chaser.ValueRO.StopDistance));
                transform.ValueRW.Position += math.forward(transform.ValueRO.Rotation) * step;
            }
        }
    }
}
