// Урок 033. Префабы-сущности.
// Обычный префаб, на который ссылается authoring, при бейкинге становится сущностью-префабом
// (компонент Prefab — запросы её не видят, системы её не трогают). Instantiate копирует её со всеми
// компонентами и детьми (LinkedEntityGroup). Сцена — в уроке 034.

using Unity.Entities;
using UnityEngine;

namespace GasStation.Lessons.L033
{
    public struct Spawner : IComponentData
    {
        public Entity Prefab;
        public float Interval;
        public float Timer;
        public int Max;
        public float Radius;
        public Unity.Mathematics.Random Random;
    }

    public class SpawnerAuthoring : MonoBehaviour
    {
        public GameObject prefab; // обычный префаб из Project
        public float interval = 0.2f;
        public int max = 200;
        public float radius = 8f;

        private class Baker : Baker<SpawnerAuthoring>
        {
            public override void Bake(SpawnerAuthoring authoring)
            {
                AddComponent(GetEntity(TransformUsageFlags.None), new Spawner
                {
                    // GetEntity(префаб) запекает префаб и возвращает сущность-префаб.
                    Prefab = GetEntity(authoring.prefab, TransformUsageFlags.Dynamic),
                    Interval = authoring.interval,
                    Max = authoring.max,
                    Radius = authoring.radius,
                    // Random в ECS — struct со своим состоянием; seed не 0.
                    Random = Unity.Mathematics.Random.CreateFromIndex(1)
                });
            }
        }
    }
}
