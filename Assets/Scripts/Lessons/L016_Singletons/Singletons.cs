// Урок 016. Синглтоны.
// Компонент ровно на одной сущности: настройки, счёт, состояние игры, ввод.
// GetSingleton бросает исключение при 0 или >1 сущностях — поэтому RequireForUpdate или TryGetSingleton.
// Синглтон-буфер — очередь событий (так события собирает эта игра, StationEvent).
// Создавать синглтон лучше в подсцене (бейкер) или один раз в bootstrap:
// OnCreate системы выполняется в каждом мире, в том числе в игровом.

using Unity.Burst;
using Unity.Entities;

namespace GasStation.Lessons.L016
{
    public struct GameState : IComponentData
    {
        public int Wave;
        public float Money;
    }

    public struct GameEvent : IBufferElementData
    {
        public int Type;
    }

    [BurstCompile]
    public partial struct GameStateSystem : ISystem
    {
        public void OnCreate(ref SystemState state) => state.RequireForUpdate<GameState>();

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            var game = SystemAPI.GetSingletonRW<GameState>();
            var events = SystemAPI.GetSingletonBuffer<GameEvent>();
            foreach (var e in events)
                if (e.Type == 1)
                    game.ValueRW.Wave++;
            events.Clear();
        }
    }

    // Создать из кода: var e = entityManager.CreateSingleton(new GameState { Money = 100 }); entityManager.AddBuffer<GameEvent>(e);
}
