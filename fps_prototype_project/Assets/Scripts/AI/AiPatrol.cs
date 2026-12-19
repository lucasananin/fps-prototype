using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;

namespace FPS
{
    public class AiPatrol : MonoBehaviour
    {
        [SerializeField] List<GameObject> _points = null;

        private BehaviorGraphAgent _graphAgent = null;

        private void Awake()
        {
            _graphAgent = GetComponent<BehaviorGraphAgent>();
            _graphAgent.SetVariableValue(AiVariableNames.PATROL_POINTS_LIST, _points);

            int _count = _points.Count;

            for (int i = 0; i < _count; i++)
            {
                _points[i].transform.SetParent(null);
            }
        }
    }
}
