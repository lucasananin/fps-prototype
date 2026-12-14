using lutilities.Damage;
using UnityEngine;
using UnityEngine.Events;

namespace FPS
{
    public class PlayerHealth : AbstractHealth
    {
        public static event UnityAction OnHurt = null;

        protected override void OnDamageTaken(DamageInfo damageInfo)
        {
            base.OnDamageTaken(damageInfo);
            OnHurt?.Invoke();
        }
    }
}
