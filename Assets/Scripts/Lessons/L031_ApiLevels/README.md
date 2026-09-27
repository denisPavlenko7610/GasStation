# Урок 031. SystemAPI, EntityManager, SystemState

| API | Где | Что даёт |
|---|---|---|
| `SystemAPI` | только внутри систем и IJobEntity (генерация кода) | Query, Get/SetComponent, синглтоны, lookups, Time. Сам завершает нужные jobs и кэширует handles |
| `state.EntityManager` | главный поток | Всё, включая структурные изменения. Каждый вызов может ждать завершения jobs (sync point) |
| `SystemState` (`state`) | параметр ISystem | Dependency, RequireForUpdate, World, EntityManager, Enabled |
| `EntityCommandBuffer` | где угодно, в том числе jobs | Отложенные структурные изменения (урок 036) |
| Lookups / TypeHandles | jobs | Случайный доступ / доступ к чанкам (уроки 026, 028) |

- Внутри системы предпочитай `SystemAPI` — он безопаснее и быстрее за счёт кэша.
- Вне систем (MonoBehaviour, тесты): `World.DefaultGameObjectInjectionWorld.EntityManager` + `EntityQuery`.
- Из MonoBehaviour не держи Entity/EntityQuery долго без проверки — мир может пересоздаться (выход из Play, загрузка сцены).
