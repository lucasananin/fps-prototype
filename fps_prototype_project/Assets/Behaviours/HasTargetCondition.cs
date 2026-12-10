using System;
using FPS;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "HasTarget", story: "Target is equals [ExpectNull]", category: "Conditions", id: "9c28e0809f1c1bd8e9fde57d4fff169e")]
public partial class HasTargetCondition : Condition
{
    [SerializeReference] public BlackboardVariable<bool> ExpectNull = new BlackboardVariable<bool>(true);

    private EnemyDetector _detector;

    public override bool IsTrue()
    {
        return _detector.CurrentTarget == ExpectNull.Value;
    }

    public override void OnStart()
    {
        if (_detector == null)
        {
            _detector = GameObject.GetComponent<EnemyDetector>();
        }
    }

    public override void OnEnd()
    {
    }
}
