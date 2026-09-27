// Урок 064. Рисуемые сущности из кода — без бейкинга и префабов.
// RenderMeshUtility.AddComponents добавляет все компоненты рендера (MaterialMeshInfo, RenderMeshArray, границы...).
// Способ для процедурного контента и тестов. Он медленный (managed, структурные изменения) — поэтому
// создай ОДИН образец и Instantiate'ом размножь его (урок 040). Именно так сделан урок 068.

using Unity.Entities;
using Unity.Rendering;
using Unity.Transforms;
using UnityEngine;
using UnityEngine.Rendering;

namespace GasStation.Lessons.L064
{
    public static class RenderFromCode
    {
        // Создаёт рисуемую сущность-прототип с LocalTransform. Вызывать на главном потоке.
        public static Entity CreatePrototype(EntityManager em, Mesh mesh, Material material)
        {
            var entity = em.CreateEntity();
            var description = new RenderMeshDescription(ShadowCastingMode.On, receiveShadows: true);
            var meshArray = new RenderMeshArray(new[] { material }, new[] { mesh });

            RenderMeshUtility.AddComponents(entity, em, description, meshArray,
                MaterialMeshInfo.FromRenderMeshArrayIndices(0, 0));

            // Трансформ бейкер тут не добавит — добавляем сами.
            em.AddComponentData(entity, LocalTransform.Identity);
            return entity;
        }
    }
}
