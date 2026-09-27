// Урок 032. Сущность-состояние бенчмарка и вывод в TextMesh (managed, вызывается из системы без Burst).

using Unity.Entities;
using UnityEngine;

namespace GasStation.Lessons.L032
{
    public class BenchStateAuthoring : MonoBehaviour
    {
        private class Baker : Baker<BenchStateAuthoring>
        {
            public override void Bake(BenchStateAuthoring authoring) =>
                AddComponent(GetEntity(TransformUsageFlags.None), new BenchState());
        }
    }

    public static class BenchLabel
    {
        private static readonly string[] Names = { "Query без Burst", "IJobEntity.Run (Burst)", "IJobEntity.Schedule", "IJobEntity.ScheduleParallel" };
        private static readonly float[] Average = new float[4];
        private static TextMesh _label;

        public static void Report(int mode, float ms)
        {
            Average[mode] = Mathf.Lerp(Average[mode] == 0f ? ms : Average[mode], ms, 0.05f);
            if (_label == null)
                _label = GameObject.Find("Bench")?.GetComponent<TextMesh>();
            if (_label == null)
                return;

            var text = "100 000 сущностей, мс за кадр:\n";
            for (int i = 0; i < 4; i++)
                text += (i == mode ? "> " : "  ") + Names[i] + ": " + (Average[i] > 0f ? Average[i].ToString("F2") : "—") + "\n";
            _label.text = text;
        }
    }
}
