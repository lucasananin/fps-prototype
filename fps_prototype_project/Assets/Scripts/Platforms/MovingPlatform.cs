using UnityEngine;

namespace FPS
{
    /// <summary>
    /// A platform that travels between waypoints and carries the player.
    /// Use it for moving platforms (Loop / PingPong) and elevators (ActivateOnRide).
    /// Moves by changing its transform, so it needs no Rigidbody.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public class MovingPlatform : MonoBehaviour, IPlayerCarrier
    {
        public enum PlatformMode
        {
            /// <summary>Visits every point in order, then returns to the first and repeats.</summary>
            Loop,
            /// <summary>Goes to the last point, then back along the same path.</summary>
            PingPong,
            /// <summary>Elevator: moves to the next point when the player stands on it, then waits there.</summary>
            ActivateOnRide
        }

        [Header("Path")]
        [SerializeField] private PlatformMode _mode = PlatformMode.PingPong;
        [Tooltip("Points to visit as world-space offsets from the starting position. The start position is point 0 automatically.")]
        [SerializeField] private Vector3[] _waypointOffsets = { new Vector3(0f, 5f, 0f) };

        [Header("Motion")]
        [Tooltip("Average speed. With Ease In Out the peak speed is 1.5x this.")]
        [SerializeField, Min(0.01f)] private float _speed = 3f;
        [SerializeField] private bool _easeInOut = true;
        [Tooltip("Pause at each point. For ActivateOnRide it is the delay between stepping on and departing.")]
        [SerializeField, Min(0f)] private float _waitTime = 1f;

        private Vector3[] _points;
        private Vector3 _velocity;
        private Vector3 _from;
        private Vector3 _to;

        private float _segmentTime;
        private float _segmentDuration;
        private float _waitTimer;

        private int _currentIndex;
        private int _targetIndex;
        private int _direction = 1;
        private int _lastRiderFrame = -10;

        private bool _isTravelling;
        private bool _requireRiderExit;

        public bool HasRider => Time.frameCount - _lastRiderFrame <= 1;

        private void Awake()
        {
            _points = BuildPoints();

            if (_points.Length < 2)
            {
                Debug.LogWarning($"{nameof(MovingPlatform)} needs at least one waypoint offset.", this);
                enabled = false;
            }
        }

        private void Update()
        {
            float deltaTime = Time.deltaTime;
            Vector3 previousPosition = transform.position;

            Tick(deltaTime);

            // The rider applies velocity * deltaTime in the same frame, which equals exactly how far we moved.
            _velocity = deltaTime > 0f
                ? (transform.position - previousPosition) / deltaTime
                : Vector3.zero;
        }

        public Vector3 GetVelocity(Vector3 worldPoint)
        {
            return _velocity;
        }

        public void NotifyRider()
        {
            _lastRiderFrame = Time.frameCount;
        }

        private void Tick(float deltaTime)
        {
            if (!_isTravelling)
            {
                if (!ShouldDepart(deltaTime))
                {
                    return;
                }

                BeginSegment();
            }

            _segmentTime += deltaTime;

            float t = _segmentDuration > 0f
                ? Mathf.Clamp01(_segmentTime / _segmentDuration)
                : 1f;

            float eased = _easeInOut ? Mathf.SmoothStep(0f, 1f, t) : t;

            transform.position = Vector3.Lerp(_from, _to, eased);

            if (t >= 1f)
            {
                Arrive();
            }
        }

        private bool ShouldDepart(float deltaTime)
        {
            if (_mode != PlatformMode.ActivateOnRide)
            {
                _waitTimer -= deltaTime;
                return _waitTimer <= 0f;
            }

            if (!HasRider)
            {
                // Player stepped off (or never boarded): reset the boarding delay.
                _requireRiderExit = false;
                _waitTimer = _waitTime;
                return false;
            }

            // Just arrived with the player still on board: they must step off and on again.
            if (_requireRiderExit)
            {
                return false;
            }

            _waitTimer -= deltaTime;
            return _waitTimer <= 0f;
        }

        private void BeginSegment()
        {
            int target;

            if (_mode == PlatformMode.Loop)
            {
                target = (_currentIndex + 1) % _points.Length;
            }
            else
            {
                int next = _currentIndex + _direction;

                if (next < 0 || next >= _points.Length)
                {
                    _direction = -_direction;
                }

                target = _currentIndex + _direction;
            }

            _from = transform.position;
            _to = _points[target];
            _targetIndex = target;

            _segmentTime = 0f;
            _segmentDuration = Vector3.Distance(_from, _to) / _speed;
            _isTravelling = true;
        }

        private void Arrive()
        {
            transform.position = _to;

            _currentIndex = _targetIndex;
            _isTravelling = false;
            _waitTimer = _waitTime;

            if (_mode == PlatformMode.ActivateOnRide)
            {
                _requireRiderExit = true;
            }
        }

        private Vector3[] BuildPoints()
        {
            int offsetCount = _waypointOffsets != null ? _waypointOffsets.Length : 0;
            Vector3[] points = new Vector3[offsetCount + 1];
            Vector3 origin = transform.position;

            points[0] = origin;

            for (int i = 0; i < offsetCount; i++)
            {
                points[i + 1] = origin + _waypointOffsets[i];
            }

            return points;
        }

        private void OnDrawGizmosSelected()
        {
            Vector3[] points = Application.isPlaying && _points != null
                ? _points
                : BuildPoints();

            Gizmos.color = Color.cyan;

            for (int i = 0; i < points.Length; i++)
            {
                Gizmos.DrawWireSphere(points[i], 0.25f);

                if (i > 0)
                {
                    Gizmos.DrawLine(points[i - 1], points[i]);
                }
            }

            if (_mode == PlatformMode.Loop && points.Length > 2)
            {
                Gizmos.DrawLine(points[points.Length - 1], points[0]);
            }
        }
    }
}
