# Урок 074. Соединения (joints)

- Сустав в Unity Physics — **отдельная сущность** с `PhysicsConstrainedBodyPair` (две соединяемые сущности) и `PhysicsJoint` (набор ограничений).
- Authoring: обычные `HingeJoint`, `FixedJoint`, `SpringJoint`, `ConfigurableJoint`, `CharacterJoint` в подсцене запекаются автоматически (в стандартном пакете). Жёсткость и пружинность настраиваются почти как в PhysX, но поведение не идентично — проверяй.
- Из кода: `PhysicsJoint.CreateHinge(...)`, `CreateBallAndSocket`, `CreateFixed`, `CreateLimitedDistance` → создать сущность с парой тел.
- Ограничения: стабильность длинных цепочек хуже, чем у PhysX/Havok (stateless-решатель). Для верёвок/цепей — меньше звеньев и больше итераций (`PhysicsStep.SolverIterationCount`).
- «Сломать» сустав = уничтожить его сущность.
