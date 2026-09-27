// Урок 111. Utility AI на ECS.
// Каждое действие получает оценку 0..1 из «ощущений» (голод, опасность, расстояние); выбирается максимум.
// Хорошо ложится на ECS: оценки — чистая математика в Burst-job по тысячам агентов.
// Выбранное действие включает соответствующее состояние (enableable, урок 097).

using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;

namespace GasStation.Lessons.L111
{
    public enum AgentAction : byte { Wander, Eat, Flee, Sleep }

    public struct Needs : IComponentData
    {
        public float Hunger;   // 0..1
        public float Fatigue;  // 0..1
        public float Danger;   // 0..1, считает система восприятия
    }

    public struct Decision : IComponentData
    {
        public AgentAction Action;
        public float Score;
    }

    [BurstCompile]
    public partial struct DecideJob : IJobEntity
    {
        private void Execute(in Needs needs, ref Decision decision)
        {
            // Кривые отклика: квадрат делает реакцию «ленивой» при малых значениях.
            float4 scores = new float4(
                0.2f,                                // Wander — базовое
                needs.Hunger * needs.Hunger,         // Eat
                math.smoothstep(0.3f, 0.8f, needs.Danger) * 1.5f, // Flee важнее всего
                needs.Fatigue * (1f - needs.Danger)  // Sleep, если не опасно
            );

            // Небольшой бонус текущему действию (инерция) — чтобы агент не «дёргался» между равными вариантами.
            scores[(int)decision.Action] += 0.1f;

            int best = 0;
            for (int i = 1; i < 4; i++)
                if (scores[i] > scores[best])
                    best = i;
            decision.Action = (AgentAction)best;
            decision.Score = scores[best];
        }
    }

    [BurstCompile]
    public partial struct DecideSystem : ISystem
    {
        public void OnCreate(ref SystemState state) => state.RequireForUpdate<Needs>();

        // Решения не нужны каждый кадр: 5 раз в секунду достаточно.
        private float _timer;

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            _timer -= SystemAPI.Time.DeltaTime;
            if (_timer > 0f)
                return;
            _timer = 0.2f;
            new DecideJob().ScheduleParallel();
        }
    }
}
