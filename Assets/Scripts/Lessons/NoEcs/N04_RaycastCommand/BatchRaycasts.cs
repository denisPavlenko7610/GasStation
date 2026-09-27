// N04. Пакетные raycast'ы PhysX: RaycastCommand.
// Сотни Physics.Raycast в Update — дорого. RaycastCommand.ScheduleBatch выполняет их пачкой на рабочих потоках.
// Работает с обычной физикой GameObject'ов (PhysX), не с Unity Physics. Есть Spherecast/Boxcast/OverlapSphereCommand.

using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace GasStation.Lessons.NoEcs
{
    public class BatchRaycasts : MonoBehaviour
    {
        public Transform[] sensors; // например, датчики «земли» у сотни юнитов
        public float distance = 5f;

        private void Update()
        {
            int n = sensors.Length;
            var commands = new NativeArray<RaycastCommand>(n, Allocator.TempJob);
            var results = new NativeArray<RaycastHit>(n, Allocator.TempJob);

            for (int i = 0; i < n; i++)
                commands[i] = new RaycastCommand(sensors[i].position, Vector3.down, QueryParameters.Default, distance);

            // minCommandsPerJob: сколько лучей на один рабочий поток.
            RaycastCommand.ScheduleBatch(commands, results, 32).Complete();

            for (int i = 0; i < n; i++)
            {
                bool grounded = results[i].collider != null; // collider == null → промах
                _ = grounded;
            }

            commands.Dispose();
            results.Dispose();
        }
    }
}
