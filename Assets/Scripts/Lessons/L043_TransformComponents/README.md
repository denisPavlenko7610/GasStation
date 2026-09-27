# Урок 043. LocalTransform, LocalToWorld, PostTransformMatrix

| Компонент | Что хранит | Кто пишет |
|---|---|---|
| `LocalTransform` | Position, Rotation, **uniform** Scale — относительно родителя (или мира, если родителя нет) | ты, в своих системах |
| `LocalToWorld` | итоговая мировая матрица 4×4 | `TransformSystemGroup`; рендер и физика читают её |
| `PostTransformMatrix` | неравномерный масштаб / сдвиг, применяется после LocalTransform | бейкер или ты (урок 048) |
| `Parent` / `Child` | иерархия (урок 044) | бейкер, ты — через `Parent` |

- Двигать объект — только через `LocalTransform`. Запись в `LocalToWorld` перезапишется системой трансформов.
- `LocalTransform` — это «transform.localPosition/localRotation/localScale» в одном struct. Хелперы: `FromPosition`, `FromPositionRotation`, `RotateY`, `Forward()`, `TransformPoint`.
- Мировая позиция: без родителя — `LocalTransform.Position`; с родителем — `LocalToWorld.Position` (с задержкой до TransformSystemGroup) или `ComputeWorldTransformMatrix` (урок 045).
- У статичных объектов (Renderable) есть только `LocalToWorld` — двигать их нельзя (урок 046).
