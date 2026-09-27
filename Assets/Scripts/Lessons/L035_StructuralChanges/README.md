# Урок 035. Структурные изменения и sync points

Структурное изменение — всё, что меняет архетип или набор сущностей:
`CreateEntity`, `Instantiate`, `DestroyEntity`, `Add/RemoveComponent`, `SetSharedComponent`, добавление буфера.

Почему дорого:
1. Сущность переезжает в чанк другого архетипа — копирование всех её данных.
2. Перед изменением `EntityManager` **ждёт завершения всех jobs** мира (sync point): многопоточность на этом кадре обрывается.
3. Все ссылки `RefRW`, `DynamicBuffer`, массивы из чанков после изменения недействительны.

Как жить:
- Копить изменения в `EntityCommandBuffer` и применять пачкой в одной точке кадра (урок 036–037).
- Менять массово по запросу: `AddComponent(query)`, `DestroyEntity(query)` — один проход по чанкам (урок 040).
- Частые «включить/выключить» — enableable-компоненты вместо Add/Remove (урок 013).
- Искать виновников: Profiler > Entities Structural Changes и маркеры `Sync Point` в Timeline.
