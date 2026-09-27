// Урок 005. Миры (World).
// World = свой EntityManager + свои системы. По умолчанию есть Default World (в Play Mode) и Editor World.
// Свой мир нужен для симуляции «в стороне»: сервер, превью, расчёт на будущее, тесты.
// Сцена L005_Worlds: этот MonoBehaviour создаёт мир «Lesson World», тикает его 2 раза в секунду
// и пишет в TextMesh число сущностей в обоих мирах. Мир виден внизу Hierarchy отдельным узлом.
// Костыль: в своём мире нет систем рендера, поэтому его сущности не рисуются (нужно добавлять группы вручную).

using Unity.Burst;
using Unity.Entities;
using UnityEngine;

namespace GasStation.Lessons.L005
{
    public struct Counter : IComponentData
    {
        public int Ticks;
    }

    // DisableAutoCreation: система не попадёт в Default World автоматически — создадим её сами.
    [DisableAutoCreation]
    [BurstCompile]
    public partial struct SpawnCounterSystem : ISystem
    {
        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            // Структурное изменение прямо в OnUpdate допустимо на главном потоке (подробно — модуль 4).
            // CreateEntity(typeof(Counter)) создаёт managed-массив типов — Burst его не компилирует (ошибка BC1028).
            var entity = state.EntityManager.CreateEntity();
            state.EntityManager.AddComponentData(entity, new Counter { Ticks = (int)state.WorldUnmanaged.Time.ElapsedTime });
        }
    }

    public class CustomWorldDemo : MonoBehaviour
    {
        public TextMesh label;
        public float tickInterval = 0.5f;

        private World _world;
        private SystemHandle _spawner;
        private float _nextTick;
        private double _elapsed;

        private void Start()
        {
            _world = new World("Lesson World");
            _spawner = _world.CreateSystem<SpawnCounterSystem>();
        }

        private void Update()
        {
            if (Time.time < _nextTick)
                return;
            _nextTick = Time.time + tickInterval;

            // Время своего мира задаём сами — и сами же вызываем Update системы (или группы).
            _elapsed += tickInterval;
            _world.SetTime(new Unity.Core.TimeData(_elapsed, tickInterval));
            _spawner.Update(_world.Unmanaged);

            int mine = _world.EntityManager.UniversalQuery.CalculateEntityCount();
            int main = World.DefaultGameObjectInjectionWorld.EntityManager.UniversalQuery.CalculateEntityCount();
            if (label != null)
                label.text = $"Lesson World: {mine} entities\nDefault World: {main} entities";
        }

        private void OnDestroy()
        {
            // Свой мир обязательно освобождать — иначе утечка нативной памяти.
            if (_world is { IsCreated: true })
                _world.Dispose();
        }
    }
}
