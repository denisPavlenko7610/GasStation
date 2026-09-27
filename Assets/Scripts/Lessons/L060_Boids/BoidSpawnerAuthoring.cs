// Урок 060. Authoring спавнера стаи.

using Unity.Entities;
using UnityEngine;

namespace GasStation.Lessons.L060
{
    public class BoidSpawnerAuthoring : MonoBehaviour
    {
        public GameObject prefab;
        public int count = 5000;

        private class Baker : Baker<BoidSpawnerAuthoring>
        {
            public override void Bake(BoidSpawnerAuthoring authoring) =>
                AddComponent(GetEntity(TransformUsageFlags.None), new BoidSpawner
                {
                    Prefab = GetEntity(authoring.prefab, TransformUsageFlags.Dynamic),
                    Count = authoring.count
                });
        }
    }
}
