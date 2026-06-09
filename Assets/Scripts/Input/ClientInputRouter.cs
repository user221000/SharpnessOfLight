using UnityEngine;

namespace SharpnessOfLight.Client.Input
{
    public class ClientInputRouter : MonoBehaviour
    {
        private IClientInput _input = new NullClientInput();

        public bool WasPrimaryAbilityPressed => _input.WasPrimaryAbilityPressed;
        public bool WasBasicAttackPressed => _input.WasBasicAttackPressed;
        public bool WasResetPressed => _input.WasResetPressed;
        public bool WasNextTurnPressed => _input.WasNextTurnPressed;
        public float ZoomDelta => _input.ZoomDelta;

        private void Awake()
        {
#if ENABLE_INPUT_SYSTEM
            _input = new InputSystemClientInput();
#elif ENABLE_LEGACY_INPUT_MANAGER
            _input = new LegacyClientInput();
#else
            _input = new NullClientInput();
#endif
        }

        public bool TryGetMoveScreenPosition(out Vector2 screenPosition)
        {
            return _input.TryGetMoveScreenPosition(out screenPosition);
        }
    }
}
