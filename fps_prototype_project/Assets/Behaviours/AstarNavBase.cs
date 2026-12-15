using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;

namespace FPS
{
    [Serializable]
    public partial class AstarNavBase : Action
    {
        [SerializeReference] public BlackboardVariable<float> Speed = new(2f);
        [SerializeReference] public BlackboardVariable<float> EndReachedDistance = new(0.2f);
        [SerializeReference] public BlackboardVariable<float> SlowDownDistance = new(0.6f);
        [SerializeReference] public BlackboardVariable<bool> EnableAstarRotation = new(true);
        [SerializeReference] public BlackboardVariable<bool> StopImmediatelyOnEnd = new(false);

        protected AiNavigator _nav;

        protected override Status OnStart()
        {
            _nav = _nav != null ? _nav : GameObject.GetComponent<AiNavigator>();
            _nav.Setup(Speed, SlowDownDistance, EndReachedDistance, EnableAstarRotation);

            return base.OnStart();
        }

        protected override void OnEnd()
        {
            base.OnEnd();

            if (StopImmediatelyOnEnd)
            {
                _nav.StopAgent();
            }
        }
    }
}
