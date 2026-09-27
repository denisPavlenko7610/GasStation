// Урок 053. Burst: что можно и что нельзя.
// Burst компилирует C# в оптимизированный нативный код (LLVM). Работает для jobs, ISystem и [BurstCompile]-статических методов.
// Нельзя внутри Burst: managed-типы (class, string, массивы C#, List), GC-аллокации, виртуальные вызовы,
// try/catch (исключения есть только с включённой проверкой безопасности; в релизе — нет), статические
// изменяемые поля (только readonly и SharedStatic).
// Можно: struct, Unity.Mathematics, Native-контейнеры, FixedString, Debug.Log с константой/интерполяцией FixedString.
// Отладка: точки останова не работают — Jobs > Burst > Enable Compilation выключить, или [BurstDiscard] для логов.
// Ошибки Burst (например BC1028 — managed-массив) видны в консоли при компиляции (урок 005).

using Unity.Burst;
using Unity.Collections;
using UnityEngine;

namespace GasStation.Lessons.L053
{
    [BurstCompile]
    public static class BurstMath
    {
        // Статический Burst-метод: вызывается из обычного C# как обычная функция, выполняется нативно.
        // Параметры — только blittable/ref/in/указатели.
        [BurstCompile]
        public static void SumSquares(in NativeArray<float> values, out float result)
        {
            float sum = 0f;
            for (int i = 0; i < values.Length; i++)
                sum += values[i] * values[i];
            result = sum;
            Log(sum);
        }

        // Выполняется только без Burst (в Burst вызов вырезается). Для отладочного managed-кода.
        [BurstDiscard]
        private static void Log(float value) => Debug.Log($"[L053] managed-путь, sum={value}");
    }

    // SharedStatic — «статическая переменная», доступная и из Burst, и из C#.
    public struct DifficultyKey { }

    public static class Difficulty
    {
        public static readonly SharedStatic<float> Multiplier = SharedStatic<float>.GetOrCreate<DifficultyKey>();
    }
}
