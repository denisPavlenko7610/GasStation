# Урок 069. Физические тела в Unity Physics

- Автор тела — **обычные** `Rigidbody` + `Collider` (Box/Sphere/Capsule/Mesh) внутри SubScene. Бейкер Unity Physics превращает их в компоненты: `PhysicsCollider` (blob формы), `PhysicsVelocity`, `PhysicsMass`, `PhysicsDamping`, `PhysicsGravityFactor`, `PhysicsWorldIndex`.
- Старые `PhysicsBody`/`PhysicsShape` authoring живут только в сэмплах пакета — в проектах используй стандартные компоненты.
- **Статическое тело** = Collider без Rigidbody. **Кинематическое** = Rigidbody с `isKinematic`. **Динамическое** = обычный Rigidbody.
- Ловушка (урок 002): любой Collider в подсцене становится физическим телом и делает объект Dynamic. Коллайдер не нужен — удали.
- Коллайдер-blob общий у одинаковых объектов (экономия памяти). Менять форму одного объекта в рантайме — сначала сделать коллайдер уникальным (`ForceUniqueColliderAuthoring`).
- Физика идёт в `FixedStepSimulationSystemGroup` → `PhysicsSystemGroup` (60 Гц по умолчанию). Системы, которые трогают скорость/силы, ставь туда же: `[UpdateInGroup(typeof(PhysicsSystemGroup))]` + `[UpdateBefore(typeof(PhysicsSimulationGroup))]`, или после всей `PhysicsSystemGroup`. Между началом симуляции и экспортом менять тела нельзя — будет `InvalidOperationException`.
- Отладка: `PhysicsDebugDisplayAuthoring` на объекте в подсцене — рисует коллайдеры и контакты в Scene view.
