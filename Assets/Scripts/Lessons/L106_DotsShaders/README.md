# Урок 106. Шейдеры для Entities Graphics

- **Shader Graph** (URP/HDRP) поддерживает DOTS instancing из коробки. Свойство «на сущность» (урок 063): в Blackboard у свойства **Override Property Declaration → Hybrid Per Instance**.
- **Рукописный HLSL** должен:
  - `#pragma target 4.5` и `#pragma multi_compile _ DOTS_INSTANCING_ON`;
  - объявить instanced-свойства в `UNITY_DOTS_INSTANCING_START(MaterialPropertyMetadata) ... UNITY_DOTS_INSTANCING_END` и читать через `UNITY_ACCESS_DOTS_INSTANCED_PROP_WITH_DEFAULT(float4, _Color)`;
  - использовать URP-инклуды (они уже знают про DOTS instancing).
- Без этого объект **невидим** (Entities Graphics не может его нарисовать) — первая проверка при «пропавшем» объекте.
- Деформация (skinning, blend shapes): узлы Linear Blend Skinning / Compute Deformation (урок 067).
- Проверка: Frame Debugger — вызов из `BatchRendererGroup` с твоим шейдером; в Inspector материала — ключевое слово `DOTS_INSTANCING_ON` при рендере.
