using UnityEngine;

namespace FPS
{
    /// <summary>
    /// Rigidbody-free pushable object with a simple "arcade" feel:
    /// it slides at a speed derived from the player's, stops quickly
    /// with friction, and is kept out of walls with depenetration.
    /// Needs a Box, Sphere, Capsule or convex Mesh collider (no Rigidbody).
    /// The player needs a PlayerPushInteractor.
    /// </summary>
    [DisallowMultipleComponent]
    public class KinematicPushable : MonoBehaviour, IPushable
    {
        [Header("Push")]
        [Tooltip("Higher = heavier = slower to push. 1 moves at the player's speed.")]
        [SerializeField, Min(0.1f)] private float _weight = 1f;
        [SerializeField, Min(0f)] private float _maxSpeed = 8f;
        [SerializeField, Min(0f)] private float _pushAcceleration = 30f;
        [SerializeField, Min(0f)] private float _minPlayerSpeed = 0.5f;
        [SerializeField] private bool _ignoreFromAbove = true;

        [Header("Slide")]
        [Tooltip("How fast it stops after the player lets go (units/s²). High = snappy, low = slippery.")]
        [SerializeField, Min(0f)] private float _friction = 20f;
        [Tooltip("0 = stops dead against walls, 1 = bounces back at full speed.")]
        [SerializeField, Range(0f, 1f)] private float _bounciness = 0.2f;

        [Header("Gravity")]
        [SerializeField] private bool _useGravity = true;
        [SerializeField, Min(0f)] private float _gravity = 25f;
        [SerializeField, Range(0f, 1f)] private float _groundNormalY = 0.7f;

        [Header("Collision")]
        [SerializeField] private LayerMask _collisionLayers = default;
        [SerializeField, Range(1, 8)] private int _depenetrationIterations = 3;

        private const int MaxOverlaps = 16;

        private readonly Collider[] _overlaps = new Collider[MaxOverlaps];

        private Collider _collider;
        private Vector3 _velocity;
        private bool _pushedThisFrame;
        private bool _isGrounded;

        public bool IgnoreFromAbove => _ignoreFromAbove;
        public Vector3 Velocity => _velocity;

        private void Awake()
        {
            _collider = GetComponent<Collider>();

            if (_collider == null)
            {
                Debug.LogError($"{nameof(KinematicPushable)} needs a Collider.", this);
                enabled = false;
            }
        }

        public void Push(Vector3 pushDirection, float playerSpeed, Vector3 contactPoint)
        {
            if (playerSpeed < _minPlayerSpeed)
            {
                return;
            }

            pushDirection.y = 0f;

            if (pushDirection.sqrMagnitude < 0.0001f)
            {
                return;
            }

            pushDirection.Normalize();

            float targetSpeed = Mathf.Min(playerSpeed / _weight, _maxSpeed);
            Vector3 targetVelocity = pushDirection * targetSpeed;

            Vector3 horizontal = new Vector3(_velocity.x, 0f, _velocity.z);

            horizontal = Vector3.MoveTowards(
                horizontal,
                targetVelocity,
                _pushAcceleration * Time.deltaTime
            );

            _velocity.x = horizontal.x;
            _velocity.z = horizontal.z;

            _pushedThisFrame = true;
        }

        private void Update()
        {
            float deltaTime = Time.deltaTime;

            ApplyFriction(deltaTime);
            ApplyGravity(deltaTime);
            Move(deltaTime);

            _pushedThisFrame = false;
        }

        private void ApplyFriction(float deltaTime)
        {
            if (_pushedThisFrame)
            {
                return;
            }

            // Without gravity there is no "ground", so always slow down.
            if (_useGravity && !_isGrounded)
            {
                return;
            }

            Vector3 horizontal = new Vector3(_velocity.x, 0f, _velocity.z);

            horizontal = Vector3.MoveTowards(
                horizontal,
                Vector3.zero,
                _friction * deltaTime
            );

            _velocity.x = horizontal.x;
            _velocity.z = horizontal.z;
        }

        private void ApplyGravity(float deltaTime)
        {
            if (!_useGravity)
            {
                _velocity.y = 0f;
                return;
            }

            if (_isGrounded && _velocity.y < 0f)
            {
                _velocity.y = 0f;
            }

            _velocity.y -= _gravity * deltaTime;
        }

        private void Move(float deltaTime)
        {
            _isGrounded = false;

            if (_velocity.sqrMagnitude < 0.0001f)
            {
                _velocity = Vector3.zero;

                if (!_useGravity)
                {
                    return;
                }
            }

            Vector3 step = _velocity * deltaTime;

            // Substep so fast objects can't skip through thin colliders.
            Vector3 extents = _collider.bounds.extents;
            float smallestExtent = Mathf.Max(0.05f, Mathf.Min(extents.x, Mathf.Min(extents.y, extents.z)));
            int substeps = Mathf.Clamp(Mathf.CeilToInt(step.magnitude / (smallestExtent * 0.5f)), 1, 10);

            for (int i = 0; i < substeps; i++)
            {
                transform.position += step / substeps;
                Depenetrate();
            }
        }

        private void Depenetrate()
        {
            for (int iteration = 0; iteration < _depenetrationIterations; iteration++)
            {
                Physics.SyncTransforms();

                Bounds bounds = _collider.bounds;

                int count = Physics.OverlapBoxNonAlloc(
                    bounds.center,
                    bounds.extents,
                    _overlaps,
                    Quaternion.identity,
                    _collisionLayers,
                    QueryTriggerInteraction.Ignore
                );

                bool movedThisPass = false;

                for (int i = 0; i < count; i++)
                {
                    Collider other = _overlaps[i];

                    // Skip ourselves and the player (the CharacterController already blocks the player).
                    if (other == _collider || other.GetComponent<CharacterController>() != null)
                    {
                        continue;
                    }

                    bool overlapping = Physics.ComputePenetration(
                        _collider,
                        transform.position,
                        transform.rotation,
                        other,
                        other.transform.position,
                        other.transform.rotation,
                        out Vector3 direction,
                        out float distance
                    );

                    if (!overlapping)
                    {
                        continue;
                    }

                    transform.position += direction * distance;
                    movedThisPass = true;

                    if (direction.y >= _groundNormalY)
                    {
                        _isGrounded = true;
                    }

                    ReflectVelocity(direction);
                }

                if (!movedThisPass)
                {
                    break;
                }
            }
        }

        private void ReflectVelocity(Vector3 normal)
        {
            float intoSurface = Vector3.Dot(_velocity, normal);

            if (intoSurface >= 0f)
            {
                return;
            }

            // Floors/ceilings just stop vertical motion; walls can bounce.
            bool isWall = Mathf.Abs(normal.y) < 0.5f;
            float bounce = isWall ? _bounciness : 0f;

            _velocity -= normal * intoSurface * (1f + bounce);
        }
    }
}