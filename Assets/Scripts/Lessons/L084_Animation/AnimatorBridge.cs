// Урок 084. Анимация персонажа: companion Animator (самый частый «костыль», урок 067).
// Сущность — логика и позиция. Префаб-GameObject с Animator — только визуал. Мост:
//  1) при появлении сущности создаёт GameObject из префаба (ссылка через UnityObjectRef, урок 019);
//  2) каждый кадр копирует позицию и параметры анимации (скорость) в Transform и Animator;
//  3) при уничтожении сущности — убирает GameObject (cleanup-компонент, урок 017).

using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

namespace GasStation.Lessons.L084
{
    public struct AnimatedView : IComponentData
    {
        public UnityObjectRef<GameObject> Prefab;
        public float Speed;
    }

    // Cleanup хранит ссылку на созданный GameObject и переживает DestroyEntity.
    public struct AnimatedViewInstance : ICleanupComponentData
    {
        public UnityObjectRef<GameObject> Instance;
    }

    [UpdateInGroup(typeof(PresentationSystemGroup))]
    public partial class AnimatorBridgeSystem : SystemBase
    {
        private static readonly int SpeedParam = Animator.StringToHash("Speed");

        protected override void OnCreate() => RequireAnyForUpdate(
            SystemAPI.QueryBuilder().WithAll<AnimatedView>().Build(),
            SystemAPI.QueryBuilder().WithAll<AnimatedViewInstance>().Build());

        protected override void OnUpdate()
        {
            var em = EntityManager;

            // 1) Новые: есть AnimatedView, нет инстанса.
            foreach (var (view, entity) in SystemAPI.Query<RefRO<AnimatedView>>().WithNone<AnimatedViewInstance>().WithEntityAccess())
            {
                var go = Object.Instantiate(view.ValueRO.Prefab.Value);
                em.AddComponentData(entity, new AnimatedViewInstance { Instance = go });
                break; // структурное изменение внутри foreach запрещено — по одной за кадр (или ECB)
            }

            // 2) Синхронизация.
            foreach (var (view, instance, world) in SystemAPI.Query<RefRO<AnimatedView>, RefRO<AnimatedViewInstance>, RefRO<LocalToWorld>>())
            {
                var go = instance.ValueRO.Instance.Value;
                if (go == null)
                    continue;
                go.transform.SetPositionAndRotation(world.ValueRO.Position, world.ValueRO.Rotation);
                if (go.TryGetComponent(out Animator animator))
                    animator.SetFloat(SpeedParam, view.ValueRO.Speed);
            }

            // 3) Уничтоженные сущности: остался только cleanup.
            foreach (var (instance, entity) in SystemAPI.Query<RefRO<AnimatedViewInstance>>().WithNone<AnimatedView>().WithEntityAccess())
            {
                Object.Destroy(instance.ValueRO.Instance.Value);
                em.RemoveComponent<AnimatedViewInstance>(entity);
                break;
            }
        }
    }
    // Упрощено ради читаемости (по одной сущности за кадр). В проекте — ECB и пул GameObject'ов.
}
