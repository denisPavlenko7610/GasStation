// Урок 080. UI-мост: данные ECS → интерфейс, команды интерфейса → ECS.
// UI не читает EntityManager сам: SystemBase раз в кадр копирует нужное в простую модель,
// а UI (UI Toolkit/uGUI) рисует модель. Команды UI кладёт в очередь, система выполняет их в ECS.
// Так UI не зависит от мира (пересоздание мира, загрузка сцен) и не вызывает sync points.

using System.Collections.Generic;
using Unity.Entities;

namespace GasStation.Lessons.L080
{
    public struct Wallet : IComponentData
    {
        public int Coins;
    }

    // Модель для UI: обычный managed-класс. В этой игре аналог — HudModel.
    public static class WalletModel
    {
        public static bool HasData;
        public static int Coins;
        public static readonly Queue<int> SpendRequests = new(); // команды от UI
    }

    [UpdateInGroup(typeof(PresentationSystemGroup))]
    public partial class WalletBridgeSystem : SystemBase
    {
        protected override void OnCreate() => RequireForUpdate<Wallet>();

        protected override void OnUpdate()
        {
            var wallet = SystemAPI.GetSingletonRW<Wallet>();

            // UI → ECS
            while (WalletModel.SpendRequests.Count > 0)
            {
                int amount = WalletModel.SpendRequests.Dequeue();
                if (wallet.ValueRO.Coins >= amount)
                    wallet.ValueRW.Coins -= amount;
            }

            // ECS → UI
            WalletModel.Coins = wallet.ValueRO.Coins;
            WalletModel.HasData = true;
        }

        protected override void OnStopRunning() => WalletModel.HasData = false;
    }

    // UI (MonoBehaviour с Label/Text) читает WalletModel.Coins в Update и по кнопке вызывает
    // WalletModel.SpendRequests.Enqueue(10). Никаких ссылок на Entity в UI.
}
