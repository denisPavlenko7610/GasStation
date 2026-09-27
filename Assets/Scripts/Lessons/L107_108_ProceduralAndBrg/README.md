# Уроки 107–108. Процедурные меши и BatchRendererGroup

## 107. Процедурная генерация мешей
Полный пример — `NoEcs/N07` (`Mesh.AllocateWritableMeshData` + Burst-job). С ECS: сгенерированный `Mesh` регистрируется в `EntitiesGraphicsSystem.RegisterMesh` и назначается сущности через `MaterialMeshInfo` (урок 062). Для чанков мира: генерация в job → меш → регистрация на главном потоке раз в несколько кадров, не каждый кадр.

## 108. BatchRendererGroup напрямую (необязательно)
- Entities Graphics построен на BRG. Сам BRG доступен и без ECS: ты заполняешь GPU-буфер матриц/свойств и в колбэке `OnPerformCulling` отдаёшь список отрисовок.
- Нужно редко: свой рендер-движок для особого случая (миллионы объектов, GPU-driven симуляция). Для большинства задач хватает Entities Graphics или `Graphics.RenderMeshInstanced` (N06).
- Если всё же нужно — начинай с официального примера `SimpleBRGExample` из документации Unity своей версии.
