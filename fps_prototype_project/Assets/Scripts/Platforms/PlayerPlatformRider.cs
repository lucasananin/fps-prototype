using UnityEngine;

namespace FPS
{
    /// <summary>
    /// Attach to the player (next to PlayerMovement). Finds the IPlayerCarrier
    /// under the player's feet and moves the CharacterController along with it.
    /// Runs before PlayerMovement so the carry is applied first each frame.
    /// </summary>
    [DefaultExecutionOrder(-50)]
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(PlayerMovement))]
    public class PlayerPlatformRider : MonoBehaviour
    {
        [Header("Detection")]
        [Tooltip("Layers that can carry the player. Don't include the player's own layer.")]
        [SerializeField] private LayerMask _carrierLayers = ~0;
        [SerializeField, Min(0.01f)] private float _probeDistance = 0.35f;
        [SerializeField, Range(0.5f, 1f)] private float _probeRadius = 0.9f;

        private CharacterController _controller;
        private PlayerMovement _movement;
        private IPlayerCarrier _carrier;

        public bool IsOnCarrier => _carrier != null;

        /// <summary>Velocity the player got from the carrier this frame (useful for keeping momentum when jumping off).</summary>
        public Vector3 CarrierVelocity { get; private set; }

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            _movement = GetComponent<PlayerMovement>();
        }

        private void Update()
        {
            // Platforms moved earlier this frame (execution order -100) by changing their
            // transforms; sync so the CharacterController collides with their new positions.
            Physics.SyncTransforms();

            if (_carrier == null)
            {
                CarrierVelocity = Vector3.zero;
                return;
            }

            Vector3 velocity = _carrier.GetVelocity(transform.position);
            CarrierVelocity = velocity;

            if (velocity.sqrMagnitude > 0.000001f)
            {
                _controller.Move(velocity * Time.deltaTime);
            }
        }

        private void LateUpdate()
        {
            // Only carry the player while PlayerMovement considers them grounded,
            // so jumping off a platform immediately lets go.
            _carrier = _movement.IsGrounded ? FindCarrier() : null;
            _carrier?.NotifyRider();
        }

        private IPlayerCarrier FindCarrier()
        {
            Bounds bounds = _controller.bounds;

            float radius = Mathf.Max(bounds.extents.x, bounds.extents.z);
            float probeRadius = radius * _probeRadius;

            Vector3 origin = new Vector3(
                bounds.center.x,
                bounds.min.y + radius + _controller.skinWidth,
                bounds.center.z
            );

            bool found = Physics.SphereCast(
                origin,
                probeRadius,
                Vector3.down,
                out RaycastHit hit,
                _probeDistance + _controller.skinWidth,
                _carrierLayers,
                QueryTriggerInteraction.Ignore
            );

            return found ? hit.collider.GetComponentInParent<IPlayerCarrier>() : null;
        }
    }
}
