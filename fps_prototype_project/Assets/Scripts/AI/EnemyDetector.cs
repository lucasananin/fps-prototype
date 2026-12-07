using Unity.Behavior;
using UnityEngine;

namespace FPS
{
    public class EnemyDetector : MonoBehaviour
    {
        [SerializeField] bool _hasTarget = false;

        internal Node.Status UpdateDetector()
        {
            return _hasTarget ? Node.Status.Success : Node.Status.Failure;
        }
    }
}
