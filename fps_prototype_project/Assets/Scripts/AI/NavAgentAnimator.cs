using UnityEngine;
using UnityEngine.AI;

namespace FPS
{
    public class NavAgentAnimator : MonoBehaviour
    {
        [SerializeField] Animator animator;
        [SerializeField] float dampTime = 0.1f;

        NavMeshAgent agent;
        static readonly int SpeedHash = Animator.StringToHash("SpeedMagnitude");

        void Awake() => agent = GetComponent<NavMeshAgent>();

        void Update()
        {
            float speed = agent.velocity.magnitude;
            animator.SetFloat(SpeedHash, speed, dampTime, Time.deltaTime);
        }
    }
}
