using Pathfinding;
using UnityEngine;

namespace FPS
{
    public class AiNavigator : MonoBehaviour
    {
        private AIPath _aiPath;

        private void Awake()
        {
            _aiPath = gameObject.GetComponent<AIPath>();
        }

        public void Setup(float maxSpeed, float slowDownDistance, float endReachedDistance, bool enableRotation)
        {
            _aiPath.maxSpeed = maxSpeed;
            _aiPath.slowdownDistance = slowDownDistance;
            _aiPath.endReachedDistance = endReachedDistance;
            _aiPath.enableRotation = enableRotation;
        }

        public void SetDestination(Vector3 position)
        {
            _aiPath.destination = position;
            _aiPath.SearchPath();
        }

        public void ClearDestination()
        {
            _aiPath.destination = transform.position;
            _aiPath.SearchPath();
        }

        public bool HasReachedDestination()
        {
            return !_aiPath.pathPending && (_aiPath.reachedEndOfPath || !_aiPath.hasPath);
        }

        internal void EnableRotation(bool value)
        {
            _aiPath.enableRotation = value;
        }
    }
}
