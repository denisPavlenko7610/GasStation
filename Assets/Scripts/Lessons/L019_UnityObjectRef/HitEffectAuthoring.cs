// Урок 019. Ссылки на ассеты без managed-компонентов: UnityObjectRef<T>.
// В 6.6 class-компоненты устарели. Ссылку на Mesh, Material, ScriptableObject, префаб-GameObject храним в
// unmanaged-компоненте как UnityObjectRef<T>; объект — через .Value. В 6.6 доступ заметно ускорили.
// .Value — managed-вызов: из Burst и jobs нельзя, только в системе без Burst на главном потоке.
// Костыль для данных без unmanaged-аналога (AnimationCurve и т. п.): положить их в ScriptableObject,
// созданный в бейкере, и ссылаться на него через UnityObjectRef (так советует upgrade guide 6.6).

using Unity.Entities;
using UnityEngine;

namespace GasStation.Lessons.L019
{
    public struct HitEffect : IComponentData
    {
        public UnityObjectRef<GameObject> Prefab; // GameObject-префаб эффекта (частицы, звук)
        public UnityObjectRef<AudioClip> Sound;
    }

    public class HitEffectAuthoring : MonoBehaviour
    {
        public GameObject effectPrefab;
        public AudioClip sound;

        private class Baker : Baker<HitEffectAuthoring>
        {
            public override void Bake(HitEffectAuthoring authoring)
            {
                // Неявное преобразование из объекта в UnityObjectRef.
                AddComponent(GetEntity(TransformUsageFlags.None), new HitEffect
                {
                    Prefab = authoring.effectPrefab,
                    Sound = authoring.sound
                });
            }
        }
    }

    // Использование — managed-мост: SystemBase без Burst.
    public partial class HitEffectSpawnSystem : SystemBase
    {
        protected override void OnCreate() => RequireForUpdate<HitEffect>();

        protected override void OnUpdate()
        {
            foreach (var effect in SystemAPI.Query<RefRO<HitEffect>>())
            {
                GameObject prefab = effect.ValueRO.Prefab.Value;
                if (prefab == null)
                    continue;
                // Здесь создали бы GameObject по событию попадания (урок 083).
            }
        }
    }
}
