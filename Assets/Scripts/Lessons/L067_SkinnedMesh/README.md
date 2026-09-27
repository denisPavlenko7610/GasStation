# Урок 067. Skinned mesh и анимация — где костыли

**Есть в Entities Graphics:**
- `SkinnedMeshRenderer` запекается: меш деформируется на GPU по матрицам костей (`SkinMatrix`) и blend shapes (`BlendShapeWeight`).
- Шейдер должен поддерживать деформацию (Shader Graph: узлы Linear Blend Skinning / Compute Deformation). Со стандартным URP Lit предупреждение «does not support skinning» (видно в логе этого проекта при бейкинге).

**Нет:**
- Системы анимации: Animator Controller, клипы, blend trees, IK для сущностей **не работают**. Кости сами не двигаются.

**Варианты (от простого к сложному):**
1. **Companion GameObject** — персонаж остаётся GameObject'ом с Animator; сущность хранит логику и позицию, а мост копирует позицию в GameObject (как камера, урок 047). Просто, но это managed-объекты: сотни — нормально, тысячи — нет.
2. **Vertex Animation Texture (VAT)** — анимация запечена в текстуру, шейдер сдвигает вершины. Тысячи анимированных юнитов, но без смешивания и IK. Для толп.
3. **Сторонние ECS-анимации**: Latios Framework (Kinemation), Rukhanka Animation — полноценная скелетная анимация на ECS. Сверяй совместимость с твоей версией Unity.

Выбор для типичного проекта: игрок и ключевые персонажи — вариант 1, толпы — 2 или 3.
