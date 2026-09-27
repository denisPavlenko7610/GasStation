// Урок 009. Время и фиксированный шаг.
//  * SystemAPI.Time — время мира: DeltaTime, ElapsedTime. Зависит от Time.timeScale (пауза = 0).
//  * FixedStepSimulationSystemGroup — вызывается с постоянным шагом (Timestep, по умолчанию 1/60),
//    0..N раз за кадр. Там работает физика; туда же — логика, которой нужен стабильный шаг.
// Сцена L009_Time: оба куба качаются по одной формуле. Левый — в Simulation (каждый кадр, плавно),
// правый — в FixedStep с шагом 0.2 с (5 раз в секунду, рывками). Жёлтая сфера — пауза timeScale каждые 3 с.
// Костыль: встроенной интерполяции между фиксированными шагами нет (кроме сглаживания тел в Unity Physics) —
// для плавной картинки храни прошлую позицию и интерполируй сам.

using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace GasStation.Lessons.L009
{
    public struct Swing : IComponentData
    {
        public float3 Origin;
    }

    public struct FixedSwing : IComponentData
    {
    }

    [BurstCompile]
    [UpdateBefore(typeof(TransformSystemGroup))]
    public partial struct VariableSwingSystem : ISystem
    {
        public void OnCreate(ref SystemState state) => state.RequireForUpdate<Swing>();

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            float time = (float)SystemAPI.Time.ElapsedTime;
            foreach (var (transform, swing) in SystemAPI.Query<RefRW<LocalTransform>, RefRO<Swing>>().WithNone<FixedSwing>())
                transform.ValueRW.Position = swing.ValueRO.Origin + new float3(0f, math.sin(time * 2f) * 2f, 0f);
        }
    }

    [BurstCompile]
    [UpdateInGroup(typeof(FixedStepSimulationSystemGroup))]
    public partial struct FixedSwingSystem : ISystem, ISystemStartStop
    {
        private float _previousTimestep;

        public void OnCreate(ref SystemState state) => state.RequireForUpdate<FixedSwing>();

        // OnCreate вызывается в любом мире (и в игре), а Start/Stop — только когда есть данные урока.
        // Шаг задаётся на самой группе; группа — managed-объект, поэтому здесь без Burst.
        public void OnStartRunning(ref SystemState state)
        {
            var group = state.World.GetExistingSystemManaged<FixedStepSimulationSystemGroup>();
            _previousTimestep = group.Timestep;
            group.Timestep = 0.2f;
        }

        public void OnStopRunning(ref SystemState state)
        {
            var group = state.World.GetExistingSystemManaged<FixedStepSimulationSystemGroup>();
            if (group != null)
                group.Timestep = _previousTimestep;
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            // Внутри группы SystemAPI.Time — время фиксированного шага.
            float time = (float)SystemAPI.Time.ElapsedTime;
            foreach (var (transform, swing) in SystemAPI.Query<RefRW<LocalTransform>, RefRO<Swing>>().WithAll<FixedSwing>())
                transform.ValueRW.Position = swing.ValueRO.Origin + new float3(0f, math.sin(time * 2f) * 2f, 0f);
        }
    }
}
