using Pathfinding;
using UnityEngine;

namespace FPS
{
    public class AiAnimator : MonoBehaviour
    {
        [SerializeField] private float _movementDampTime = 0f;

        private IAstarAI _aiPath;
        private Animator _anim;

        private readonly int SPEED_HASH = Animator.StringToHash("SpeedMagnitude");
        private readonly int SPEED_MULTIPLIER_HASH = Animator.StringToHash("SpeedMultiplier");

        void Awake()
        {
            _aiPath = GetComponent<IAstarAI>();
            _anim = GetComponent<Animator>();
        }

        void LateUpdate()
        {
            float currentSpeed = _aiPath.velocity.magnitude;
            float walkAnimSpeed = 1f; // the world speed your walk clip naturally matches (m/s)

            // Controls Idle / Walk / Run transitions.
            _anim.SetFloat(SPEED_HASH, currentSpeed, _movementDampTime, Time.deltaTime);

            // Controls animation playback speed.
            float multiplier = currentSpeed > 0.01f ? currentSpeed / walkAnimSpeed : 1f;
            _anim.SetFloat(SPEED_MULTIPLIER_HASH, multiplier, _movementDampTime, Time.deltaTime);
        }
    }
}
