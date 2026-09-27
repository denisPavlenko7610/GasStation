# Урок 075. Персонаж (character controller)

Готового `CharacterController` в Unity Physics **нет** — это одна из главных «дыр».

Варианты:
1. **Пакет Unity Character Controller** (`com.unity.charactercontroller`) — официальный кинематический контроллер для ECS: ступеньки, склоны, движущиеся платформы, сетевая совместимость. Отдельный пакет, сверяй версию с Unity 6.6.
2. **Динамическое тело** (Rigidbody-капсула с заблокированным вращением: `PhysicsMass.InverseInertia = 0`) + скорость через `PhysicsVelocity`. Просто, но «скользит», плохо на ступеньках.
3. **Свой кинематический**: `CollisionWorld.CastCollider` / `CalculateDistance` для «сдвинуть и отодвинуть» — как `PlayerCollisionSystem` в этой игре, только на Unity Physics вместо PhysX.

Для реального проекта — вариант 1. Варианты 2–3 — для простых игр и прототипов.
