# Урок 085. Навигация для сущностей

- `NavMeshAgent` — компонент GameObject'а, для сущностей не работает.
- `UnityEngine.Experimental.AI.NavMeshQuery` в Unity 6.6 помечен `[Obsolete]` с отсылкой к **`NavWorld`** (проверено через рефлексию в этом проекте).
- `Unity.AI.Navigation.LowLevel.NavWorld` (6.6) — низкоуровневый доступ к запечённому NavMesh: `GetDefaultWorld`, `MapLocation`, `BeginFindPath`/`ContinueFindPath`/`EndFindPath`, `GetResultFromFindPath`, `Raycast`, `AddDependency` для jobs.
- Чего нет: агентов, избегания столкновений, сглаживания пути (string pulling частично через `GetPortalPoints`), ECS-компонентов. Это пишешь сам:
  1. запрос пути → точки в `DynamicBuffer<Waypoint>` (урок 014);
  2. движение по точкам (урок 014);
  3. избегание соседей — spatial hash (урок 057) + отталкивание (как separation в boids, урок 060).
- Альтернативы без NavMesh: сетка + A* в Burst-job'е, flow field для толп (один расчёт на всех к одной цели).
- API новое — перед использованием в проекте прочитай документацию своей версии Unity: сигнатуры могут меняться.
