# Урок 065. Отсечение, LOD и «пропадающие» объекты

- **Frustum culling** — автоматически по `WorldRenderBounds` (границы меша × LocalToWorld). Ещё есть отсечение целых чанков по `ChunkWorldRenderBounds`.
- **Объект пропадает под некоторыми углами** → неверные границы. Частые причины:
  - меш деформируется шейдером (ветер, вершинная анимация) за пределы исходных границ → расширь `RenderBounds` вручную;
  - `LocalToWorld` пишешь сам (урок 049), а границы не пересчитываются.
- **LOD:** `LODGroup` в подсцене запекается автоматически — у сущностей `MeshLODGroupComponent`/`MeshLODComponent`. Работает как у GameObject'ов.
- **Mesh LOD** (Unity 6.x): встроенные LOD внутри меша; в `RenderMeshDescription` есть `forceMeshLod` и `meshLodSelectionBias`.
- Для огромного числа мелких объектов (трава, камни) эффективнее своя система «видимости по дальности»: выключать `MaterialMeshInfo` (enableable) у далёких объектов.
- Occlusion culling (за стенами) для сущностей не рассчитывай получить «как у GameObject'ов» — проверяй в Frame Debugger своей версии Unity.
