// Урок 002. Baking: ссылки на другие объекты, TransformUsageFlags, теги, сущность без трансформа.

using Unity.Entities;

namespace GasStation.Lessons.L002
{
    public struct Orbit : IComponentData
    {
        public Entity Center; // ссылка на другую сущность; может стать недействительной — проверяй SystemAPI.Exists
        public float Radius;
        public float RadiansPerSecond;
        public float Angle;
    }

    // Тег: пустой struct, ничего не хранит, но по нему фильтруют запросы.
    public struct Planet : IComponentData
    {
    }

    public struct Bob : IComponentData
    {
        public float Amplitude;
        public float Frequency;
        public float BaseY;
    }

    // Сущность-настройка без LocalTransform (TransformUsageFlags.None).
    public struct OrbitSettings : IComponentData
    {
        public float TimeScale;
    }
}
