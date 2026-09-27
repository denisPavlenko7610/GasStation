// Урок 051. IJob, IJobFor, IJobParallelFor — jobs без сущностей.
// Для любой тяжёлой работы над массивами: генерация карты, поиск пути, расчёты. Работают и вне ECS (в MonoBehaviour).
// IJob — один Execute. IJobFor — Execute(i) по индексам: Run/Schedule/ScheduleParallel.
// Данные — NativeArray/NativeList (урок 054); после Complete() результат читается на главном потоке.

using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace GasStation.Lessons.L051
{
    [BurstCompile]
    public struct NoiseJob : IJobFor
    {
        public int Width;
        [WriteOnly] public NativeArray<float> Heights;

        public void Execute(int index)
        {
            int x = index % Width, y = index / Width;
            Heights[index] = noise.snoise(new float2(x, y) * 0.05f); // Unity.Mathematics.noise
        }
    }

    [BurstCompile]
    public struct MaxJob : IJob
    {
        [ReadOnly] public NativeArray<float> Heights;
        public NativeReference<float> Result;

        public void Execute()
        {
            float max = float.MinValue;
            for (int i = 0; i < Heights.Length; i++)
                max = math.max(max, Heights[i]);
            Result.Value = max;
        }
    }

    // Пример использования из MonoBehaviour (повесь на любой объект, смотри лог).
    public class JobsFromMonoBehaviour : MonoBehaviour
    {
        private void Start()
        {
            const int size = 512;
            var heights = new NativeArray<float>(size * size, Allocator.TempJob);
            var result = new NativeReference<float>(Allocator.TempJob);

            // Цепочка: MaxJob стартует только после NoiseJob (передаём handle как зависимость).
            JobHandle noiseHandle = new NoiseJob { Width = size, Heights = heights }.ScheduleParallel(heights.Length, 64, default);
            JobHandle maxHandle = new MaxJob { Heights = heights, Result = result }.Schedule(noiseHandle);
            maxHandle.Complete();

            Debug.Log($"[L051] max height = {result.Value:F3}");
            heights.Dispose();
            result.Dispose();
        }
    }
}
