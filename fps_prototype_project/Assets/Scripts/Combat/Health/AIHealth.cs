using lutilities.Damage;
using Unity.Behavior;
using UnityEngine;

namespace FPS
{
    public class AIHealth : AbstractHealth
    {
        private BehaviorGraphAgent _agent = null;

        protected override void Awake()
        {
            base.Awake();
            _agent = GetComponent<BehaviorGraphAgent>();
        }

        protected override void OnDamageTaken(DamageInfo damageInfo)
        {
            base.OnDamageTaken(damageInfo);
            //Debug.Log($"{name} took {damageInfo.Amount} damage!", this);

            if (_agent.GetVariable("OnStagger", out BlackboardVariable<OnStagger> evt))
            {
                evt.Value.SendEventMessage();
            }
        }

        protected override void OnDied()
        {
            base.OnDied();
            //Debug.Log($"{name} died!", this);

            if (_agent.GetVariable("OnDie", out BlackboardVariable<OnDie> evt))
            {
                evt.Value.SendEventMessage();
            }
        }
    }
}
