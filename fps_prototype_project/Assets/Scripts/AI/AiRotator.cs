using UnityEngine;
//using UnityEngine.AI;

namespace FPS
{
    public class AiRotator : MonoBehaviour
    {
        //[SerializeField] NavMeshAgent _navAgent = null;
        [SerializeField] private float _smoothness = 15f;

        //[Header("// ROTATE TOWARDS MOVEMENT")]
        //[SerializeField] float _minSpeed = 0.1f;

        //[Header("// ROTATE TOWARDS TARGET")]
        private float _angleThreshold = 2f;

        public float AngleThreshold { get => _angleThreshold; set => _angleThreshold = value; }

        //private void Awake()
        //{
        //    _navAgent.updateRotation = false;
        //}

        //public void RotateToMovement()
        //{
        //    var _movementDirection = _navAgent.desiredVelocity;
        //    _movementDirection.y = 0f;

        //    if (_movementDirection.sqrMagnitude > _minSpeed * _minSpeed)
        //    {
        //        RotateTo(_movementDirection);
        //    }
        //}

        public void RotateTo(Vector3 _direction)
        {
            if (_direction.sqrMagnitude < 0.0001f) return;

            var _targetRotation = Quaternion.LookRotation(_direction, Vector3.up);
            var t = 1f - Mathf.Exp(-_smoothness * Time.deltaTime);
            transform.rotation = Quaternion.Slerp(transform.rotation, _targetRotation, t);
        }

        public void RotateTo(Transform target)
        {
            RotateTo(GetDirectionToTarget(target));
        }

        public bool IsAligned(Transform target)
        {
            var direction = GetDirectionToTarget(target);

            if (direction.sqrMagnitude < 0.0001f) return true;

            return Vector3.Angle(transform.forward, direction) <= _angleThreshold;
        }

        private Vector3 GetDirectionToTarget(Transform target)
        {
            var direction = target.position - transform.position;
            direction.y = 0f; // flatten before any magnitude checks
            return direction;
        }
    }
}
