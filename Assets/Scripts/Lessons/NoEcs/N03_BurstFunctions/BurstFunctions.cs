// N03. Burst-функции из обычного C#.
// [BurstCompile] на статическом классе и методе → вызов из MonoBehaviour выполняется нативно (direct call).
// Параметры — blittable-типы, указатели, ref/in на struct'ы (в т.ч. NativeArray). Возврат — только blittable.
// Выгодно для тяжёлых чистых функций (генерация, поиск пути, геометрия) без затрат на планирование jobs.

using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;

namespace GasStation.Lessons.NoEcs
{
    [BurstCompile]
    public static class GeometryBurst
    {
        // Площадь многоугольника (формула шнурков). Вызов: GeometryBurst.PolygonArea(in points, out area).
        [BurstCompile]
        public static void PolygonArea(in NativeArray<float2> points, out float area)
        {
            float sum = 0f;
            for (int i = 0; i < points.Length; i++)
            {
                float2 a = points[i];
                float2 b = points[(i + 1) % points.Length];
                sum += a.x * b.y - b.x * a.y;
            }
            area = math.abs(sum) * 0.5f;
        }
    }
    // Проверить, что Burst сработал: Jobs > Burst > Open Inspector → найди GeometryBurst.PolygonArea.
}
