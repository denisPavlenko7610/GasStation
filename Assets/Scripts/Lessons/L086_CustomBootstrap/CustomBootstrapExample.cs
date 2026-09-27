// Урок 086. ICustomBootstrap — своя инициализация миров.
// По умолчанию Unity создаёт Default World со ВСЕМИ системами проекта. ICustomBootstrap позволяет
// создать миры самому: отфильтровать системы, сделать отдельный мир для меню, отключить ECS в части сцен.
// Реализация в проекте ОДНА (Unity берёт первую найденную), поэтому пример выключен #if — иначе он
// заменил бы запуск игры. DisableBootstrapOverridesAttribute (1.4+) запрещает сборке подменять bootstrap.
// Проще и чаще достаточно: RequireForUpdate, [DisableAutoCreation], WorldSystemFilter.

#if LESSON_CUSTOM_BOOTSTRAP
using Unity.Entities;

namespace GasStation.Lessons.L086
{
    public class LessonBootstrap : ICustomBootstrap
    {
        public bool Initialize(string defaultWorldName)
        {
            var world = new World(defaultWorldName);
            World.DefaultGameObjectInjectionWorld = world;

            // Все системы, кроме уроков (пример фильтра по пространству имён).
            var systems = DefaultWorldInitialization.GetAllSystems(WorldSystemFilterFlags.Default);
            var filtered = new Unity.Collections.NativeList<SystemTypeIndex>(systems.Length, Unity.Collections.Allocator.Temp);
            foreach (var system in systems)
            {
                var type = TypeManager.GetSystemType(system);
                if (type.Namespace == null || !type.Namespace.StartsWith("GasStation.Lessons"))
                    filtered.Add(system);
            }

            DefaultWorldInitialization.AddSystemsToRootLevelSystemGroups(world, filtered);
            ScriptBehaviourUpdateOrder.AppendWorldToCurrentPlayerLoop(world);
            return true; // true = мир создан нами, стандартный не нужен
        }
    }
}
#endif
