// N06. 100 000 объектов без GameObject'ов и без ECS: Graphics.RenderMeshInstanced + Burst-job.
// Для массовых «немых» объектов (трава, астероиды, частицы-логика) GameObject'ы не нужны:
// job считает матрицы, RenderMeshInstanced рисует их пачками (до 1023 за вызов для старого API;
// RenderMeshInstanced принимает NativeArray и сам делит на пачки).
// Материалу нужна галка Enable GPU Instancing. Сцена N06_RenderMeshInstanced.
// Нет отсечения по объекту и теней по умолчанию — это ручная работа (ECS/Entities Graphics делает это сам, урок 068).

using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

namespace GasStation.Lessons.NoEcs
{
    public class InstancedField : MonoBehaviour
    {
        public Mesh mesh;
        public Material material;
        public int side = 316;

        [BurstCompile]
        private struct MatrixJob : IJobFor
        {
            public int Side;
            public float Time;
            [WriteOnly] public NativeArray<Matrix4x4> Matrices; // именно Matrix4x4: float4x4 API не принимает (ArgumentException)

            public void Execute(int i)
            {
                float2 g = new float2(i % Side, i / Side) - Side * 0.5f;
                float y = math.sin(math.length(g) * 0.15f - Time * 2f) * 2f;
                Matrices[i] = float4x4.TRS(new float3(g.x * 0.6f, y, g.y * 0.6f), quaternion.identity, 0.5f);
            }
        }

        private NativeArray<Matrix4x4> _matrices;
        private RenderParams _params;

        private void Start()
        {
            _matrices = new NativeArray<Matrix4x4>(side * side, Allocator.Persistent);
            _params = new RenderParams(material) { shadowCastingMode = ShadowCastingMode.Off, worldBounds = new Bounds(Vector3.zero, Vector3.one * 1000f) };
        }

        private void Update()
        {
            new MatrixJob { Side = side, Time = Time.time, Matrices = _matrices }.ScheduleParallel(_matrices.Length, 512, default).Complete();
            Graphics.RenderMeshInstanced(_params, mesh, 0, _matrices);
        }

        private void OnDestroy()
        {
            if (_matrices.IsCreated)
                _matrices.Dispose();
        }
    }
}
