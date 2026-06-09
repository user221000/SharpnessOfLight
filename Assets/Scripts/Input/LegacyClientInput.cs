using UnityEngine;

namespace SharpnessOfLight.Client.Input
{
    public sealed class LegacyClientInput : IClientInput
    {
#if ENABLE_LEGACY_INPUT_MANAGER
        public bool WasPrimaryAbilityPressed => UnityEngine.Input.GetKeyDown(KeyCode.Q);
        public bool WasBasicAttackPressed => UnityEngine.Input.GetKeyDown(KeyCode.A);
        public bool WasResetPressed => UnityEngine.Input.GetKeyDown(KeyCode.R);
        public bool WasNextTurnPressed => UnityEngine.Input.GetKeyDown(KeyCode.T);
        public float ZoomDelta => UnityEngine.Input.mouseScrollDelta.y;

        public bool TryGetMoveScreenPosition(out Vector2 screenPosition)
        {
            screenPosition = UnityEngine.Input.mousePosition;
            return UnityEngine.Input.GetMouseButtonDown(1);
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
