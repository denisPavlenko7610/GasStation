// N09. Unity.Mathematics в обычном коде.
// float3 ↔ Vector3, quaternion ↔ Quaternion конвертируются неявно — можно смешивать.
// Когда брать Mathematics: код, который пойдёт в Burst/jobs (иначе Burst не векторизует Vector3-математику так же хорошо),
// нужны swizzle (p.xz), покомпонентные math.min/select, noise. Для остального кода Vector3 привычнее — это нормально.
// Отличия, на которых ошибаются: math.mul(q, v) вместо q * v для поворота вектора; углы в радианах;
// quaternion.Euler принимает радианы и порядок ZXY по умолчанию; math.lerp не зажимает t в [0,1].

using Unity.Mathematics;
using UnityEngine;

namespace GasStation.Lessons.NoEcs
{
    public static class MathInterop
    {
        public static Vector3 RotateAround(Vector3 point, Vector3 pivot, float degrees)
        {
            float3 p = point;                                   // неявно из Vector3
            quaternion q = quaternion.RotateY(math.radians(degrees));
            float3 rotated = math.mul(q, p - (float3)pivot) + (float3)pivot;
            return rotated;                                     // неявно в Vector3
        }

        public static float2 FlatPosition(Vector3 v) => ((float3)v).xz; // swizzle — удобство Mathematics
    }
}
