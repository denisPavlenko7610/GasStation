# Курс DOTS / ECS (Unity 6.6, Entities 6.6) — 120 уроков

Урок = папка `LNNN_Тема`: скрипты и, только где нужна наглядность, сцена `LNNN_Тема.unity` с подсценой. Открой сцену и нажми Play.
Уроки в отдельной сборке `GasStation.Lessons`, игра в их сценах не запускается.

## Отдельный трек «DOTS без ECS»
Jobs, Burst, Collections и Mathematics с обычными GameObject'ами — папка [`NoEcs`](NoEcs/README.md), 10 уроков (N01–N10).

## Что изменилось (ломает старые туториалы)
- `Entities.ForEach`, `Job.WithCode`, Aspects — удалены в 6.5 → `SystemAPI.Query`, `IJobEntity`, `IJob`.
- class-компоненты устарели в 6.6 → `UnityObjectRef<T>`, `FixedString`, `DynamicBuffer`, blob.
- ECB: `PlaybackPolicy` устарел; `CreateEntity`/`Instantiate` сразу возвращают настоящие сущности.
- `InstanceID` → `EntityId`; `PostLoadCommandBuffer` → `RequestSceneLoaded.ImportEntity`.

## Не готово / костыли
- UI, аудио, VFX, камера — на GameObject'ах; данные передаются через managed-мост.
- Скелетной анимации для сущностей нет → companion Animator или сторонние решения.
- Навигация: `NavMeshQuery` устарел, новый `NavWorld` (6.6) — только поиск пути, агентов нет.
- Unity Physics и PhysX не видят друг друга; Collider на объекте делает его физтелом (урок 002).
- Точки останова в Burst не работают — отключай Burst на время отладки.
- `TransformRef` в 6.6 скрыт и не документирован — не использовать.

## План (✅ готово, 🎬 со сценой)

**1. Основы**
1. ✅🎬 Первая сущность: Entity, Component, System, Baker
2. ✅🎬 Baking: TransformUsageFlags, ссылки, зависимости, теги, порядок систем
3. ✅ Окна редактора
4. ✅🎬 Unity.Mathematics
5. ✅🎬 Миры (World)
6. ✅🎬 ISystem и SystemBase, жизненный цикл
7. ✅🎬 Группы систем и порядок
8. ✅🎬 Условия работы системы: RequireForUpdate, Enabled
9. ✅🎬 Время и фиксированный шаг
10. ✅ Baking-системы и `[TemporaryBakingType]`

**2. Компоненты (✅):** 11 правила unmanaged · 12 теги и фильтры · 13 enableable · 14 DynamicBuffer · 15 shared · 16 синглтоны · 17 cleanup · 18 chunk-компоненты (необязательно) · 19 UnityObjectRef · 20 blob assets · 21 Entity-ссылки · 22 IDebugOnAdded/Removed

**3. Запросы (✅, 🎬 32):** 23 EntityQuery · 24 SystemAPI.Query целиком · 24a jobs за 5 минут (перед 25) · 25 IJobEntity · 26 IJobChunk · 27 change filter · 28 ComponentLookup · 29 EntityStorageInfoLookup · 30 архетипы и чанки · 31 SystemAPI vs EntityManager · 32 сравнение производительности

**4. Создание/уничтожение (✅, 🎬 34):** 33 префабы · 34 спавнер и Random · 35 структурные изменения · 36 ECB · 37 ECB-системы · 38 LinkedEntityGroup · 39 время жизни и пулинг · 40 массовые операции · 41 имена сущностей · 42 практика: волны врагов

**5. Трансформы (✅, 🎬 47, 50):** 43 LocalTransform/LocalToWorld · 44 иерархии · 45 ComputeWorldTransformMatrix · 46 статика · 47 камера за сущностью · 48 неравномерный масштаб · 49 свои трансформы · 50 практика: турель

**6. Jobs/Burst/Collections (✅, 🎬 60):** 51 IJob/IJobFor · 52 state.Dependency · 53 Burst · 54 native-контейнеры и аллокаторы · 55 safety system · 56 unsafe (необязательно) · 57 spatial hash · 58 детерминизм и Random · 59 SIMD (необязательно) · 60 практика: boids

**7. Рендер (✅, 🎬 68):** 61 как рисуются сущности · 62 смена меша/материала · 63 свойства материала · 64 RenderMeshUtility · 65 culling/LOD · 66 освещение · 67 skinned mesh · 68 практика: 100k объектов

**8. Физика (✅, 🎬 78):** 69 тела и коллайдеры · 70 скорость и масса · 71 raycast · 72 столкновения и триггеры · 73 фильтры · 74 joints · 75 character controller · 76 совместно с PhysX · 77 производительность · 78 практика: машина

**9. Гибрид (✅):** 79 граница ECS/GameObject, EntityId · 80 UI-мост · 81 ввод · 82 companion-компоненты · 83 звук и VFX по событиям · 84 анимация · 85 навигация NavWorld · 86 ICustomBootstrap

**10. Контент и сцены (✅):** 87 загрузка SubScene · 88 streaming · 89 EntityPrefabReference · 90 Content Management · 91 сохранения · 92 билд

**11. Архитектура (✅):** 93 структура проекта · 94 тесты · 95 профилирование · 96 память · 97 паттерны · 98 Netcode for Entities · 99 миграция с MonoBehaviour · 100 итоговый проект

**12. Продвинутое и собеседование (✅, 🎬 101–104 Netcode):** 101 Netcode: ghosts и снапшоты · 102 client prediction · 103 RPC и команды ввода · 104 lag compensation и тестирование сети · 105 Unity Physics изнутри: шаги симуляции, свои шаги · 106 свои шейдеры для Entities Graphics (DOTS instancing) · 107 процедурная генерация мешей в jobs · 108 GPU-driven подходы и BatchRendererGroup напрямую · 109 оптимизация памяти компонентов (упаковка, half, битовые поля) · 110 большие миры: streaming по секциям и LOD симуляции · 111 AI: utility AI и state machine на ECS · 112 behaviour/decision trees на blob · 113 массовые толпы и ORCA-избегание · 114 сохранение/загрузка и версионирование данных · 115 моддинг и данные из JSON в blob · 116 CI и сборка с подсценами · 117 разбор open-source DOTS-проектов (Megacity, Latios) · 118 типичные баги и их диагностика · 119 вопросы на собеседовании по DOTS · 120 итоговое код-ревью своего проекта
