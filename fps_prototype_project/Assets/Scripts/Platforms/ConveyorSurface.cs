using UnityEngine;

namespace FPS
{
    /// <summary>
    /// A surface that slides the player along a direction while they stand on it:
    /// conveyor belts, escalators, travelators. The object itself doesn't move.
    /// For an escalator, put this on a ramp collider and tilt the direction to match the slope.
    /// </summary>
    public class ConveyorSurface : MonoBehaviour, IPlayerCarrier
    {
        [Header("Conveyor")]
        [Tooltip("Direction in this object's local space. Flat belt: (0,0,1). Escalator: along the slope, e.g. (0, 0.5, 0.87) for 30 degrees.")]
        [SerializeField] private Vector3 _localDirection = Vector3.forward;
        [Tooltip("Units per second. Negative reverses the direction.")]
        [SerializeField] private float _speed = 2f;
        [SerializeField] private bool _isActive = true;

        public bool IsActive
        {
            get => _isActive;
            set => _isActive = value;
        }

        public void Reverse()
        {
            _speed = -_speed;
        }

        public Vector3 GetVelocity(Vector3 worldPoint)
        {
            if (!_isActive || _localDirection.sqrMagnitude < 0.0001f)
            {
                return Vector3.zero;
            }

            return transform.TransformDirection(_localDirection).normalized * _speed;
        }

        public void NotifyRider()
        {
        }

        private void OnDrawGizmosSelected()
        {
            if (_localDirection.sqrMagnitude < 0.0001f)
            {
                return;
            }

            Vector3 start = transform.position;
            Vector3 direction = transform.TransformDirection(_localDirection).normalized * Mathf.Sign(_speed == 0f ? 1f : _speed);

            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(start, start + direction * 1.5f);
            Gizmos.DrawWireSphere(start + direction * 1.5f, 0.15f);
        }
    }
}
