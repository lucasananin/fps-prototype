using lutilities.Damage;
using Unity.Behavior;

namespace FPS
{
    public class AiHealth : AbstractHealth
    {
        private BehaviorGraphAgent _agent = null;
        private EnemyDetector _detector = null;

        protected override void Awake()
        {
            base.Awake();
            _agent = GetComponent<BehaviorGraphAgent>();
            _detector = GetComponent<EnemyDetector>();
        }

        protected override void OnDamageTaken(DamageInfo damageInfo)
        {
            base.OnDamageTaken(damageInfo);
            //Debug.Log($"{name} took {damageInfo.Amount} damage!", this);

            if (_detector.CurrentTarget == null)
            {
                var _target = damageInfo.Instigator.GetComponentInChildren<Targetable>();
                _detector.SetCurrentTarget(_target);
            }
        }

        protected override void OnStagger()
        {
            base.OnStagger();

            if (_agent.GetVariable(AiVariableNames.ON_STAGGER_EVENT, out BlackboardVariable<OnStagger> evt))
            {
                evt.Value.SendEventMessage();
            }
        }

        protected override void OnDied()
        {
            base.OnDied();
            //Debug.Log($"{name} died!", this);

            if (_agent.GetVariable(AiVariableNames.ON_DIE_EVENT, out BlackboardVariable<OnDie> evt))
            {
                evt.Value.SendEventMessage();
            }
        }
    }
}
