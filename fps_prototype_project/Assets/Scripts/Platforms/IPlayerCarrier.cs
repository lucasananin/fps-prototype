using UnityEngine;

namespace FPS
{
    /// <summary>
    /// Anything that can carry the player: moving platforms, elevators,
    /// conveyor belts, escalators... PlayerPlatformRider reads this.
    /// </summary>
    public interface IPlayerCarrier
    {
        /// <summary>Velocity (units/second) this carrier gives to something standing at worldPoint.</summary>
        Vector3 GetVelocity(Vector3 worldPoint);

        /// <summary>Called every frame the player is standing on this carrier.</summary>
        void NotifyRider();
    }
}
