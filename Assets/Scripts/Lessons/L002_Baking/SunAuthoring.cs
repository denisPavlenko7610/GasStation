// Урок 002. Солнце: его surfaceRadius читают бейкеры планет.

using Unity.Entities;
using UnityEngine;

namespace GasStation.Lessons.L002
{
    public class SunAuthoring : MonoBehaviour
    {
        public float surfaceRadius = 1.5f;
        public float bobAmplitude = 1f;
        public float bobFrequency = 0.5f;

        private class Baker : Baker<SunAuthoring>
        {
            public override void Bake(SunAuthoring authoring)
            {
                var entity = GetEntity(TransformUsageFlags.Dynamic);
                AddComponent(entity, new Bob
                {
                    Amplitude = authoring.bobAmplitude,
                    Frequency = authoring.bobFrequency,
                    BaseY = GetComponent<Transform>().position.y
                });
            }
        }
    }
}
