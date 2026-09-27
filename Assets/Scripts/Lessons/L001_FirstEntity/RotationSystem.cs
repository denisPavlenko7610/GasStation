// Урок 001. Система.
// Сцена L001_FirstEntity: Play — 9 кубов в SubScene крутятся; куб вне SubScene не запекается и стоит.
// Галочка у SubScene открывает её для правки; в Play Mode можно менять degreesPerSecond «вживую».
// Сущности видны внизу Hierarchy (узел Default World), системы — Window > Entities > Systems.
// Устарело: Entities.ForEach и IAspect удалены в Unity 6.5 — только SystemAPI.Query и IJobEntity.

using Unity.Burst;
using Unity.Entities;
using Unity.Transforms;

namespace GasStation.Lessons.L001
{
    [BurstCompile]
    public partial struct RotationSystem : ISystem
    {
        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            // Системы создаются во всех мирах автоматически; без этой строки урок работал бы и в игре.
            state.RequireForUpdate<RotationSpeed>();
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            float deltaTime = SystemAPI.Time.DeltaTime;

            // RefRW — запись, RefRO — чтение. Писать только через ValueRW.
            foreach (var (transform, speed) in SystemAPI.Query<RefRW<LocalTransform>, RefRO<RotationSpeed>>())
                transform.ValueRW = transform.ValueRO.RotateY(speed.ValueRO.RadiansPerSecond * deltaTime);
        }
    }
}
