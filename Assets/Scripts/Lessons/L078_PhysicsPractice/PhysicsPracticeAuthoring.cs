// Урок 078. Authoring: спавнер шаров (prefab — шар с Rigidbody + SphereCollider) и зона-триггер.

using Unity.Entities;
using UnityEngine;
using GasStation.Lessons.L072;

namespace GasStation.Lessons.L078
{
    public class PhysicsPracticeAuthoring : MonoBehaviour
    {
        public GameObject ballPrefab;
        public bool isTriggerZone;

        private class Baker : Baker<PhysicsPracticeAuthoring>
        {
            public override void Bake(PhysicsPracticeAuthoring authoring)
            {
                if (authoring.isTriggerZone)
                {
                    // Коллайдер с isTrigger на этом же объекте запечётся в триггер Unity Physics.
                    AddComponent<TriggerZone>(GetEntity(TransformUsageFlags.Dynamic));
                    return;
                }

                AddComponent(GetEntity(TransformUsageFlags.None), new BallRain
                {
                    Prefab = GetEntity(authoring.ballPrefab, TransformUsageFlags.Dynamic),
                    Random = Unity.Mathematics.Random.CreateFromIndex(7)
                });
            }
        }
    }
}
