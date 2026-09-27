// Урок 020. Blob assets — неизменяемые данные.
// Блоб — кусок неизменяемой памяти со своей структурой (массивы, строки, вложенность), доступный из Burst.
// Для таблиц баланса, кривых, диалогов, навигационных графов. Много сущностей ссылаются на один блоб.
// Создаётся в бейкере; AddBlobAsset дедуплицирует одинаковые блобы и сам освобождает память.
// Поля BlobArray/BlobString читаются ТОЛЬКО по ref — копия блоба невалидна.

using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace GasStation.Lessons.L020
{
    public struct LevelTable
    {
        public BlobArray<float> XpToLevel;
        public BlobString Title;
    }

    public struct LevelTableRef : IComponentData
    {
        public BlobAssetReference<LevelTable> Table;
    }

    public struct Experience : IComponentData
    {
        public float Xp;
        public int Level;
    }

    public class LevelTableAuthoring : MonoBehaviour
    {
        public float[] xpToLevel = { 100, 250, 500, 1000 };
        public string title = "Уровни";

        private class Baker : Baker<LevelTableAuthoring>
        {
            public override void Bake(LevelTableAuthoring authoring)
            {
                var builder = new BlobBuilder(Allocator.Temp);
                ref var root = ref builder.ConstructRoot<LevelTable>();
                var array = builder.Allocate(ref root.XpToLevel, authoring.xpToLevel.Length);
                for (int i = 0; i < array.Length; i++)
                    array[i] = authoring.xpToLevel[i];
                builder.AllocateString(ref root.Title, authoring.title);
                var blob = builder.CreateBlobAssetReference<LevelTable>(Allocator.Persistent);
                builder.Dispose();

                AddBlobAsset(ref blob, out _); // бейкер сам освободит и дедуплицирует
                AddComponent(GetEntity(TransformUsageFlags.None), new LevelTableRef { Table = blob });
            }
        }
    }

    [BurstCompile]
    public partial struct LevelUpSystem : ISystem
    {
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<LevelTableRef>();
            state.RequireForUpdate<Experience>();
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            ref var table = ref SystemAPI.GetSingleton<LevelTableRef>().Table.Value; // ref!
            foreach (var exp in SystemAPI.Query<RefRW<Experience>>())
            {
                int level = exp.ValueRO.Level;
                if (level < table.XpToLevel.Length && exp.ValueRO.Xp >= table.XpToLevel[level])
                    exp.ValueRW.Level = level + 1;
            }
        }
    }
}
