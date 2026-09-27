// Урок 062. Смена меша и материала в рантайме.
// MaterialMeshInfo хранит ID меша/материала. Два способа получить ID:
//  1) индексы в RenderMeshArray подсцены (FromRenderMeshArrayIndices) — если нужные ассеты уже есть в массиве;
//  2) зарегистрировать ассет в EntitiesGraphicsSystem (RegisterMesh/RegisterMaterial) — любой ассет в рантайме.
// Смена MaterialMeshInfo — просто запись значения, без структурных изменений: дёшево, можно в Burst.
// Регистрация — managed-вызов (SystemBase, один раз), результат (BatchMeshID) можно хранить в компоненте.

using Unity.Entities;
using Unity.Rendering;
using UnityEngine;

namespace GasStation.Lessons.L062
{
    public struct DamageVisual : IComponentData
    {
        public float Health;
        public bool Broken;
    }

    // Хранит зарегистрированные ID «сломанного» вида. Заполняется один раз.
    public struct BrokenLook : IComponentData
    {
        public UnityObjectRef<Mesh> Mesh;
        public UnityObjectRef<Material> Material;
        public MaterialMeshInfo Registered;
        public bool IsRegistered;
    }

    public partial class BrokenLookSystem : SystemBase
    {
        protected override void OnCreate() => RequireForUpdate<BrokenLook>();

        protected override void OnUpdate()
        {
            var look = SystemAPI.GetSingletonRW<BrokenLook>();
            if (!look.ValueRO.IsRegistered)
            {
                var graphics = World.GetExistingSystemManaged<EntitiesGraphicsSystem>();
                look.ValueRW.Registered = new MaterialMeshInfo(
                    graphics.RegisterMaterial(look.ValueRO.Material.Value),
                    graphics.RegisterMesh(look.ValueRO.Mesh.Value));
                look.ValueRW.IsRegistered = true;
            }

            var broken = look.ValueRO.Registered;
            foreach (var (damage, meshInfo) in SystemAPI.Query<RefRW<DamageVisual>, RefRW<MaterialMeshInfo>>())
            {
                if (damage.ValueRO.Broken || damage.ValueRO.Health > 0f)
                    continue;
                damage.ValueRW.Broken = true;
                meshInfo.ValueRW = broken; // сменили вид одной записью
            }
        }
    }
    // Не забудь: RegisterMesh/Material держат ссылку — в долгой игре с динамическими ассетами вызывай Unregister*.
}
