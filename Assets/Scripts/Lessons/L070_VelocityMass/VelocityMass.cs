// Урок 070. Скорость, масса, силы.
// PhysicsVelocity { Linear, Angular } — пишешь напрямую (аналог rigidbody.velocity).
// Силы/импульсы: PhysicsComponentExtensions (ApplyLinearImpulse, ApplyImpulse в точке) — используют PhysicsMass.
// Unity Physics stateless: нет «сна» тел и накопления сил между шагами — силу применяй каждый шаг.
// Система — в PhysicsSystemGroup до симуляции, иначе импульс попадёт в следующий шаг.

using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;
using Unity.Physics.Extensions;
using Unity.Physics.Systems;

namespace GasStation.Lessons.L070
{
    public struct Jumper : IComponentData
    {
        public float Impulse;
        public float Cooldown;
        public float Timer;
    }

    [BurstCompile]
    [UpdateInGroup(typeof(PhysicsSystemGroup))]
    [UpdateBefore(typeof(PhysicsSimulationGroup))]
    public partial struct JumpSystem : ISystem
    {
        public void OnCreate(ref SystemState state) => state.RequireForUpdate<Jumper>();

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            float dt = SystemAPI.Time.DeltaTime; // здесь это фиксированный шаг
            foreach (var (jumper, velocity, mass) in SystemAPI.Query<RefRW<Jumper>, RefRW<PhysicsVelocity>, RefRO<PhysicsMass>>())
            {
                jumper.ValueRW.Timer -= dt;
                if (jumper.ValueRO.Timer > 0f)
                    continue;
                jumper.ValueRW.Timer = jumper.ValueRO.Cooldown;
                // Импульс учитывает массу: тяжёлые подпрыгнут ниже.
                velocity.ValueRW.ApplyLinearImpulse(mass.ValueRO, new float3(0f, jumper.ValueRO.Impulse, 0f));
                velocity.ValueRW.Angular += new float3(0f, 2f, 0f); // закрутить
            }
        }
    }
    // Гравитация: глобально — PhysicsStep (PhysicsStepAuthoring); на тело — PhysicsGravityFactor (0 = невесомость).
}
