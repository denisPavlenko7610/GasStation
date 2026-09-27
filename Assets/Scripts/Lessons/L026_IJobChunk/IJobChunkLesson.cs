// Урок 026. IJobChunk — ручная работа с чанками.
// Ниже уровнем, чем IJobEntity (который генерируется в IJobChunk). Нужен, когда важен чанк целиком:
// пропуск чанков по версии (урок 027), chunk-компоненты, SIMD по массивам, опциональные компоненты (Has).

using Unity.Burst;
using Unity.Burst.Intrinsics;
using Unity.Entities;
using Unity.Transforms;

namespace GasStation.Lessons.L026
{
    public struct Gravity : IComponentData
    {
        public float VelocityY;
    }

    public struct Floating : IComponentData { }

    [BurstCompile]
    public struct GravityChunkJob : IJobChunk
    {
        public ComponentTypeHandle<LocalTransform> TransformHandle;
        public ComponentTypeHandle<Gravity> GravityHandle;
        [Unity.Collections.ReadOnly] public ComponentTypeHandle<Floating> FloatingHandle;
        public float DeltaTime;

        public void Execute(in ArchetypeChunk chunk, int unfilteredChunkIndex, bool useEnabledMask, in v128 chunkEnabledMask)
        {
            // Проверка на уровне чанка: у всех сущностей чанка одинаковый набор компонентов.
            if (chunk.Has(ref FloatingHandle))
                return;

            var transforms = chunk.GetNativeArray(ref TransformHandle);
            var gravity = chunk.GetNativeArray(ref GravityHandle);

            // Учитываем enableable-компоненты: итератор пропускает выключенные сущности.
            var enumerator = new ChunkEntityEnumerator(useEnabledMask, chunkEnabledMask, chunk.Count);
            while (enumerator.NextEntityIndex(out int i))
            {
                var g = gravity[i];
                g.VelocityY -= 9.81f * DeltaTime;
                gravity[i] = g;
                var t = transforms[i];
                t.Position.y += g.VelocityY * DeltaTime;
                transforms[i] = t;
            }
        }
    }

    [BurstCompile]
    public partial struct GravitySystem : ISystem
    {
        private EntityQuery _query;

        public void OnCreate(ref SystemState state)
        {
            _query = SystemAPI.QueryBuilder().WithAllRW<LocalTransform, Gravity>().Build();
            state.RequireForUpdate(_query);
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            // Handles берём каждый кадр через SystemAPI (они кэшируются и обновляются генератором).
            state.Dependency = new GravityChunkJob
            {
                TransformHandle = SystemAPI.GetComponentTypeHandle<LocalTransform>(),
                GravityHandle = SystemAPI.GetComponentTypeHandle<Gravity>(),
                FloatingHandle = SystemAPI.GetComponentTypeHandle<Floating>(true),
                DeltaTime = SystemAPI.Time.DeltaTime
            }.ScheduleParallel(_query, state.Dependency);
        }
    }
}
