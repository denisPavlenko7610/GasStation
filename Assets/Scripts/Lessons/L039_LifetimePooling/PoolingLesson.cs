// Урок 039. Время жизни и пулинг.
// Время жизни — урок 036 (Lifetime + ECB.DestroyEntity).
// Пулинг в ECS нужен реже, чем в MonoBehaviour: Instantiate/Destroy сущностей дешёвые (нет GC), особенно пачками.
// Но частый спавн/удаление по одной — это структурные изменения каждый кадр. Пул на enableable-компоненте:
// сущности создаются заранее, «выдача» и «возврат» — только переключение флага, без смены архетипа.
// Выключенная пуля по-прежнему рисуется! Скрывать: переносить далеко, или MaterialMeshInfo тоже enableable
// (выключенный MaterialMeshInfo = не рисуется) — это стандартный приём Entities Graphics.

using Unity.Burst;
using Unity.Entities;
using Unity.Rendering;
using Unity.Transforms;

namespace GasStation.Lessons.L039
{
    public struct PooledBullet : IComponentData, IEnableableComponent
    {
        public float TimeLeft;
    }

    [BurstCompile]
    public partial struct BulletPoolSystem : ISystem
    {
        public void OnCreate(ref SystemState state) => state.RequireForUpdate<PooledBullet>();

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            float dt = SystemAPI.Time.DeltaTime;
            // Активные пули летят; истекшие возвращаются в пул: выключаем флаг и рендер.
            foreach (var (bullet, transform, active, visible) in SystemAPI
                         .Query<RefRW<PooledBullet>, RefRW<LocalTransform>, EnabledRefRW<PooledBullet>, EnabledRefRW<MaterialMeshInfo>>())
            {
                bullet.ValueRW.TimeLeft -= dt;
                transform.ValueRW.Position += transform.ValueRO.Forward() * 20f * dt;
                if (bullet.ValueRO.TimeLeft > 0f)
                    continue;
                active.ValueRW = false;
                visible.ValueRW = false;
            }
        }
    }

    // Выдача: найти сущность с выключенным PooledBullet (Query ... .WithDisabled<PooledBullet>()),
    // выставить позицию, TimeLeft, SetComponentEnabled<PooledBullet>(e, true) и SetComponentEnabled<MaterialMeshInfo>(e, true).
}
