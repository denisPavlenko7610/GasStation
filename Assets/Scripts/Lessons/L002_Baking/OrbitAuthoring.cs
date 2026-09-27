// Урок 002. Baker планеты.
// TransformUsageFlags: None — без трансформа; Renderable — только LocalToWorld (статика);
// Dynamic — LocalTransform + LocalToWorld (двигается); флаги от разных бейкеров складываются.
// Ловушка: с пакетом Unity Physics любой Collider делает объект Dynamic-физтелом. У примитивов он есть
// по умолчанию — в сценах уроков коллайдеры удалены.

using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace GasStation.Lessons.L002
{
    public class OrbitAuthoring : MonoBehaviour
    {
        public GameObject center; // должен лежать в той же SubScene
        public float altitude = 3f;
        public float degreesPerSecond = 45f;
        public bool isPlanet = true;

        private class Baker : Baker<OrbitAuthoring>
        {
            public override void Bake(OrbitAuthoring authoring)
            {
                if (authoring.center == null)
                    return;

                var entity = GetEntity(TransformUsageFlags.Dynamic);
                var centerEntity = GetEntity(authoring.center, TransformUsageFlags.Dynamic);

                // Чужие данные читаем через Baker.GetComponent — тогда бейкер знает о зависимости
                // и перезапечёт планету при изменении Солнца. Прямой authoring.center.GetComponent этого не даёт.
                var sun = GetComponent<SunAuthoring>(authoring.center);
                var offset = GetComponent<Transform>().position - authoring.center.transform.position;

                AddComponent(entity, new Orbit
                {
                    Center = centerEntity,
                    Radius = (sun != null ? sun.surfaceRadius : 0f) + authoring.altitude,
                    RadiansPerSecond = math.radians(authoring.degreesPerSecond),
                    Angle = math.atan2(offset.z, offset.x)
                });

                if (authoring.isPlanet)
                    AddComponent<Planet>(entity);
            }
        }
    }
}
