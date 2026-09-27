// Урок 078. Практика физики: дождь шаров, зона-триггер, прыжки.
// Собирает модуль 8: спавн физических тел (Rigidbody-префаб), импульсы в PhysicsSystemGroup (070),
// триггер-события (072), цвет по состоянию (063). Сцена L078_PhysicsPractice:
// шары падают на пол; попав в зелёную зону, краснеют и подпрыгивают. Лишние шары удаляются.

using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;
using Unity.Physics.Extensions;
using Unity.Physics.Systems;
using Unity.Rendering;
using Unity.Transforms;
using GasStation.Lessons.L072;

namespace GasStation.Lessons.L078
{
    public struct BallRain : IComponentData
    {
        public Entity Prefab;
        public float Timer;
        public int Spawned;
        public Random Random;
    }

    [BurstCompile]
    public partial struct BallRainSystem : ISystem
    {
        public void OnCreate(ref SystemState state) => state.RequireForUpdate<BallRain>();

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            var rain = SystemAPI.GetSingletonRW<BallRain>();
            rain.ValueRW.Timer -= SystemAPI.Time.DeltaTime;
            if (rain.ValueRO.Timer > 0f || rain.ValueRO.Spawned >= 300)
                return;
            rain.ValueRW.Timer = 0.05f;
            rain.ValueRW.Spawned++;
            var p = rain.ValueRW.Random.NextFloat2(-6f, 6f);
            var prefab = rain.ValueRO.Prefab;

            var ball = state.EntityManager.Instantiate(prefab);
            state.EntityManager.SetComponentData(ball, LocalTransform.FromPosition(new float3(p.x, 12f, p.y)));
            state.EntityManager.AddComponentData(ball, new InZone());
            state.EntityManager.AddComponentData(ball, new URPMaterialPropertyBaseColor { Value = new float4(0.8f, 0.8f, 0.8f, 1f) });
        }
    }

    // Реакция на зону — ПОСЛЕ всей PhysicsSystemGroup. Менять скорость/позицию/коллайдер динамических тел
    // между началом и концом шага физики нельзя (InvalidOperationException) — проверено в этом уроке.
    [BurstCompile]
    [UpdateInGroup(typeof(FixedStepSimulationSystemGroup))]
    [UpdateAfter(typeof(PhysicsSystemGroup))]
    public partial struct ZoneReactionSystem : ISystem
    {
        public void OnCreate(ref SystemState state) => state.RequireForUpdate<InZone>();

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            foreach (var (inZone, velocity, mass, color) in SystemAPI
                         .Query<RefRW<InZone>, RefRW<PhysicsVelocity>, RefRO<PhysicsMass>, RefRW<URPMaterialPropertyBaseColor>>())
            {
                if (inZone.ValueRO.Frames == 0)
                    continue;
                color.ValueRW.Value = new float4(1f, 0.2f, 0.2f, 1f);
                if (velocity.ValueRO.Linear.y <= 0.1f)
                    velocity.ValueRW.ApplyLinearImpulse(mass.ValueRO, new float3(0f, 6f, 0f));
                inZone.ValueRW.Frames = 0;
            }
        }
    }
}
