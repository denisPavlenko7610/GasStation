// Урок 044. Иерархии: Parent и Child.
// Дочерняя сущность хранит Parent (ссылку на родителя), родитель — буфер Child (заполняет ParentSystem сам).
// LocalTransform ребёнка — относительно родителя. Иерархию меняют ТОЛЬКО через Parent: добавить/снять/поменять.
// Child — только для чтения: его пересобирает система трансформов (в следующем кадре).
// Ловушки: смена родителя — структурное изменение; после неё ребёнок «прыгает», если не пересчитать
// его LocalTransform в систему координат нового родителя. Глубокие иерархии медленнее плоских.

using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace GasStation.Lessons.L044
{
    public static class HierarchyUtils
    {
        // Прикрепить child к newParent, сохранив его мировое положение.
        public static void Attach(EntityManager em, Entity child, Entity newParent)
        {
            float4x4 childWorld = em.GetComponentData<LocalToWorld>(child).Value;
            float4x4 parentWorld = em.GetComponentData<LocalToWorld>(newParent).Value;
            float4x4 local = math.mul(math.inverse(parentWorld), childWorld);

            if (em.HasComponent<Parent>(child))
                em.SetComponentData(child, new Parent { Value = newParent });
            else
                em.AddComponentData(child, new Parent { Value = newParent });

            // Предполагаем равномерный масштаб родителя (иначе нужен PostTransformMatrix).
            em.SetComponentData(child, LocalTransform.FromMatrix(local));
        }

        // Открепить, оставив объект на месте в мире.
        public static void Detach(EntityManager em, Entity child)
        {
            float4x4 world = em.GetComponentData<LocalToWorld>(child).Value;
            em.RemoveComponent<Parent>(child);
            em.SetComponentData(child, LocalTransform.FromMatrix(world));
        }
    }
}
