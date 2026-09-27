// Урок 013. Enableable-компоненты.
// IEnableableComponent выключается без удаления: архетип тот же, структурного изменения нет, можно
// переключать из параллельных jobs. Выключенный компонент запросы по умолчанию не видят.
// Цена — битовая маска на чанк, перебор чуть медленнее. Применение: стан, выбор, состояния, пулинг.

using Unity.Burst;
using Unity.Entities;

namespace GasStation.Lessons.L013
{
    public struct Stunned : IComponentData, IEnableableComponent
    {
        public float TimeLeft;
    }

    public struct Speed : IComponentData
    {
        public float Value;
    }

    [BurstCompile]
    public partial struct StunSystem : ISystem
    {
        public void OnCreate(ref SystemState state) => state.RequireForUpdate<Stunned>();

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            float dt = SystemAPI.Time.DeltaTime;

            // Только сущности с включённым Stunned. EnabledRefRW — флаг включения.
            foreach (var (stun, enabled) in SystemAPI.Query<RefRW<Stunned>, EnabledRefRW<Stunned>>())
            {
                stun.ValueRW.TimeLeft -= dt;
                if (stun.ValueRO.TimeLeft <= 0f)
                    enabled.ValueRW = false;
            }

            // Не оглушённые: Stunned нет или выключен.
            foreach (var speed in SystemAPI.Query<RefRW<Speed>>().WithNone<Stunned>())
                speed.ValueRW.Value = 5f;
        }
    }

    // Включить: SystemAPI.SetComponentEnabled<Stunned>(entity, true) или ecb.SetComponentEnabled.
    // В бейкере стартовать выключенным: AddComponent(entity, new Stunned()); SetComponentEnabled<Stunned>(entity, false);
}
