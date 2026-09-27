// Урок 090. Content Management: слабые ссылки на обычные ассеты.
// WeakObjectReference<T> — ссылка на Texture/Mesh/Material/AudioClip, которая не грузит ассет сразу.
// LoadAsync() → ждать LoadingStatus == Completed → Result. Release() — отпустить (счётчик ссылок).
// Можно хранить в unmanaged-компоненте (в отличие от прямой ссылки). Работает с content archives и
// удалённой доставкой контента (RemoteContentCatalogBuildUtility.PublishContent) — альтернатива Addressables для ECS.

using Unity.Entities;
using Unity.Entities.Content;
using UnityEngine;

namespace GasStation.Lessons.L090
{
    public struct Skin : IComponentData
    {
        public WeakObjectReference<Texture2D> Texture;
        public bool Applied;
    }

    public partial class SkinLoadSystem : SystemBase
    {
        protected override void OnCreate() => RequireForUpdate<Skin>();

        protected override void OnUpdate()
        {
            foreach (var skin in SystemAPI.Query<RefRW<Skin>>())
            {
                if (skin.ValueRO.Applied)
                    continue;

                var reference = skin.ValueRO.Texture;
                switch (reference.LoadingStatus)
                {
                    case ObjectLoadingStatus.None:
                        reference.LoadAsync();
                        break;
                    case ObjectLoadingStatus.Completed:
                        Texture2D texture = reference.Result;
                        // применить к материалу/UI
                        skin.ValueRW.Applied = true;
                        break;
                    case ObjectLoadingStatus.Error:
                        Debug.LogError("[L090] Не удалось загрузить скин");
                        skin.ValueRW.Applied = true;
                        break;
                }
            }
        }
    }
    // Authoring: public WeakObjectReference<Texture2D> texture; — в инспекторе обычное поле-ссылка.
}
