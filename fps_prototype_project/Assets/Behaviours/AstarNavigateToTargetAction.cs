using System;
using Unity.Behavior;
using UnityEngine;
//using Action = Unity.Behavior.Action;
using Unity.Properties;
using FPS;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "AstarNavigateToTarget", story: "[Agent] navigates to [Target]", category: "Action", id: "cacccda1ee50aac08d5b4259f708b1c6")]
public partial class AstarNavigateToTargetAction : AstarNavBase
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<Transform> Target;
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
        _nav.SetDestination(Target.Value.position);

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
