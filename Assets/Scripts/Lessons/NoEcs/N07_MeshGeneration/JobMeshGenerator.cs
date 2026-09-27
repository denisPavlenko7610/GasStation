// N07. Генерация меша в jobs: Mesh.AllocateWritableMeshData.
// Процедурные террейны, дороги, воксели: вершины и индексы пишутся прямо в буфер меша из Burst-job'а,
// без промежуточных List<Vector3> и GC. В конце ApplyAndDisposeWritableMeshData отдаёт данные в Mesh.

using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

namespace GasStation.Lessons.NoEcs
{
    [RequireComponent(typeof(MeshFilter))]
    public class JobMeshGenerator : MonoBehaviour
    {
        public int size = 128;

        [BurstCompile]
        private struct GridJob : IJob
        {
            public int Size;
            public Mesh.MeshData Data;

            public void Execute()
            {
                var vertices = Data.GetVertexData<float3>();
                var indices = Data.GetIndexData<uint>();
                for (int y = 0; y <= Size; y++)
                for (int x = 0; x <= Size; x++)
                    vertices[y * (Size + 1) + x] = new float3(x, noise.snoise(new float2(x, y) * 0.05f) * 4f, y);

                int t = 0;
                for (int y = 0; y < Size; y++)
                for (int x = 0; x < Size; x++)
                {
                    uint i = (uint)(y * (Size + 1) + x);
                    uint row = (uint)(Size + 1);
                    indices[t++] = i; indices[t++] = i + row; indices[t++] = i + 1;
                    indices[t++] = i + 1; indices[t++] = i + row; indices[t++] = i + row + 1;
                }
            }
        }

        private void Start()
        {
            int vertexCount = (size + 1) * (size + 1);
            int indexCount = size * size * 6;

            var array = Mesh.AllocateWritableMeshData(1);
            var data = array[0];
            data.SetVertexBufferParams(vertexCount, new VertexAttributeDescriptor(VertexAttribute.Position));
            data.SetIndexBufferParams(indexCount, IndexFormat.UInt32);

            new GridJob { Size = size, Data = data }.Schedule().Complete();

            data.subMeshCount = 1;
            data.SetSubMesh(0, new SubMeshDescriptor(0, indexCount));
            var mesh = new Mesh { name = "Generated grid" };
            Mesh.ApplyAndDisposeWritableMeshData(array, mesh);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            GetComponent<MeshFilter>().sharedMesh = mesh;
        }
    }
}
