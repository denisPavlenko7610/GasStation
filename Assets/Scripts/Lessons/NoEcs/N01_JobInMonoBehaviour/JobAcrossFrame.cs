// N01. Job в MonoBehaviour: запустить в Update, забрать результат в LateUpdate.
// Между Schedule и Complete главный поток делает свою работу (анимации, UI), а job считает на других ядрах.
// Если Complete сразу после Schedule — параллельности почти нет (главный поток просто ждёт).
// Результат можно забирать даже в следующем кадре, если задержка допустима.

using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace GasStation.Lessons.NoEcs
{
    public class JobAcrossFrame : MonoBehaviour
    {
        [BurstCompile]
        private struct HeavyJob : IJobFor
        {
            public float Time;
            [WriteOnly] public NativeArray<float> Output;

            public void Execute(int i) => Output[i] = math.sin(i * 0.001f + Time) * math.cos(i * 0.002f);
        }

        private NativeArray<float> _results;
        private JobHandle _handle;
        public float lastValue;

        private void OnEnable() => _results = new NativeArray<float>(200_000, Allocator.Persistent);

        private void Update()
        {
            _handle = new HeavyJob { Time = Time.time, Output = _results }.ScheduleParallel(_results.Length, 256, default);
        }

        private void LateUpdate()
        {
            _handle.Complete();          // к этому моменту job, скорее всего, уже готова
            lastValue = _results[1000];  // читать можно только после Complete
        }

        private void OnDisable()
        {
            _handle.Complete();          // нельзя освобождать память, пока job работает
            _results.Dispose();
        }
    }
}
