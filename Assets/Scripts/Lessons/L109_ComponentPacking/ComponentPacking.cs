// Урок 109. Упаковка данных компонентов.
// Меньше байт на сущность → больше сущностей в чанке → меньше промахов кэша (урок 096).
// Приёмы: half вместо float для «неточных» значений, byte/ushort для маленьких чисел и индексов,
// битовые флаги вместо нескольких bool, разделение горячих и холодных полей по разным компонентам.
// Цена: конвертации в коде. Делай только там, где профайлер показал проблему памяти/кэша.

using Unity.Entities;
using Unity.Mathematics;

namespace GasStation.Lessons.L109
{
    // Было: 4 float + 3 bool = 16 + 3 (+ выравнивание) ≈ 20 байт.
    public struct UnitStatsLoose : IComponentData
    {
        public float Health, MaxHealth, Armor, Morale;
        public bool IsElite, IsFlying, IsStunned;
    }

    // Стало: 2 half + 2 byte + 1 byte флагов = 7 байт (выравнивание до 8).
    public struct UnitStatsPacked : IComponentData
    {
        public half Health;      // 16 бит, ~3 знака точности — для полоски хватит
        public half MaxHealth;
        public byte Armor;       // 0..255
        public byte Morale;      // 0..255, в коде делить на 255f
        public UnitFlags Flags;
    }

    [System.Flags]
    public enum UnitFlags : byte
    {
        None = 0,
        Elite = 1 << 0,
        Flying = 1 << 1,
        Stunned = 1 << 2
    }

    public static class UnitStatsExtensions
    {
        public static bool Has(this UnitStatsPacked s, UnitFlags f) => (s.Flags & f) != 0;
        public static float HealthRatio(this UnitStatsPacked s) => (float)s.Health / math.max(1f, s.MaxHealth);
    }
    // Флаг, который часто переключается и фильтрует запросы (Stunned), лучше enableable-компонентом (урок 013),
    // а не битом: по биту нельзя отфильтровать запрос, придётся перебирать всех.
}
