// Урок 115. Данные из JSON (моддинг, баланс) → blob.
// Дизайнеры/моддеры правят JSON; игра читает его ОДИН раз (при запуске или в бейкере) и строит blob,
// который Burst-системы используют дальше. JSON — managed (строки, GC), blob — быстрый и неизменяемый.
// В бейкере JSON-файл регистрируй через DependsOn(textAsset), чтобы правка файла перезапекала данные.

using System;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace GasStation.Lessons.L115
{
    [Serializable]
    public class WeaponJson
    {
        public string name;
        public float damage;
        public float fireRate;
    }

    [Serializable]
    public class WeaponListJson
    {
        public WeaponJson[] weapons;
    }

    public struct WeaponBlob
    {
        public FixedString32Bytes Name;
        public float Damage;
        public float FireRate;
    }

    public struct WeaponTable
    {
        public BlobArray<WeaponBlob> Weapons;
    }

    public static class WeaponTableBuilder
    {
        public static BlobAssetReference<WeaponTable> FromJson(string json)
        {
            var list = JsonUtility.FromJson<WeaponListJson>(json);
            var builder = new BlobBuilder(Allocator.Temp);
            ref var root = ref builder.ConstructRoot<WeaponTable>();
            var arr = builder.Allocate(ref root.Weapons, list.weapons.Length);
            for (int i = 0; i < arr.Length; i++)
            {
                var w = list.weapons[i];
                arr[i] = new WeaponBlob
                {
                    Name = new FixedString32Bytes(w.name), // обрежется, если длиннее 29 байт — валидируй
                    Damage = Mathf.Max(0f, w.damage),       // валидация данных моддера
                    FireRate = Mathf.Clamp(w.fireRate, 0.1f, 50f)
                };
            }
            var result = builder.CreateBlobAssetReference<WeaponTable>(Allocator.Persistent);
            builder.Dispose();
            return result;
        }
    }
    // Моддинг в билде: читать JSON из Application.persistentDataPath при старте, собрать blob, положить в синглтон.
    // Не забыть Dispose blob'а при выходе (созданный вне бейкера blob никто не освободит за тебя).
}
