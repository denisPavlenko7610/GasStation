// N05. Native-контейнеры в MonoBehaviour: правила жизни.
//  * Persistent — создать в Awake/OnEnable, освободить в OnDestroy/OnDisable. Иначе утечка (в консоли предупреждение).
//  * Перед Dispose — Complete у всех jobs, которые их используют (или Dispose(jobHandle)).
//  * Temp — только внутри одного метода/кадра; TempJob — для jobs, освободить в течение 4 кадров.
//  * С отключённой перезагрузкой домена (Enter Play Mode Options, как в этом проекте) статические Native-контейнеры
//    переживают выход из Play — освобождай их явно, иначе утечка между запусками.

using Unity.Collections;
using UnityEngine;

namespace GasStation.Lessons.NoEcs
{
    public class NativeInMono : MonoBehaviour
    {
        private NativeHashMap<int, Vector3> _spawnPoints;

        private void Awake() => _spawnPoints = new NativeHashMap<int, Vector3>(64, Allocator.Persistent);

        public void Register(int id, Vector3 point) => _spawnPoints[id] = point;

        public bool TryGet(int id, out Vector3 point) => _spawnPoints.TryGetValue(id, out point);

        private void OnDestroy()
        {
            if (_spawnPoints.IsCreated)
                _spawnPoints.Dispose();
        }
    }
}
