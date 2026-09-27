// Урок 023. EntityQuery вручную.
// Запрос — «описание набора сущностей». Строится один раз (OnCreate) и кэшируется системой.
// Через него: посчитать, получить массивы, проверить пустоту, пакетно удалить/добавить компоненты.
// Массивы из запроса — копии: изменения в них не попадут в сущности без CopyFromComponentDataArray.

using Unity.Burst;
using Unity.Collections;
using Unity.Entities;

namespace GasStation.Lessons.L023
{
    public struct Coin : IComponentData
    {
        public int Value;
    }

    [BurstCompile]
    public partial struct CoinTotalSystem : ISystem
    {
        private EntityQuery _coins;

        public void OnCreate(ref SystemState state)
        {
            _coins = SystemAPI.QueryBuilder().WithAll<Coin>().Build();
            state.RequireForUpdate(_coins);
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            int count = _coins.CalculateEntityCount();

            // Копия данных во временный массив (Allocator.Temp живёт до конца кадра, Dispose не обязателен).
            var coins = _coins.ToComponentDataArray<Coin>(Allocator.Temp);
            int total = 0;
            foreach (var coin in coins)
                total += coin.Value;

            // Изменить все и записать обратно одной операцией.
            for (int i = 0; i < coins.Length; i++)
                coins[i] = new Coin { Value = coins[i].Value * 2 };
            _coins.CopyFromComponentDataArray(coins);

            _ = count + total;
        }
    }
}
