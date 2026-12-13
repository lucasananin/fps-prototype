using System;
using FPS;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "IsOnLineOfSight", story: "Is Current_Target on line of sight equals to [Value]", category: "Conditions", id: "b5fd0c607d582635881ad9fdc0a1da8a")]
public partial class HasTargetOnLineOfSightCondition : Condition
{
    [SerializeReference] public BlackboardVariable<bool> Value = new(false);

    private EnemyDetector _detector = null;

    public override bool IsTrue()
    {
        return _detector.IsCurrentTargetVisible() == Value;
    }

    public override void OnStart()
    {
        if (_detector == null)
            _detector = GameObject.GetComponent<EnemyDetector>();
    }

    //public override void OnEnd()
    //{
    //}
}
