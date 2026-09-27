// Уроки 101–103. Authoring: isSpawner — объект-спавнер со ссылкой на префаб; иначе — сам ghost-куб
// (на префабе рядом должен быть GhostAuthoringComponent: Owner Predicted, Has Owner).

using Unity.Entities;
using UnityEngine;

namespace GasStation.Lessons.Netcode
{
    public class NetCubeAuthoring : MonoBehaviour
    {
        public bool isSpawner;
        public GameObject cubePrefab;

        private class Baker : Baker<NetCubeAuthoring>
        {
            public override void Bake(NetCubeAuthoring authoring)
            {
                if (authoring.isSpawner)
                {
                    AddComponent(GetEntity(TransformUsageFlags.None), new CubeSpawner
                    {
                        Prefab = GetEntity(authoring.cubePrefab, TransformUsageFlags.Dynamic)
                    });
                    return;
                }

                var entity = GetEntity(TransformUsageFlags.Dynamic);
                AddComponent<NetCube>(entity);
                AddComponent<CubeInput>(entity); // буфер ввода и отправку создаст Netcode (Auto Command Target)
            }
        }
    }
}
