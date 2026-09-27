// Урок 047. Authoring «машины», за которой следует камера.

using Unity.Entities;
using UnityEngine;

namespace GasStation.Lessons.L047
{
    public class CarAuthoring : MonoBehaviour
    {
        public float radius = 10f;
        public float speed = 0.4f;

        private class Baker : Baker<CarAuthoring>
        {
            public override void Bake(CarAuthoring authoring)
            {
                var entity = GetEntity(TransformUsageFlags.Dynamic);
                AddComponent<CameraTarget>(entity);
                AddComponent(entity, new CircleDriver { Radius = authoring.radius, Speed = authoring.speed });
            }
        }
    }
}
