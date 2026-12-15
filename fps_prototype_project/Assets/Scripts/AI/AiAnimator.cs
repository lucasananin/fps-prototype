using Pathfinding;
using UnityEngine;

namespace FPS
{
    public class AiAnimator : MonoBehaviour
    {
        [SerializeField] private float _movementDampTime = 0f;
        [SerializeField] private float _walkAnimSpeed = 1f; // world speed your walk clip naturally matches (m/s)

        private IAstarAI _aiPath;
        private Animator _anim;

        private static readonly int MOVE_X_HASH = Animator.StringToHash("MoveX");
        private static readonly int MOVE_Y_HASH = Animator.StringToHash("MoveY");
        private static readonly int SPEED_MULTIPLIER_HASH = Animator.StringToHash("SpeedMultiplier");

        void Awake()
        {
            _aiPath = GetComponent<IAstarAI>();
            _anim = GetComponent<Animator>();
        }

        void LateUpdate()
        {
            Vector3 worldVelocity = _aiPath.canMove ? _aiPath.velocity : Vector3.zero;

            // Convert to the character's local space so "forward" always means
            // the direction the character is facing, no matter where it's heading.
            Vector3 localVelocity = transform.InverseTransformDirection(worldVelocity);

            float moveX = localVelocity.x; // right (+) / left (-)
            float moveY = localVelocity.z; // forward (+) / backward (-)

            // Controls the blend tree (Idle / Walk / Run in all four directions).
            _anim.SetFloat(MOVE_X_HASH, moveX, _movementDampTime, Time.deltaTime);
            _anim.SetFloat(MOVE_Y_HASH, moveY, _movementDampTime, Time.deltaTime);

            // Controls animation playback speed.
            float currentSpeed = worldVelocity.magnitude;
            float multiplier = currentSpeed > 0.01f ? currentSpeed / _walkAnimSpeed : 1f;
            _anim.SetFloat(SPEED_MULTIPLIER_HASH, multiplier, _movementDampTime, Time.deltaTime);
        }
    }
}