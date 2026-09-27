// Урок 006. ISystem против SystemBase.
// ISystem (struct): быстрый, Burst целиком; OnCreate/OnUpdate/OnDestroy + ISystemStartStop для Start/Stop.
// SystemBase (class): можно трогать managed-мир (GameObject, UI, string), но без Burst в OnUpdate.
// OnStartRunning/OnStopRunning вызываются, когда система начинает/перестаёт обновляться (RequireForUpdate).

using Unity.Burst;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

namespace GasStation.Lessons.L006
{
    [BurstCompile]
    public partial struct SwitchSystem : ISystem
    {
        public void OnCreate(ref SystemState state) => state.RequireForUpdate<Switch>();

        public void OnUpdate(ref SystemState state)
        {
            var entity = SystemAPI.GetSingletonEntity<Switch>();
            var sw = SystemAPI.GetComponentRW<Switch>(entity);
            sw.ValueRW.Timer += SystemAPI.Time.DeltaTime;
            if (sw.ValueRO.Timer < sw.ValueRO.Period)
                return;

            sw.ValueRW.Timer = 0f;
            // Добавление/удаление компонента — структурное изменение; ссылку sw после него использовать нельзя.
            if (SystemAPI.HasComponent<Active>(entity))
                state.EntityManager.RemoveComponent<Active>(entity);
            else
                state.EntityManager.AddComponent<Active>(entity);
        }
    }

    [BurstCompile]
    [UpdateBefore(typeof(TransformSystemGroup))]
    public partial struct SpinWhileActiveSystem : ISystem, ISystemStartStop
    {
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<Active>();
            state.RequireForUpdate<Spinner>();
            // OnCreate/OnDestroy вызываются в КАЖДОМ мире, где создана система (и в игре), — логов тут нет.
        }

        public void OnStartRunning(ref SystemState state) => Debug.Log("[L006] OnStartRunning — Active появился");

        public void OnStopRunning(ref SystemState state) => Debug.Log("[L006] OnStopRunning — Active пропал");

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            float angle = 3f * SystemAPI.Time.DeltaTime;
            foreach (var transform in SystemAPI.Query<RefRW<LocalTransform>>().WithAll<Spinner>())
                transform.ValueRW = transform.ValueRO.RotateY(angle);
        }
    }

    // Managed-система: ищет GameObject и пишет в TextMesh. Такое в ISystem с Burst невозможно.
    public partial class StatusLabelSystem : SystemBase
    {
        private TextMesh _label;

        protected override void OnCreate() => RequireForUpdate<Switch>();

        protected override void OnUpdate()
        {
            if (_label == null)
                _label = GameObject.Find("Status")?.GetComponent<TextMesh>();
            if (_label == null)
                return;

            bool active = SystemAPI.HasComponent<Active>(SystemAPI.GetSingletonEntity<Switch>());
            _label.text = active ? "Active: кубы крутятся" : "Sleeping: система вращения стоит";
        }
    }
}
