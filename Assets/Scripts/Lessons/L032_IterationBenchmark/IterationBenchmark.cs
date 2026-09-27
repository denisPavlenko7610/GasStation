// Урок 032. Сравнение способов итерации на 100 000 сущностей.
// Сцена L032_IterationBenchmark: Play — создаётся 100k сущностей, каждый способ отрабатывает по очереди
// (переключение каждые 2 с), результат в Profiler: маркеры "L032 ...", и в TextMesh — среднее мс за кадр.
// Ожидаемо: Query без Burst медленнее всех; Run (Burst) ≈ Schedule; ScheduleParallel быстрее на многоядерном CPU.
// SystemAPI нельзя вызывать из static-методов (генератор кода) — поэтому Burst на главном потоке показан через Run().

using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Profiling;
using UnityEngine;

namespace GasStation.Lessons.L032
{
    public struct BenchValue : IComponentData { public float Value; }
    public struct BenchState : IComponentData { public int Mode; public float Timer; public int Spawned; }

    [BurstCompile]
    public partial struct BenchJob : IJobEntity
    {
        private void Execute(ref BenchValue v) => v.Value = math.sin(v.Value + 0.01f) * 1.0001f;
    }

    public partial struct BenchmarkSystem : ISystem
    {
        private static readonly ProfilerMarker QueryManaged = new("L032 Query (no Burst)");
        private static readonly ProfilerMarker QueryBurst = new("L032 IJobEntity.Run (Burst, main thread)");
        private static readonly ProfilerMarker JobSingle = new("L032 IJobEntity.Schedule+Complete");
        private static readonly ProfilerMarker JobParallel = new("L032 IJobEntity.ScheduleParallel+Complete");

        public void OnCreate(ref SystemState state) => state.RequireForUpdate<BenchState>();

        public void OnUpdate(ref SystemState state)
        {
            var bench = SystemAPI.GetSingletonRW<BenchState>();
            if (bench.ValueRO.Spawned == 0)
            {
                var archetype = state.EntityManager.CreateArchetype(typeof(BenchValue));
                state.EntityManager.CreateEntity(archetype, 100_000);
                bench = SystemAPI.GetSingletonRW<BenchState>(); // после структурного изменения — заново
                bench.ValueRW.Spawned = 1;
            }

            bench.ValueRW.Timer += SystemAPI.Time.DeltaTime;
            if (bench.ValueRO.Timer > 2f)
            {
                bench.ValueRW.Timer = 0f;
                bench.ValueRW.Mode = (bench.ValueRO.Mode + 1) % 4;
            }

            float t = Time.realtimeSinceStartup;
            switch (bench.ValueRO.Mode)
            {
                case 0:
                    using (QueryManaged.Auto())
                        foreach (var v in SystemAPI.Query<RefRW<BenchValue>>())
                            v.ValueRW.Value = math.sin(v.ValueRO.Value + 0.01f) * 1.0001f;
                    break;
                case 1:
                    using (QueryBurst.Auto())
                        new BenchJob().Run(); // Burst, но на главном потоке
                    break;
                case 2:
                    using (JobSingle.Auto())
                        new BenchJob().Schedule(state.Dependency).Complete();
                    break;
                default:
                    using (JobParallel.Auto())
                        new BenchJob().ScheduleParallel(state.Dependency).Complete();
                    break;
            }
            BenchLabel.Report(bench.ValueRO.Mode, (Time.realtimeSinceStartup - t) * 1000f);
        }

    }
}
