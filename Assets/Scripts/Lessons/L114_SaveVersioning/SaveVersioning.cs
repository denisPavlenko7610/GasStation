// Урок 114. Сохранения: стабильные id и версии.
// Дополняет урок 091 кодом. SaveId задаётся в бейкере из GUID объекта сцены → одинаков между запусками.
// DTO содержит версию; при загрузке старые версии мигрируются до текущей по шагам.

using System;
using System.Collections.Generic;
using Unity.Entities;
using UnityEngine;

namespace GasStation.Lessons.L114
{
    public struct SaveId : IComponentData
    {
        public Unity.Entities.Hash128 Value;
    }

    [Serializable]
    public class SaveFile
    {
        public int version = 2;
        public List<SavedObject> objects = new();
    }

    [Serializable]
    public class SavedObject
    {
        public string id;          // SaveId как строка
        public float health;
        public float[] position;   // v2: раньше хранилась только x,z
    }

    public static class SaveMigrations
    {
        public const int Current = 2;

        public static SaveFile Load(string json)
        {
            var file = JsonUtility.FromJson<SaveFile>(json);
            if (file.version < 2)
                MigrateV1ToV2(file);
            file.version = Current;
            return file;
        }

        private static void MigrateV1ToV2(SaveFile file)
        {
            foreach (var o in file.objects)
                if (o.position != null && o.position.Length == 2)
                    o.position = new[] { o.position[0], 0f, o.position[1] }; // добавили высоту
        }
    }
    // Бейкер: AddComponent(entity, new SaveId { Value = new Unity.Entities.Hash128(GlobalObjectId.GetGlobalObjectIdSlow(authoring).ToString()) })
    // — упрощённо; главное, чтобы id не менялся между запусками и сборками.
}
