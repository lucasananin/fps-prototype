using System;
using Unity.Behavior;
using UnityEngine;
//using Action = Unity.Behavior.Action;
using Unity.Properties;
using FPS;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "AstarNavigateToPosition", story: "[Agent] navigates to [Position]", category: "Action", id: "d0e42a4ee59f02c9da4c78b8de671b47")]
public partial class AstarNavigateToPositionAction : AstarNavBase
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<Vector3> Position;
    //[SerializeReference] public BlackboardVariable<float> Speed = new(2f);
    //[SerializeReference] public BlackboardVariable<float> EndReachedDistance = new(0.2f);
    //[SerializeReference] public BlackboardVariable<float> SlowDownDistance = new(0.6f);
    //[SerializeReference] public BlackboardVariable<bool> EnableAstarRotation = new(true);
    //[SerializeReference] public BlackboardVariable<bool> StopImmediatelyOnEnd = new(false);

    //private AiNavigator _nav;

    protected override Status OnStart()
    {
        base.OnStart();
        //_nav = _nav != null ? _nav : Agent.Value.GetComponent<AiNavigator>();
        //_nav.Setup(Speed, SlowDownDistance, EndReachedDistance, EnableAstarRotation);
        _nav.SetDestination(Position);

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (_nav.HasReachedDestination())
        {
            return Status.Success;
        }

        return Status.Running;
    }

    //protected override void OnEnd()
    //{
    //    if (StopImmediatelyOnEnd)
    //        _nav.StopAgent();
    //}
}
