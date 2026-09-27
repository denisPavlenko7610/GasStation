// Урок 068. Запрос на создание поля: меш, материал и размер стороны (side² объектов).

using Unity.Entities;
using UnityEngine;

namespace GasStation.Lessons.L068
{
    public class FieldRequestAuthoring : MonoBehaviour
    {
        public Mesh mesh;
        public Material material;
        public int side = 316; // ≈ 100 000

        private class Baker : Baker<FieldRequestAuthoring>
        {
            public override void Bake(FieldRequestAuthoring authoring) =>
                AddComponent(GetEntity(TransformUsageFlags.None), new FieldRequest
                {
                    Mesh = authoring.mesh,
                    Material = authoring.material,
                    Side = authoring.side
                });
        }
    }
}
