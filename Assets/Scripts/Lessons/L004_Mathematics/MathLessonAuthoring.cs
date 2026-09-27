// Урок 004. Unity.Mathematics — математика для ECS и Burst.
// float3/quaternion вместо Vector3/Quaternion, функции в статическом классе math, углы в радианах.
// Сцена L004_Mathematics: цель летает по «восьмёрке», кубы догоняют её и поворачиваются к ней.

using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace GasStation.Lessons.L004
{
    public struct ChaseTarget : IComponentData
    {
        public float3 Center;
        public float Size;
    }

    public struct Chaser : IComponentData
    {
        public float Speed;
        public float TurnRate;
        public float StopDistance;
    }

    public class MathLessonAuthoring : MonoBehaviour
    {
        public bool isTarget;
        public float speed = 3f;
        public float turnRate = 5f;

        private class Baker : Baker<MathLessonAuthoring>
        {
            public override void Bake(MathLessonAuthoring authoring)
            {
                var entity = GetEntity(TransformUsageFlags.Dynamic);
                if (authoring.isTarget)
                    AddComponent(entity, new ChaseTarget { Center = GetComponent<Transform>().position, Size = 6f });
                else
                    AddComponent(entity, new Chaser { Speed = authoring.speed, TurnRate = authoring.turnRate, StopDistance = 1.5f });
            }
        }
    }
}
