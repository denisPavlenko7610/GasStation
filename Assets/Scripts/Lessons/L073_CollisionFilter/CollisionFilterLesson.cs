// Урок 073. Фильтры столкновений.
// CollisionFilter { BelongsTo, CollidesWith, GroupIndex } — 32-битные маски слоёв.
// Два тела сталкиваются, если (A.BelongsTo & B.CollidesWith) != 0 и наоборот. GroupIndex > 0 одинаковый —
// всегда сталкиваются, < 0 одинаковый — никогда (например, части одного рэгдолла).
// При бейкинге обычных Collider'ов фильтр строится из слоёв Unity (Layer + матрица Physics в Project Settings).
// Для запросов (raycast) фильтр задаётся в самом запросе.

using Unity.Physics;

namespace GasStation.Lessons.L073
{
    public static class Layers
    {
        public const uint Ground = 1u << 0;
        public const uint Player = 1u << 1;
        public const uint Enemy = 1u << 2;
        public const uint Pickup = 1u << 3;

        // Луч «видит» землю и врагов, но не подбираемые предметы.
        public static readonly CollisionFilter AimRay = new()
        {
            BelongsTo = Player,
            CollidesWith = Ground | Enemy,
            GroupIndex = 0
        };
    }
    // Сменить фильтр у тела в рантайме: PhysicsCollider.Value.Value.SetCollisionFilter(filter) — меняет blob!
    // Если blob общий для многих тел — изменятся все (сначала сделай коллайдер уникальным, урок 069).
}
