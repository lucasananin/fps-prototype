using Unity.Behavior;
using UnityEngine;

namespace lutilities.Damage
{
    public class HealthComponent : AbstractHealth
    {
        //[SerializeField] EventChannel _e = null;

        protected override void OnDamageTaken(DamageInfo damageInfo)
        {
            base.OnDamageTaken(damageInfo);
            //var _behaviour = GetComponent<BehaviorGraphAgent>();
            //_behaviour.GetVariable
            //_e.SendEventMessage();
            //Debug.Log($"{name} took {damageInfo.Amount} damage!", this);
        }

        protected override void OnDied()
        {
            base.OnDied();
            //Debug.Log($"{name} died!", this);
            //_e.SendEventMessage();
            var agent = GetComponent<BehaviorGraphAgent>();

            // Use the generated channel type (same name as the event in the Blackboard)
            if (agent.GetVariable("OnDie", out BlackboardVariable<OnDie> evt))
            {
                evt.Value.SendEventMessage();
            }
        }
    }
}
