using UnityEngine;

namespace SharpnessOfLight.Client.Input
{
    public sealed class NullClientInput : IClientInput
    {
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
    }
}
