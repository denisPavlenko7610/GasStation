# Урок 061. Как рисуются сущности (Entities Graphics)

- Рисует пакет **Entities Graphics** через BatchRendererGroup (BRG): тысячи объектов с одним материалом уходят на GPU небольшим числом вызовов, данные (матрицы, свойства) лежат в GPU-буфере.
- Бейкер `MeshRenderer` + `MeshFilter` добавляет сущности:
  - `MaterialMeshInfo` — какой меш и материал рисовать (enableable: выключен = не рисуется);
  - `RenderMeshArray` (shared) — список мешей и материалов подсцены;
  - `RenderBounds`/`WorldRenderBounds` — границы для отсечения;
  - `LocalToWorld` — матрица;
  - фильтры (слои, тени).
- **Требования:** URP или HDRP; шейдер с поддержкой DOTS instancing (стандартные Lit/Unlit и Shader Graph поддерживают). Самописный шейдер без `#pragma multi_compile _ DOTS_INSTANCING_ON` — объект невидим (урок 106).
- **Рекомендуется Forward+** в URP (с обычным Forward — предупреждение в консоли и ограничения по источникам света; в этой игре переключено).
- Чего **нет** (костыли — урок 067 и модуль 9): анимации (Animator), LineRenderer/TrailRenderer, Particle System, Terrain как сущность, UI. Такие объекты остаются GameObject'ами.
- Смотреть: Frame Debugger → вызовы `BatchRendererGroup`, окно Archetypes — сколько рисуемых архетипов.
