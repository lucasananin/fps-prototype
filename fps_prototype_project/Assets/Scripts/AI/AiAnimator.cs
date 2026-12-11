using Pathfinding;
using UnityEngine;

namespace FPS
{
    public class AiAnimator : MonoBehaviour
    {
        [SerializeField] private float dampTime = 0.15f;

        private IAstarAI ai;
        private Animator anim;
        private readonly string speedParam = "SpeedMagnitude";
        private int speedHash;

        void Awake()
        {
            ai = GetComponent<IAstarAI>();
            anim = GetComponent<Animator>();
            speedHash = Animator.StringToHash(speedParam);
        }

        void LateUpdate()
        {
            anim.SetFloat(speedHash, ai.velocity.magnitude, dampTime, Time.deltaTime);
        }
    }
}
