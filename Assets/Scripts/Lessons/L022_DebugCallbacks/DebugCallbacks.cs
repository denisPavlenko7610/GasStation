// Урок 022. IDebugOnAdded / IDebugOnRemoved (новое в 6.6, замена окна Journaling).
// Статические колбэки вызываются при добавлении/удалении компонента с любой сущности.
// Работают только в редакторе и development-билдах — для отладки «кто и когда повесил компонент».

using Unity.Entities;
using UnityEngine;

namespace GasStation.Lessons.L022
{
    public struct Burning : IComponentData, IDebugOnAdded, IDebugOnRemoved
    {
        public float Damage;

        public static void OnAdded(Entity entity, in Burning component) =>
            Debug.Log($"[L022] {entity} загорелся, урон {component.Damage}");

        public static void OnRemoved(Entity entity, in Burning component) =>
            Debug.Log($"[L022] {entity} потух");
    }
}
