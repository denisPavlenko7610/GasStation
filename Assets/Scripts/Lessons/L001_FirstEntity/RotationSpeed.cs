// Урок 001. Первая сущность: Entity + Component + System.
// Entity — просто идентификатор, Component — данные (struct), System — логика над всеми сущностями с нужными компонентами.

using Unity.Entities;

namespace GasStation.Lessons.L001
{
    // Компонент — struct : IComponentData, только «плоские» поля (int, float, float3, Entity, FixedString...).
    // class-компоненты в Unity 6.6 устарели.
    public struct RotationSpeed : IComponentData
    {
        public float RadiansPerSecond;
    }
}
