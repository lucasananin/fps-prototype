using UnityEngine;

namespace FPS
{
    /// <summary>
    /// Put this on any object you want the player to be able to push.
    /// Requires a non-kinematic Rigidbody and a Collider.
    /// The player needs a PlayerPushInteractor to actually push it.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class RigidbodyPushable : MonoBehaviour, IPushable
    {
        [Header("Push")]
        [SerializeField, Min(0f)] private float _pushForce = 150f;
        [Tooltip("Heavier rigidbodies already accelerate slower. Raise this to make mass matter even more.")]
        [SerializeField, Min(0f)] private float _massResistance = 1f;
        [Tooltip("Object can never be pushed faster than the player's speed times this.")]
        [SerializeField, Min(0f)] private float _maxSpeedRatio = 1f;
        [SerializeField, Min(0f)] private float _minPlayerSpeed = 0.5f;

        [Header("Behaviour")]
        [Tooltip("If true the object can spin/tip when pushed off-center. If false it is pushed from its center of mass.")]
        [SerializeField] private bool _applyAtContactPoint = true;
        [Tooltip("Ignore hits where the player is standing on top of the object.")]
        [SerializeField] private bool _ignoreFromAbove = true;
        [Tooltip("Flatten the push direction so the player can't launch it upwards.")]
        [SerializeField] private bool _horizontalOnly = true;

        private Rigidbody _rigidbody;

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody>();
        }

        /// <param name="pushDirection">Direction the player is moving into the object.</param>
        /// <param name="playerSpeed">Player's speed along pushDirection.</param>
        /// <param name="contactPoint">World point of contact.</param>
        public void Push(Vector3 pushDirection, float playerSpeed, Vector3 contactPoint)
        {
            if (_rigidbody.isKinematic || playerSpeed < _minPlayerSpeed)
            {
                return;
            }

            if (_horizontalOnly)
            {
                pushDirection.y = 0f;
            }

            if (pushDirection.sqrMagnitude < 0.0001f)
            {
                return;
            }

            pushDirection.Normalize();

            // Don't accelerate past what the player is doing.
            float currentSpeed = Vector3.Dot(GetVelocity(), pushDirection);
            float maxSpeed = playerSpeed * _maxSpeedRatio;

            if (currentSpeed >= maxSpeed)
            {
                return;
            }

            // Impulse scaled by deltaTime keeps this frame-rate independent,
            // since this is called from Update and not FixedUpdate.
            // Impulse is divided by mass by Unity already; massResistance only adds extra on top.
            float extraResistance = 1f + Mathf.Max(0f, _rigidbody.mass - 1f) * _massResistance * 0.1f;
            Vector3 impulse = pushDirection * (_pushForce * Time.deltaTime / extraResistance);

            if (_applyAtContactPoint)
            {
                _rigidbody.AddForceAtPosition(impulse, contactPoint, ForceMode.Impulse);
            }
            else
            {
                _rigidbody.AddForce(impulse, ForceMode.Impulse);
            }
        }

        public bool IgnoreFromAbove => _ignoreFromAbove;

        private Vector3 GetVelocity()
        {
#if UNITY_6000_0_OR_NEWER
            return _rigidbody.linearVelocity;
#else
            return _rigidbody.velocity;
#endif
        }
    }
}
