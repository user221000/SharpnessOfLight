using UnityEngine;

namespace SharpnessOfLight.Client.Input
{
    public interface IClientInput
    {
        bool WasPrimaryAbilityPressed { get; }
        bool WasBasicAttackPressed { get; }
        bool WasResetPressed { get; }
        bool WasNextTurnPressed { get; }
        float ZoomDelta { get; }
        bool TryGetMoveScreenPosition(out Vector2 screenPosition);
    }
}
