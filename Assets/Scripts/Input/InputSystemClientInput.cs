using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace SharpnessOfLight.Client.Input
{
    public sealed class InputSystemClientInput : IClientInput
    {
#if ENABLE_INPUT_SYSTEM
        public bool WasPrimaryAbilityPressed => Keyboard.current?.qKey.wasPressedThisFrame == true;
        public bool WasBasicAttackPressed => Keyboard.current?.aKey.wasPressedThisFrame == true;
        public bool WasResetPressed => Keyboard.current?.rKey.wasPressedThisFrame == true;
        public bool WasNextTurnPressed => Keyboard.current?.tKey.wasPressedThisFrame == true;
        public float ZoomDelta => Mouse.current?.scroll.ReadValue().y ?? 0f;

        public bool TryGetMoveScreenPosition(out Vector2 screenPosition)
        {
            screenPosition = Mouse.current?.position.ReadValue() ?? default;
            return Mouse.current?.rightButton.wasPressedThisFrame == true;
        }
#else
        public bool WasPrimaryAbilityPressed => false;
        public bool WasBasicAttackPressed => false;
        public bool WasResetPressed => false;
        public bool WasNextTurnPressed => false;
        public float ZoomDelta => 0f;

        public bool TryGetMoveScreenPosition(out Vector2 screenPosition)
        {
            screenPosition = default;
            return false;
        }
#endif
    }
}
