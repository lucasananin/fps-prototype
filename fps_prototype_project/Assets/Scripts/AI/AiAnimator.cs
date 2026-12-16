using Pathfinding;
using UnityEngine;

namespace FPS
{
    public class AiAnimator : MonoBehaviour
    {
        [SerializeField] private float _movementDampTime = 0f;
        [SerializeField] private float _walkAnimSpeed = 1f;

        [Tooltip("Time it takes for animation velocity to reach zero.")]
        [SerializeField, Min(0.01f)] private float _smoothTimeOnStop = 0.1f;

        private IAstarAI _aiPath;
        private Animator _anim;

        private Vector3 _worldVelocity;
        private Vector3 _velocitySmoothRef;

        private static readonly int MOVE_X_HASH = Animator.StringToHash("MoveX");
        private static readonly int MOVE_Y_HASH = Animator.StringToHash("MoveY");
        private static readonly int SPEED_MULTIPLIER_HASH = Animator.StringToHash("SpeedMultiplier");

        private void Awake()
        {
            _aiPath = GetComponent<IAstarAI>();
            _anim = GetComponent<Animator>();
        }

        private void LateUpdate()
        {
            if (_aiPath.canMove)
            {
                _worldVelocity = _aiPath.velocity;
                _velocitySmoothRef = Vector3.zero;
            }
            else
            {
                _worldVelocity = Vector3.SmoothDamp(
                    _worldVelocity,
                    Vector3.zero,
                    ref _velocitySmoothRef,
                    _smoothTimeOnStop
                );
            }

            Vector3 localVelocity = transform.InverseTransformDirection(_worldVelocity);

            float moveX = localVelocity.x;
            float moveY = localVelocity.z;

            _anim.SetFloat(MOVE_X_HASH, moveX, _movementDampTime, Time.deltaTime);
            _anim.SetFloat(MOVE_Y_HASH, moveY, _movementDampTime, Time.deltaTime);

            float currentSpeed = _worldVelocity.magnitude;
            float multiplier = currentSpeed > 0.01f
                ? currentSpeed / _walkAnimSpeed
                : 1f;

            _anim.SetFloat(SPEED_MULTIPLIER_HASH, multiplier, _movementDampTime, Time.deltaTime);
        }
    }
}
