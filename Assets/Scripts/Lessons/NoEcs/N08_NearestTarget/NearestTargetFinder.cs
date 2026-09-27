// N08. Поиск ближайшей цели среди GameObject'ов в job.
// Типичная задача: 500 юнитов ищут ближайшего врага из 500. Обычный цикл — 250 000 проверок на главном потоке.
// Решение: скопировать позиции в NativeArray (один проход), посчитать в параллельной Burst-job, применить.
// Для тысяч объектов добавь spatial hash (урок 057) — идея та же.

using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace GasStation.Lessons.NoEcs
{
    public class NearestTargetFinder : MonoBehaviour
    {
        public Transform[] seekers;
        public Transform[] targets;
        public int[] nearestIndex; // результат: индекс в targets для каждого seeker'а

        [BurstCompile]
        private struct NearestJob : IJobFor
        {
            [ReadOnly] public NativeArray<float3> Seekers;
            [ReadOnly] public NativeArray<float3> Targets;
            [WriteOnly] public NativeArray<int> Result;

            public void Execute(int i)
            {
                int best = -1;
                float bestDist = float.MaxValue;
                for (int t = 0; t < Targets.Length; t++)
                {
                    float d = math.distancesq(Seekers[i], Targets[t]);
                    if (d < bestDist) { bestDist = d; best = t; }
                }
                Result[i] = best;
            }
        }

        private void Update()
        {
            var s = new NativeArray<float3>(seekers.Length, Allocator.TempJob);
            var t = new NativeArray<float3>(targets.Length, Allocator.TempJob);
            var r = new NativeArray<int>(seekers.Length, Allocator.TempJob);
            for (int i = 0; i < seekers.Length; i++) s[i] = seekers[i].position; // Transform читается только на главном потоке
            for (int i = 0; i < targets.Length; i++) t[i] = targets[i].position;

            new NearestJob { Seekers = s, Targets = t, Result = r }.ScheduleParallel(seekers.Length, 16, default).Complete();

            if (nearestIndex == null || nearestIndex.Length != seekers.Length)
                nearestIndex = new int[seekers.Length];
            r.CopyTo(nearestIndex);
            s.Dispose(); t.Dispose(); r.Dispose();
        }
    }
}
