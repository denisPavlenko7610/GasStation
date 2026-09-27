// Урок 008. Когда система работает.
//  * RequireForUpdate<T>() — нужна хотя бы одна сущность с T (все условия через И).
//  * RequireForUpdate(query) — нужна хотя бы одна сущность под запрос (можно WithNone и т. п.).
//  * RequireAnyForUpdate(...) — хватит любой из перечисленных.
//  * state.Enabled = false — выключить систему вручную (так же, как галочка в окне Systems).
//  * [DisableAutoCreation] — не создавать систему автоматически вовсе (урок 005).
// Сцена L008_RunConditions: каждые 2 с меняется «шаг» — на сущность-флаг добавляются/снимаются теги,
// TextMesh показывает, какие системы отработали в этом кадре.

using Unity.Burst;
using Unity.Entities;
using UnityEngine;

namespace GasStation.Lessons.L008
{
    public struct Stepper : IComponentData { public int Step; public float Timer; }
    public struct RanMask : IComponentData { public int Bits; }
    public struct Red : IComponentData { }
    public struct Blue : IComponentData { }
    public struct Blocked : IComponentData { }

    [UpdateInGroup(typeof(InitializationSystemGroup))]
    public partial struct StepperSystem : ISystem
    {
        public void OnCreate(ref SystemState state) => state.RequireForUpdate<Stepper>();

        public void OnUpdate(ref SystemState state)
        {
            var entity = SystemAPI.GetSingletonEntity<Stepper>();
            var stepper = SystemAPI.GetComponent<Stepper>(entity);
            SystemAPI.SetComponent(entity, new RanMask()); // сбрасываем отметки кадра
            stepper.Timer += SystemAPI.Time.DeltaTime;
            if (stepper.Timer >= 2f)
            {
                stepper.Timer = 0f;
                stepper.Step = (stepper.Step + 1) % 4;
                var em = state.EntityManager;
                em.RemoveComponent(entity, new ComponentTypeSet(typeof(Red), typeof(Blue), typeof(Blocked)));
                if (stepper.Step == 1) em.AddComponent<Red>(entity);
                if (stepper.Step == 2) { em.AddComponent<Blue>(entity); em.AddComponent<Blocked>(entity); }

                // Включаем/выключаем чужую систему по её handle.
                var handle = state.WorldUnmanaged.GetExistingUnmanagedSystem<ManuallyToggledSystem>();
                state.WorldUnmanaged.ResolveSystemStateRef(handle).Enabled = stepper.Step != 3;
            }
            SystemAPI.SetComponent(entity, stepper);
        }
    }

    [BurstCompile]
    public partial struct RequireAnySystem : ISystem
    {
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<RanMask>();
            // Принимает запросы, а не типы: по запросу на каждый вариант.
            state.RequireAnyForUpdate(SystemAPI.QueryBuilder().WithAll<Red>().Build(),
                SystemAPI.QueryBuilder().WithAll<Blue>().Build());
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state) => SystemAPI.GetSingletonRW<RanMask>().ValueRW.Bits |= 1;
    }

    [BurstCompile]
    public partial struct RequireQuerySystem : ISystem
    {
        public void OnCreate(ref SystemState state)
        {
            // Работает, пока есть Stepper БЕЗ тега Blocked.
            state.RequireForUpdate(SystemAPI.QueryBuilder().WithAll<Stepper>().WithNone<Blocked>().Build());
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state) => SystemAPI.GetSingletonRW<RanMask>().ValueRW.Bits |= 2;
    }

    [BurstCompile]
    public partial struct ManuallyToggledSystem : ISystem
    {
        public void OnCreate(ref SystemState state) => state.RequireForUpdate<RanMask>();

        [BurstCompile]
        public void OnUpdate(ref SystemState state) => SystemAPI.GetSingletonRW<RanMask>().ValueRW.Bits |= 4;
    }

    [UpdateInGroup(typeof(PresentationSystemGroup))]
    public partial class RunConditionLabelSystem : SystemBase
    {
        private TextMesh _label;

        protected override void OnCreate() => RequireForUpdate<Stepper>();

        protected override void OnUpdate()
        {
            if (_label == null)
                _label = GameObject.Find("RunLog")?.GetComponent<TextMesh>();
            if (_label == null)
                return;

            int step = SystemAPI.GetSingleton<Stepper>().Step;
            int bits = SystemAPI.GetSingleton<RanMask>().Bits;
            string[] steps = { "нет флагов", "Red", "Blue + Blocked", "нет флагов, ToggledSystem выключена" };
            _label.text = $"Шаг {step}: {steps[step]}\n" +
                          $"RequireAny(Red|Blue): {Mark(bits, 1)}\n" +
                          $"Require(query без Blocked): {Mark(bits, 2)}\n" +
                          $"ManuallyToggled: {Mark(bits, 4)}";
        }

        private static string Mark(int bits, int bit) => (bits & bit) != 0 ? "работает" : "—";
    }
}
