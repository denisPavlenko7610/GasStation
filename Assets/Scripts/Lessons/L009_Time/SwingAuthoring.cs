// Урок 009. Качели: fixedStep — двигать в FixedStepSimulationSystemGroup.

using Unity.Entities;
using UnityEngine;

namespace GasStation.Lessons.L009
{
    public class SwingAuthoring : MonoBehaviour
    {
        public bool fixedStep;

        private class Baker : Baker<SwingAuthoring>
        {
            public override void Bake(SwingAuthoring authoring)
            {
                var entity = GetEntity(TransformUsageFlags.Dynamic);
                AddComponent(entity, new Swing { Origin = GetComponent<Transform>().position });
                if (authoring.fixedStep)
                    AddComponent<FixedSwing>(entity);
            }
        }
    }
}
