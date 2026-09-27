// Урок 083. Звук и эффекты по событиям из ECS.
// ECS-системы (Burst, jobs) не могут играть звук. Они пишут событие в буфер-синглтон (ECB/ParallelWriter или
// напрямую), а managed-мост в PresentationSystemGroup забирает события и проигрывает эффекты через пул GameObject'ов.
// Так же в этой игре StationEvent → StationAudio/HUD-сообщения.

using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace GasStation.Lessons.L083
{
    public enum FxType : byte
    {
        Explosion,
        Coin
    }

    public struct FxEvent : IBufferElementData
    {
        public FxType Type;
        public float3 Position;
    }

    public struct FxQueue : IComponentData { } // сущность-синглтон с буфером FxEvent

    [UpdateInGroup(typeof(PresentationSystemGroup))]
    public partial class FxPlaybackSystem : SystemBase
    {
        private AudioClip _explosion;

        protected override void OnCreate() => RequireForUpdate<FxQueue>();

        protected override void OnUpdate()
        {
            var events = SystemAPI.GetSingletonBuffer<FxEvent>();
            foreach (var e in events)
            {
                switch (e.Type)
                {
                    case FxType.Explosion:
                        if (_explosion != null)
                            AudioSource.PlayClipAtPoint(_explosion, e.Position);
                        // + взять систему частиц из пула и поставить в e.Position
                        break;
                    case FxType.Coin:
                        break;
                }
            }
            events.Clear();
        }
    }

    // Запись события из Burst-системы: SystemAPI.GetSingletonBuffer<FxEvent>().Add(new FxEvent {...});
    // Из параллельной job: ecb.AppendToBuffer(sortKey, queueEntity, new FxEvent {...}).
}
