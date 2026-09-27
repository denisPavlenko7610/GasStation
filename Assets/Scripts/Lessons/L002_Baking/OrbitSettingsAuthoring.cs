// Урок 002. Настройки без трансформа: сущность получит только OrbitSettings.

using Unity.Entities;
using UnityEngine;

namespace GasStation.Lessons.L002
{
    public class OrbitSettingsAuthoring : MonoBehaviour
    {
        [Range(0f, 5f)] public float timeScale = 1f;

        private class Baker : Baker<OrbitSettingsAuthoring>
        {
            public override void Bake(OrbitSettingsAuthoring authoring)
            {
                AddComponent(GetEntity(TransformUsageFlags.None), new OrbitSettings { TimeScale = authoring.timeScale });
            }
        }
    }
}
