// Урок 050. Authoring турели и целей.

using Unity.Entities;
using UnityEngine;

namespace GasStation.Lessons.L050
{
    public class TurretAuthoring : MonoBehaviour
    {
        public GameObject head; // дочерний объект
        public float turnSpeed = 4f;
        public bool isTarget;
        public float phase;

        private class Baker : Baker<TurretAuthoring>
        {
            public override void Bake(TurretAuthoring authoring)
            {
                var entity = GetEntity(TransformUsageFlags.Dynamic);
                if (authoring.isTarget)
                {
                    AddComponent(entity, new TurretTarget { Phase = authoring.phase });
                    return;
                }

                AddComponent(entity, new Turret
                {
                    Head = GetEntity(authoring.head, TransformUsageFlags.Dynamic),
                    TurnSpeed = authoring.turnSpeed
                });
            }
        }
    }
}
