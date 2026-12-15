using System;
using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using FPS;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "AstarPatrol", story: "Patrol through [Waypoints] with [WaitTime] wait", category: "Action", id: "32870ed73bce16a5f0522a7cc8c38c16")]
public partial class AstarPatrolAction : AstarNavBase
{
    [SerializeReference] public BlackboardVariable<List<GameObject>> Waypoints;
    [SerializeReference] public BlackboardVariable<float> WaitTime = new(1f);
    //[SerializeReference] public BlackboardVariable<float> Speed = new(2f);
    //[SerializeReference] public BlackboardVariable<float> EndReachedDistance = new(0.2f);
    //[SerializeReference] public BlackboardVariable<float> SlowDownDistance = new(0.6f);
    //[SerializeReference] public BlackboardVariable<bool> EnableAstarRotation = new(true);
    //[SerializeReference] public BlackboardVariable<bool> StopImmediatelyOnEnd = new(false);

    //private AiNavigator _nav;
    private int _currentWaypointIndex;
    private float _waitUntil;
    private bool _isWaiting;

    protected override Status OnStart()
    {
        base.OnStart();
        //_nav = _nav != null ? _nav : GameObject.GetComponent<AiNavigator>();

        _currentWaypointIndex = 0;
        _isWaiting = false;

        //_nav.Setup(Speed, SlowDownDistance, EndReachedDistance, EnableAstarRotation);
        SetNextDestination();

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (Waypoints.Value == null || Waypoints.Value.Count <= 0) return Status.Running;

        // Handle waiting at a waypoint.
        if (_isWaiting)
        {
            if (Time.time < _waitUntil)
                return Status.Running;

            _isWaiting = false;
            _currentWaypointIndex = (_currentWaypointIndex + 1) % Waypoints.Value.Count;

            SetNextDestination();

            return Status.Running;
        }

        // Wait until the agent reaches its destination.
        if (!_nav.HasReachedDestination())
            return Status.Running;

        // Stop at the current waypoint.
        float waitDuration = Mathf.Max(0f, WaitTime.Value);

        if (waitDuration > 0f)
        {
            _waitUntil = Time.time + waitDuration;
            _isWaiting = true;

            return Status.Running;
        }

        // Immediately move to the next waypoint.
        _currentWaypointIndex = (_currentWaypointIndex + 1) % Waypoints.Value.Count;
        SetNextDestination();

        return Status.Running;
    }

    private void SetNextDestination()
    {
        if (Waypoints.Value == null || Waypoints.Value.Count <= 0) return;

        GameObject waypoint = Waypoints.Value[_currentWaypointIndex];
        _nav.SetDestination(waypoint.transform.position);
    }

    protected override void OnEnd()
    {
        base.OnEnd();
        _isWaiting = false;

        //if (StopImmediatelyOnEnd)
        //    _nav.StopAgent();
    }
}
