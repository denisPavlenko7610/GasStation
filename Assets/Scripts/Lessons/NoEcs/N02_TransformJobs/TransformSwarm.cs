// N02. IJobParallelForTransform — двигаем тысячи GameObject'ов в jobs.
// TransformAccessArray даёт job'у доступ к Transform'ам на рабочих потоках. Параллелизм — по корневым
// иерархиям: объекты с общим родителем обрабатываются одним потоком → держи их корневыми (без родителя).
// Сцена N02_TransformJobs: 10 000 кубов-GameObject'ов волнуются синусом. Сравни: то же в обычном Update — в разы медленнее.

using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;

namespace GasStation.Lessons.NoEcs
{
    public class TransformSwarm : MonoBehaviour
    {
        public GameObject prefab;
        public int side = 100;

        [BurstCompile]
        private struct WaveJob : IJobParallelForTransform
        {
            public float Time;
            [ReadOnly] public NativeArray<float2> Grid;

            public void Execute(int index, TransformAccess transform)
            {
                float2 g = Grid[index];
                transform.position = new Vector3(g.x, math.sin(math.length(g) * 0.3f - Time * 3f), g.y);
            }
        }

        private TransformAccessArray _transforms;
        private NativeArray<float2> _grid;
        private JobHandle _handle;

        private void Start()
        {
            int count = side * side;
            _transforms = new TransformAccessArray(count);
            _grid = new NativeArray<float2>(count, Allocator.Persistent);
            for (int i = 0; i < count; i++)
            {
                var go = Instantiate(prefab); // корневые объекты — лучше для параллельности
                _transforms.Add(go.transform);
                _grid[i] = new float2(i % side, i / side) - side * 0.5f;
            }
        }

        private void Update() => _handle = new WaveJob { Time = Time.time, Grid = _grid }.Schedule(_transforms);

        private void LateUpdate() => _handle.Complete();

        private void OnDestroy()
        {
            _handle.Complete();
            if (_transforms.isCreated) _transforms.Dispose();
            if (_grid.IsCreated) _grid.Dispose();
        }
    }
}
