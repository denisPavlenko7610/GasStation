// Урок 047. Камера (GameObject) следует за сущностью.
// Камеры в ECS нет — это обычный GameObject. Нужен managed-мост: система без Burst копирует позицию сущности в Transform.
// Порядок: после TransformSystemGroup (LocalToWorld уже актуален), до рендера → PresentationSystemGroup
// или LateSimulationSystemGroup. Иначе камера отстаёт на кадр и объект «дрожит».
// Сглаживание — по unscaled времени, чтобы камера работала на паузе. Так камера сделана и в этой игре.
// Сцена L047_CameraFollow: сущность-«машина» ездит по кругу, камера плавно следует за ней.

using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;

namespace GasStation.Lessons.L047
{
    public struct CameraTarget : IComponentData { }

    public struct CircleDriver : IComponentData
    {
        public float Radius;
        public float Speed;
    }

    [BurstCompile]
    [UpdateBefore(typeof(TransformSystemGroup))]
    public partial struct CircleDriveSystem : ISystem
    {
        public void OnCreate(ref SystemState state) => state.RequireForUpdate<CircleDriver>();

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            float t = (float)SystemAPI.Time.ElapsedTime;
            foreach (var (transform, driver) in SystemAPI.Query<RefRW<LocalTransform>, RefRO<CircleDriver>>())
            {
                float a = t * driver.ValueRO.Speed;
                transform.ValueRW.Position = new float3(math.cos(a), 0f, math.sin(a)) * driver.ValueRO.Radius;
                transform.ValueRW.Rotation = quaternion.LookRotationSafe(new float3(-math.sin(a), 0f, math.cos(a)), math.up());
            }
        }
    }

    [UpdateInGroup(typeof(PresentationSystemGroup), OrderFirst = true)]
    public partial class CameraFollowSystem : SystemBase
    {
        private static readonly Vector3 Offset = new(0f, 4f, -8f);

        protected override void OnCreate() => RequireForUpdate<CameraTarget>();

        protected override void OnUpdate()
        {
            var camera = Camera.main;
            if (camera == null)
                return;

            var target = SystemAPI.GetComponent<LocalToWorld>(SystemAPI.GetSingletonEntity<CameraTarget>());
            Vector3 position = target.Position;
            Quaternion rotation = target.Rotation;

            Vector3 desired = position + rotation * Offset;
            float k = 1f - Mathf.Exp(-6f * UnityEngine.Time.unscaledDeltaTime);
            camera.transform.position = Vector3.Lerp(camera.transform.position, desired, k);
            camera.transform.rotation = Quaternion.LookRotation(position + Vector3.up - camera.transform.position);
        }
    }
}
