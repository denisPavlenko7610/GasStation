// Урок 007. Группы систем и порядок.
// Стандартные корневые группы: Initialization -> Simulation -> Presentation (раз в кадр).
// Порядок внутри группы: [UpdateBefore]/[UpdateAfter] (только между системами одной группы),
// [UpdateInGroup(..., OrderFirst/OrderLast = true)]. Без атрибутов порядок не гарантирован.
// Сцена L007_SystemGroups: каждая система дописывает букву в строку-синглтон, TextMesh показывает порядок за кадр.
// Смотри тот же порядок в Window > Entities > Systems (группа LessonOrderGroup).

using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

namespace GasStation.Lessons.L007
{
    public struct OrderLog : IComponentData
    {
        public FixedString64Bytes Text; // unmanaged-строка фиксированной длины — можно в Burst
    }

    // Своя группа. Группы можно вкладывать и ставить в порядок так же, как системы.
    [UpdateInGroup(typeof(SimulationSystemGroup))]
    [UpdateBefore(typeof(TransformSystemGroup))]
    public partial class LessonOrderGroup : ComponentSystemGroup
    {
    }

    // Объявлены в «перепутанном» порядке специально: порядок задают атрибуты, а не место в файле.
    [BurstCompile]
    [UpdateInGroup(typeof(LessonOrderGroup))]
    [UpdateAfter(typeof(SystemB))]
    public partial struct SystemC : ISystem
    {
        public void OnCreate(ref SystemState state) => state.RequireForUpdate<OrderLog>();

        [BurstCompile]
        public void OnUpdate(ref SystemState state) => SystemAPI.GetSingletonRW<OrderLog>().ValueRW.Text.Append('C');
    }

    [BurstCompile]
    [UpdateInGroup(typeof(LessonOrderGroup), OrderLast = true)]
    public partial struct SystemZ : ISystem
    {
        public void OnCreate(ref SystemState state) => state.RequireForUpdate<OrderLog>();

        [BurstCompile]
        public void OnUpdate(ref SystemState state) => SystemAPI.GetSingletonRW<OrderLog>().ValueRW.Text.Append('Z');
    }

    [BurstCompile]
    [UpdateInGroup(typeof(LessonOrderGroup))]
    public partial struct SystemB : ISystem
    {
        public void OnCreate(ref SystemState state) => state.RequireForUpdate<OrderLog>();

        [BurstCompile]
        public void OnUpdate(ref SystemState state) => SystemAPI.GetSingletonRW<OrderLog>().ValueRW.Text.Append('B');
    }

    [BurstCompile]
    [UpdateInGroup(typeof(LessonOrderGroup), OrderFirst = true)]
    public partial struct SystemA : ISystem
    {
        public void OnCreate(ref SystemState state) => state.RequireForUpdate<OrderLog>();

        [BurstCompile]
        public void OnUpdate(ref SystemState state) => SystemAPI.GetSingletonRW<OrderLog>().ValueRW.Text = "A";
    }

    // Показывает строку после симуляции; SystemA каждый кадр начинает её заново.
    [UpdateInGroup(typeof(PresentationSystemGroup))]
    public partial class OrderLabelSystem : SystemBase
    {
        private TextMesh _label;

        protected override void OnCreate() => RequireForUpdate<OrderLog>();

        protected override void OnUpdate()
        {
            if (_label == null)
                _label = GameObject.Find("Order")?.GetComponent<TextMesh>();
            if (_label != null)
                _label.text = "Порядок за кадр: " + SystemAPI.GetSingleton<OrderLog>().Text;
        }
    }
}
