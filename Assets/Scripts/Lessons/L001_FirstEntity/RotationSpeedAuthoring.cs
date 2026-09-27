// Урок 001. Authoring + Baker.
// Authoring — MonoBehaviour для редактора; Baker превращает его в компоненты сущности.
// Запекаются только объекты ВНУТРИ SubScene.

using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace GasStation.Lessons.L001
{
    public class RotationSpeedAuthoring : MonoBehaviour
    {
        public float degreesPerSecond = 90f;

        private class Baker : Baker<RotationSpeedAuthoring>
        {
            public override void Bake(RotationSpeedAuthoring authoring)
            {
                // Dynamic — сущность будет двигаться: получит LocalTransform.
                var entity = GetEntity(TransformUsageFlags.Dynamic);
                AddComponent(entity, new RotationSpeed { RadiansPerSecond = math.radians(authoring.degreesPerSecond) });
            }
        }
    }
}
