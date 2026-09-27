// Урок 006. Жизненный цикл систем.
// Сцена L006_SystemLifecycle: переключатель каждые 2 с добавляет/убирает тег Active; система вращения
// «просыпается» и «засыпает» (OnStartRunning/OnStopRunning), а SystemBase пишет статус в TextMesh.

using Unity.Entities;
using UnityEngine;

namespace GasStation.Lessons.L006
{
    public struct Switch : IComponentData
    {
        public float Period;
        public float Timer;
    }

    public struct Active : IComponentData
    {
    }

    public struct Spinner : IComponentData
    {
    }

    public class LifecycleAuthoring : MonoBehaviour
    {
        public bool isSwitch;

        private class Baker : Baker<LifecycleAuthoring>
        {
            public override void Bake(LifecycleAuthoring authoring)
            {
                if (authoring.isSwitch)
                    AddComponent(GetEntity(TransformUsageFlags.None), new Switch { Period = 2f });
                else
                    AddComponent<Spinner>(GetEntity(TransformUsageFlags.Dynamic));
            }
        }
    }
}
