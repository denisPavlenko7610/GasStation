// Урок 011. Что можно класть в компонент.
// Можно: примитивы, enum, float3/quaternion, Entity, FixedString*, BlobAssetReference, UnityObjectRef, вложенные struct.
// Нельзя (managed, устарело в 6.6): string, class, массивы, List.
// Порядок полей влияет на размер из-за выравнивания: крупные поля — вперёд. Размер видно в окне Archetypes.

using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;

namespace GasStation.Lessons.L011
{
    public enum UnitKind : byte // byte вместо int: меньше памяти в чанке
    {
        Worker,
        Soldier
    }

    public struct UnitInfo : IComponentData
    {
        public float3 Home;
        public Entity Squad;
        public FixedString32Bytes Name; // до 29 байт UTF-8, русская буква = 2 байта
        public int Level;
        public UnitKind Kind;
    }
}
