// Урок 063. Свойства материала на каждую сущность.
// Компонент с [MaterialProperty("_Имя")] передаёт своё значение в свойство шейдера для ЭТОЙ сущности,
// не ломая батчинг (аналог MaterialPropertyBlock, но быстрый). Готовые: URPMaterialPropertyBaseColor,
// URPMaterialPropertyEmissionColor и др. Свой — для любого свойства, которое шейдер объявил как DOTS instanced
// (в Shader Graph: свойство → Override Property Declaration → Hybrid Per Instance).
// Тип поля должен совпадать с типом свойства: float4 для цвета/вектора, float для числа.

using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Rendering;
using Unity.Transforms;

namespace GasStation.Lessons.L063
{
    // Свой компонент-свойство (нужен шейдер с _Glow). Показан для примера, в сцене используется BaseColor.
    [MaterialProperty("_Glow")]
    public struct GlowProperty : IComponentData
    {
        public float Value;
    }

    public struct ColorWave : IComponentData { }

    [BurstCompile]
    [WithAll(typeof(ColorWave))]
    public partial struct ColorWaveJob : IJobEntity
    {
        public float Time;

        private void Execute(in LocalTransform transform, ref URPMaterialPropertyBaseColor color)
        {
            float wave = math.sin(transform.Position.x * 0.3f + transform.Position.z * 0.2f + Time) * 0.5f + 0.5f;
            color.Value = new float4(wave, 0.4f, 1f - wave, 1f);
        }
    }

    [BurstCompile]
    public partial struct ColorWaveSystem : ISystem
    {
        public void OnCreate(ref SystemState state) => state.RequireForUpdate<ColorWave>();

        [BurstCompile]
        public void OnUpdate(ref SystemState state) =>
            new ColorWaveJob { Time = (float)SystemAPI.Time.ElapsedTime * 2f }.ScheduleParallel();
    }
    // В бейкере: AddComponent(entity, new URPMaterialPropertyBaseColor { Value = new float4(1,0,0,1) });
    // Или компонент URPMaterialPropertyBaseColorAuthoring из пакета — прямо на GameObject.
}
