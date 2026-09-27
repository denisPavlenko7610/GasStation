// Урок 007. Сущность-синглтон со строкой порядка.

using Unity.Entities;
using UnityEngine;

namespace GasStation.Lessons.L007
{
    public class OrderLogAuthoring : MonoBehaviour
    {
        private class Baker : Baker<OrderLogAuthoring>
        {
            public override void Bake(OrderLogAuthoring authoring) =>
                AddComponent(GetEntity(TransformUsageFlags.None), new OrderLog());
        }
    }
}
