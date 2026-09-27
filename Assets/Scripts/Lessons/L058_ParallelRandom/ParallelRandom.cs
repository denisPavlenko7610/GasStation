// Урок 058. Random в параллельных jobs и детерминизм.
// Один Random на всех в ScheduleParallel нельзя: он struct, у каждого потока будет копия → одинаковые числа
// (или гонка, если хранить в общем месте). Способы:
//  1) Random в компоненте каждой сущности (как Spawner в уроке 034) — детерминированно, но +4 байта на сущность.
//  2) Random.CreateFromIndex(seed ^ entityIndex ^ frame) внутри Execute — без хранения, детерминированно.
// Детерминизм нужен для реплеев, сети с lockstep и тестов: одинаковый seed → одинаковый результат.
// Внимание: float-результаты между разными CPU/платформами могут отличаться; Burst FloatMode.Deterministic — отдельная тема.

using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace GasStation.Lessons.L058
{
    public struct Jitter : IComponentData
    {
        public float Amount;
    }

    [BurstCompile]
    public partial struct JitterJob : IJobEntity
    {
        public uint Seed;

        private void Execute([EntityIndexInQuery] int index, ref LocalTransform transform, in Jitter jitter)
        {
            // Уникальный поток случайных чисел на сущность и кадр. CreateFromIndex сам «перемешивает» индекс.
            var random = Random.CreateFromIndex(Seed + (uint)index);
            transform.Position += random.NextFloat3Direction() * jitter.Amount;
        }
    }

    [BurstCompile]
    public partial struct JitterSystem : ISystem
    {
        private uint _frame;

        public void OnCreate(ref SystemState state) => state.RequireForUpdate<Jitter>();

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            _frame++;
            new JitterJob { Seed = _frame * 7919u }.ScheduleParallel();
        }
    }
    // Ловушка: [EntityIndexInQuery] меняется, когда сущности создаются/удаляются — для строгого детерминизма
    // бери стабильный id из компонента.
}
