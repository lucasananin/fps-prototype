using UnityEngine;
using UnityEngine.AI;

namespace FPS
{
    public class AiRotator : MonoBehaviour
    {
        [SerializeField] NavMeshAgent _navAgent = null;
        [SerializeField] private float _smoothness = 15f;

        [Header("// MOVEMENT ROTATION")]
        [SerializeField] float _minSpeed = 0.1f;

        private void Awake()
        {
            _navAgent.updateRotation = false;
        }

        private void Update()
        {
            RotateToMovement();
        }

        public void RotateToMovement()
        {
            var _movementDirection = _navAgent.desiredVelocity;
            _movementDirection.y = 0f;

            if (_movementDirection.sqrMagnitude < _minSpeed * _minSpeed) return;

            RotateTo(_movementDirection);
        }

        public void RotateTo(Vector3 _direction)
        {
            if (_direction.sqrMagnitude < 0.0001f) return;

            Quaternion _targetRotation = Quaternion.LookRotation(_direction, Vector3.up);
            float t = 1f - Mathf.Exp(-_smoothness * Time.deltaTime);
            transform.rotation = Quaternion.Slerp(transform.rotation, _targetRotation, t);
        }
    }
}
