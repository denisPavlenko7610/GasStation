# Урок 105. Unity Physics изнутри

Шаг физики (`PhysicsSystemGroup`, в `FixedStepSimulationSystemGroup`):
1. **PhysicsInitializeGroup / BuildPhysicsWorld** — из компонентов (`PhysicsCollider`, `PhysicsVelocity`, `LocalTransform`) собирается `PhysicsWorld`: массивы тел, broadphase-дерево.
2. **PhysicsSimulationGroup** — broadphase (пары-кандидаты) → narrowphase (контакты) → решатель (Jacobians) → интегрирование. Между подшагами есть точки для вмешательства: изменить контакты (например, «односторонние платформы»).
3. **ExportPhysicsWorld** — результат обратно в `LocalTransform`/`PhysicsVelocity`.

Вмешательство в шаг:
- Системы в `PhysicsSimulationGroup` с `[UpdateAfter(typeof(PhysicsCreateContactsGroup))]` + job `IContactsJob` — менять/отключать контакты.
- `IJacobiansJob` — менять ответ решателя (трение, отскок) для пар.
- `IBodyPairsJob` — отфильтровать пары до narrowphase.
Пример из курса урока 078: трогать тела между началом и концом шага нельзя — только через эти jobs.

Когда нужно: односторонние платформы, «липкие» поверхности, кастомное трение колёс, игнор столкновений по игровой логике. В обычной игре — редко.
