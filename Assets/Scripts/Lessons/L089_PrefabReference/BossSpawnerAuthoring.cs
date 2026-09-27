// Урок 089. EntityPrefabReference — префаб, который грузится по требованию.
// Обычная ссылка на префаб (урок 033) запекает его в подсцену: он в памяти всегда.
// EntityPrefabReference — «слабая» ссылка: префаб запекается отдельно и грузится, когда нужен
// (редкие враги, DLC, скины). Загрузка: добавить RequestEntityPrefabLoaded; готово — появится PrefabLoadResult.

using Unity.Entities;
using Unity.Entities.Serialization;
using Unity.Scenes;
using UnityEngine;

namespace GasStation.Lessons.L089
{
    public struct BossSpawner : IComponentData
    {
        public EntityPrefabReference BossPrefab;
        public bool Spawned;
    }

    public class BossSpawnerAuthoring : MonoBehaviour
    {
        public GameObject bossPrefab;

        private class Baker : Baker<BossSpawnerAuthoring>
        {
            public override void Bake(BossSpawnerAuthoring authoring) =>
                AddComponent(GetEntity(TransformUsageFlags.None), new BossSpawner { BossPrefab = new EntityPrefabReference(authoring.bossPrefab) });
        }
    }

    public partial struct BossSpawnSystem : ISystem
    {
        public void OnCreate(ref SystemState state) => state.RequireForUpdate<BossSpawner>();

        public void OnUpdate(ref SystemState state)
        {
            var entity = SystemAPI.GetSingletonEntity<BossSpawner>();
            var spawner = SystemAPI.GetComponent<BossSpawner>(entity);
            if (spawner.Spawned)
                return;

            // 1) Запросить загрузку (один раз).
            if (!SystemAPI.HasComponent<RequestEntityPrefabLoaded>(entity))
            {
                state.EntityManager.AddComponentData(entity, new RequestEntityPrefabLoaded { Prefab = spawner.BossPrefab });
                return;
            }

            // 2) Ждать результата (несколько кадров).
            if (!SystemAPI.HasComponent<PrefabLoadResult>(entity))
                return;

            // 3) Готово — префаб-сущность в PrefabRoot, дальше обычный Instantiate.
            var prefab = SystemAPI.GetComponent<PrefabLoadResult>(entity).PrefabRoot;
            state.EntityManager.Instantiate(prefab);
            spawner.Spawned = true;
            SystemAPI.SetComponent(entity, spawner);
        }
    }
}
