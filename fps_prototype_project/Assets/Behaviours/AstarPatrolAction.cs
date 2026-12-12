using System;
using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using Pathfinding;
using FPS;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "AstarPatrol", story: "Patrol through [Waypoints] with [WaitTime] wait", category: "Action", id: "32870ed73bce16a5f0522a7cc8c38c16")]
public partial class AstarPatrolAction : Action
{
    [SerializeReference] public BlackboardVariable<List<GameObject>> Waypoints;
    [SerializeReference] public BlackboardVariable<float> WaitTime = new(1f);
    [SerializeReference] public BlackboardVariable<float> Speed = new(2f);
    [SerializeReference] public BlackboardVariable<float> EndReachedDistance = new(0.2f);
    [SerializeReference] public BlackboardVariable<float> SlowDownDistance = new(0.6f);

    private AiNavigator _nav;
    //private AIPath _aiPath;
    private int _currentWaypointIndex;
    private float _waitUntil;
    private bool _isWaiting;

    protected override Status OnStart()
    {
        _nav = _nav != null ? _nav : GameObject.GetComponent<AiNavigator>();
        //_aiPath = GameObject.GetComponent<AIPath>();

        //if (_nav == null || Waypoints?.Value == null || Waypoints.Value.Count == 0)
        //{
        //    return Status.Failure;
        //}

        _currentWaypointIndex = 0;
        _isWaiting = false;

        //_aiPath.isStopped = false;
        //_aiPath.maxSpeed = Speed;
        //_aiPath.slowdownDistance = SlowDownDistance;
        //_aiPath.endReachedDistance = EndReachedDistance;

        _nav.Setup(Speed, SlowDownDistance, EndReachedDistance);
        SetNextDestination();

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        //if (_aiPath == null)
        //    return Status.Failure;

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
        //if (_aiPath.pathPending || !_aiPath.reachedDestination)
        if (!_nav.HasReachedDestination())
            return Status.Running;

        // Stop at the current waypoint.
        //_aiPath.isStopped = true;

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
        GameObject waypoint = Waypoints.Value[_currentWaypointIndex];

        if (waypoint == null)
            return;

        //_aiPath.isStopped = false;
        //_aiPath.destination = waypoint.transform.position;
        //_aiPath.SearchPath();
        _nav.SetDestination(waypoint.transform.position);
    }

    protected override void OnEnd()
    {
        //if (_aiPath != null)
        //    _aiPath.isStopped = true;

        _isWaiting = false;
        //_aiPath.destination = GameObject.transform.position;
        //_aiPath.SearchPath();
        _nav.ClearDestination();
    }
}
