// Урок 009. Пауза через Time.timeScale: SystemAPI.Time тоже останавливается. Сфера большая — пауза.

using UnityEngine;

namespace GasStation.Lessons.L009
{
    public class PauseBlinker : MonoBehaviour
    {
        private void Update()
        {
            bool paused = Mathf.FloorToInt(Time.unscaledTime / 3f) % 2 == 1;
            Time.timeScale = paused ? 0f : 1f;
            transform.localScale = Vector3.one * (paused ? 1f : 0.3f);
        }

        private void OnDestroy() => Time.timeScale = 1f;
    }
}
