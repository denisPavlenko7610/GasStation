# Урок 003. Окна редактора

Открой сцену `L002_Baking` и нажми Play.

- **Hierarchy** — внизу узел мира (Editor World / Default World) с сущностями. Выдели сущность — Inspector покажет её компоненты.
- **Window > Entities > Hierarchy** — режимы данных (кружок справа вверху): Authoring (GameObject'ы), Runtime (сущности), Mixed.
- **Inspector сущности** — вкладка Components: значения компонентов. В Runtime-режиме поля можно менять руками для проверки.
- **Window > Entities > Systems** — все системы по группам, время каждой, выключение галочкой. Фильтр `sd=` показывает соседей по порядку.
- **Window > Entities > Components** — поиск типа компонента и сущностей с ним.
- **Window > Entities > Archetypes** — архетипы, число сущностей и заполненность чанков (память).
- **Profiler > Entities Structural Changes** — кто и сколько делает структурных изменений.

Имена вида `Entity(12:1)` — подсцена закрыта, имена берутся из authoring только при открытой подсцене.
