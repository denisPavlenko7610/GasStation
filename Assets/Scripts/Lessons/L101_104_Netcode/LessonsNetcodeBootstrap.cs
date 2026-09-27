// Уроки 101–104. Bootstrap Netcode for Entities.
// ВАЖНО (проверено): установка пакета com.unity.netcode сразу подменяет запуск миров во ВСЁМ проекте —
// вместо Default World создаются ServerWorld + ClientWorld, и обычная игра начинает считаться дважды.
// Этот bootstrap создаёт сетевые миры только в сценах папки L101_104_Netcode, а везде
// (игра, остальные уроки) — обычный локальный мир. Unity берёт ICustomBootstrap автоматически.
// Альтернативы: компонент OverrideAutomaticNetcodeBootstrap в сцене или отключение в Project Settings > Multiplayer.

using Unity.NetCode;
using UnityEngine.SceneManagement;

namespace GasStation.Lessons.Netcode
{
    [UnityEngine.Scripting.Preserve]
    public class LessonsNetcodeBootstrap : ClientServerBootstrap
    {
        public override bool Initialize(string defaultWorldName)
        {
            if (SceneManager.GetActiveScene().path.Contains("/L101_104_Netcode/"))
            {
                AutoConnectPort = 7979; // сервер слушает, клиент в редакторе сам подключается
                // Без этого сеть «замирает» и отключается, когда окно теряет фокус (Netcode предупреждает в консоли).
                UnityEngine.Application.runInBackground = true;
                return base.Initialize(defaultWorldName);
            }

            CreateLocalWorld(defaultWorldName);
            return true;
        }
    }
}
