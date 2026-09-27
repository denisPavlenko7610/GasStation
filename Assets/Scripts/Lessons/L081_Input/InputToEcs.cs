// Урок 081. Ввод (Input System) → компонент.
// Input System — managed API, из Burst недоступен. Читаем в SystemBase в начале кадра и пишем
// в компонент-синглтон; остальные системы (Burst, jobs) читают уже компонент. Так в этой игре PlayerInputSystem.
// «Нажатие за кадр» (WasPressedThisFrame) при фиксированном шаге может потеряться или сработать дважды —
// для FixedStep копи флаг до первого фиксированного шага (частый баг).

using Unity.Entities;
using Unity.Mathematics;
using UnityEngine.InputSystem;

namespace GasStation.Lessons.L081
{
    public struct PlayerInput : IComponentData
    {
        public float2 Move;
        public bool Jump;      // удерживается
        public bool JumpDown;  // нажато в этом кадре
    }

    [UpdateInGroup(typeof(InitializationSystemGroup))]
    public partial class ReadInputSystem : SystemBase
    {
        protected override void OnCreate() => RequireForUpdate<PlayerInput>();

        protected override void OnUpdate()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null)
                return;

            float2 move = new float2(
                (keyboard.dKey.isPressed ? 1 : 0) - (keyboard.aKey.isPressed ? 1 : 0),
                (keyboard.wKey.isPressed ? 1 : 0) - (keyboard.sKey.isPressed ? 1 : 0));

            SystemAPI.SetSingleton(new PlayerInput
            {
                Move = math.normalizesafe(move),
                Jump = keyboard.spaceKey.isPressed,
                JumpDown = keyboard.spaceKey.wasPressedThisFrame
            });
        }
    }
    // Лучше — InputActionAsset (как PlayerInputAction в игре): ребинды, геймпад, мышь без переписывания систем.
}
