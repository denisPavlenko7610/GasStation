# Трек «DOTS без ECS»: Jobs, Burst, Collections, Mathematics с GameObject'ами

Большая часть выигрыша DOTS доступна **без сущностей** — в обычном проекте на MonoBehaviour.
Это чаще встречается в работе, чем полный ECS: оптимизировать горячее место, не переписывая игру.

| Урок | Тема | ECS-аналог |
|---|---|---|
| N01 | Job в MonoBehaviour: запуск в Update, результат в LateUpdate | 024a, 051 |
| N02 🎬 | `IJobParallelForTransform` — 10 000 GameObject'ов двигаются в jobs | 025 |
| N03 | Burst-функции из обычного кода | 053 |
| N04 | Пакетные raycast'ы: `RaycastCommand` | 071 |
| N05 | Native-контейнеры в MonoBehaviour: жизненный цикл | 054 |
| N06 🎬 | 100 000 объектов без GameObject'ов: `Graphics.RenderMeshInstanced` + job | 068 |
| N07 | Генерация меша в jobs: `Mesh.AllocateWritableMeshData` | — |
| N08 | Поиск ближайшего среди GameObject'ов через spatial hash в job | 057 |
| N09 | Unity.Mathematics в обычном коде, конверсии | 004 |
| N10 | Что выбрать: GameObject + jobs или ECS | 079 |
