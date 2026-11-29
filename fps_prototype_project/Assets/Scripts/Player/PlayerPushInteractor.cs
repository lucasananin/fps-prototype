using UnityEngine;

namespace FPS
{
    /// <summary>
    /// Attach to the same GameObject as PlayerMovement / CharacterController.
    /// CharacterController doesn't push rigidbodies by itself, so this forwards
    /// the player's movement to any IPushable (PushableObject or ArcadePushable) it bumps into.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(PlayerMovement))]
    public class PlayerPushInteractor : MonoBehaviour
    {
        private PlayerMovement _movement;

        private void Awake()
        {
            _movement = GetComponent<PlayerMovement>();
        }

        // Called by Unity while CharacterController.Move() runs.
        private void OnControllerColliderHit(ControllerColliderHit hit)
        {
            IPushable pushable = hit.collider.GetComponentInParent<IPushable>();

            if (pushable == null)
            {
                return;
            }

            // Player is standing on / landing on top of it.
            if (pushable.IgnoreFromAbove && hit.moveDirection.y < -0.3f)
            {
                return;
            }

            // Use the player's intended velocity: controller.velocity drops to ~0
            // when the object blocks the player, which would stop the push.
            Vector3 playerVelocity = _movement.Velocity;
            playerVelocity.y = 0f;

            Vector3 pushDirection = hit.moveDirection;
            pushDirection.y = 0f;

            if (pushDirection.sqrMagnitude < 0.0001f)
            {
                return;
            }

            pushDirection.Normalize();

            float speedIntoObject = Vector3.Dot(playerVelocity, pushDirection);

            if (speedIntoObject <= 0f)
            {
                return;
            }

            pushable.Push(pushDirection, speedIntoObject, hit.point);
        }
    }
}
