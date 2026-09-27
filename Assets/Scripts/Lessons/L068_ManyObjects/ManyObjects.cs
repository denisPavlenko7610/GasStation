// Урок 068. Практика: 100 000 объектов одним батчем.
// Собирает модуль 7: прототип из кода (064), массовый Instantiate (040), цвет на сущность (063), всё в jobs.
// Сцена L068_ManyObjects: поле 100k кубов, по которому бежит цветная волна. Смотри FPS в Stats Game view
// и Frame Debugger: рисуется десятками draw call'ов BRG, а не 100 000.

using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Rendering;
using Unity.Transforms;
using UnityEngine;
using GasStation.Lessons.L063;
using GasStation.Lessons.L064;

namespace GasStation.Lessons.L068
{
    public struct FieldCell : IComponentData
    {
        public float2 Grid;
    }

    // Одноразовый создатель поля. managed (нужны Mesh и Material) → SystemBase, работает один кадр.
    public partial class FieldSpawnSystem : SystemBase
    {
        protected override void OnCreate() => RequireForUpdate<FieldRequest>();

        protected override void OnUpdate()
        {
            var requestEntity = SystemAPI.GetSingletonEntity<FieldRequest>();
            var request = SystemAPI.GetComponent<FieldRequest>(requestEntity);
            var em = EntityManager;

            var prototype = RenderFromCode.CreatePrototype(em, request.Mesh.Value, request.Material.Value);
            em.AddComponent<URPMaterialPropertyBaseColor>(prototype);
            em.AddComponent<ColorWave>(prototype);
            em.AddComponent<FieldCell>(prototype);

            int side = request.Side;
            var cells = em.Instantiate(prototype, side * side, Allocator.Temp);
            em.DestroyEntity(prototype);
            em.DestroyEntity(requestEntity);

            // Раскладка — в Burst-job'е, а не в managed-цикле.
            new PlaceJob { Side = side }.ScheduleParallel();
            _ = cells;
        }
    }

    public struct FieldRequest : IComponentData
    {
        public UnityObjectRef<Mesh> Mesh;
        public UnityObjectRef<Material> Material;
        public int Side;
    }

    [BurstCompile]
    public partial struct PlaceJob : IJobEntity
    {
        public int Side;

        private void Execute([EntityIndexInQuery] int index, ref LocalTransform transform, ref FieldCell cell)
        {
            cell.Grid = new float2(index % Side, index / Side) - Side * 0.5f;
            transform = LocalTransform.FromPositionRotationScale(new float3(cell.Grid.x, 0f, cell.Grid.y) * 0.6f, quaternion.identity, 0.5f);
        }
    }

    [BurstCompile]
    [UpdateBefore(typeof(TransformSystemGroup))]
    public partial struct FieldWaveSystem : ISystem
    {
        public void OnCreate(ref SystemState state) => state.RequireForUpdate<FieldCell>();

        [BurstCompile]
        public void OnUpdate(ref SystemState state) =>
            new HeightJob { Time = (float)SystemAPI.Time.ElapsedTime }.ScheduleParallel();
    }

    [BurstCompile]
    public partial struct HeightJob : IJobEntity
    {
        public float Time;

        private void Execute(ref LocalTransform transform, in FieldCell cell) =>
            transform.Position.y = math.sin(math.length(cell.Grid) * 0.15f - Time * 2f) * 2f;
    }
}
