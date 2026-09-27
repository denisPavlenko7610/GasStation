// Урок 087. Загрузка и выгрузка подсцен из кода.
// SubScene с AutoLoadScene=true грузится сама. Для уровней/зон — вручную: SceneSystem.LoadSceneAsync(world, ref).
// Ссылку на подсцену хранят как EntitySceneReference (в бейкере: new EntitySceneReference(sceneAsset)).
// Загрузка асинхронная: сущности появятся через несколько кадров; проверка — SceneSystem.IsSceneLoaded.
// Выгрузка: UnloadScene(world, sceneEntity) — удаляет все сущности подсцены.

using Unity.Entities;
using Unity.Entities.Serialization;
using Unity.Scenes;
using UnityEngine;

namespace GasStation.Lessons.L087
{
    public struct LevelToLoad : IComponentData
    {
        public EntitySceneReference Scene;
        public Entity LoadedScene; // «сущность сцены» — хэндл для проверки и выгрузки
        public bool Requested;
    }

    public class LevelToLoadAuthoring : MonoBehaviour
    {
#if UNITY_EDITOR
        public UnityEditor.SceneAsset scene; // SceneAsset есть только в редакторе — поле под #if
#endif

        private class Baker : Baker<LevelToLoadAuthoring>
        {
            public override void Bake(LevelToLoadAuthoring authoring)
            {
#if UNITY_EDITOR
                AddComponent(GetEntity(TransformUsageFlags.None), new LevelToLoad { Scene = new EntitySceneReference(authoring.scene) });
#endif
            }
        }
    }

    public partial struct LevelLoaderSystem : ISystem
    {
        public void OnCreate(ref SystemState state) => state.RequireForUpdate<LevelToLoad>();

        public void OnUpdate(ref SystemState state)
        {
            var level = SystemAPI.GetSingletonRW<LevelToLoad>();
            if (!level.ValueRO.Requested)
            {
                level.ValueRW.Requested = true;
                level.ValueRW.LoadedScene = SceneSystem.LoadSceneAsync(state.WorldUnmanaged, level.ValueRO.Scene);
                return;
            }

            // Пример условия выгрузки: пусть будет 30 секунд.
            if (SceneSystem.IsSceneLoaded(state.WorldUnmanaged, level.ValueRO.LoadedScene) &&
                SystemAPI.Time.ElapsedTime > 30.0)
            {
                SceneSystem.UnloadScene(state.WorldUnmanaged, level.ValueRO.LoadedScene);
                state.Enabled = false;
            }
        }
    }
    // LoadParameters: AutoLoad=false — только загрузить метаданные (секции грузить потом по одной, урок 088).
}
