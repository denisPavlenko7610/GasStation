// Урок 008. Сущность-флаг: Stepper + отметки систем.

using Unity.Entities;
using UnityEngine;

namespace GasStation.Lessons.L008
{
    public class StepperAuthoring : MonoBehaviour
    {
        private class Baker : Baker<StepperAuthoring>
        {
            public override void Bake(StepperAuthoring authoring)
            {
                var entity = GetEntity(TransformUsageFlags.None);
                AddComponent(entity, new Stepper());
                AddComponent(entity, new RanMask());
            }
        }
    }
}
