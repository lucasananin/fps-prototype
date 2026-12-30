using lutilities.CameraShake;
using lutilities.Damage;
using UnityEngine;

namespace FPS
{
    public class DamagedCamShaker : CameraShake
    {
        [SerializeField] float _force = 0.01f;

        private AbstractHealth _health = null;

        protected override void Awake()
        {
            base.Awake();
            _health = GetComponentInParent<AbstractHealth>();
        }

        private void OnEnable()
        {
            _health.DamageTaken += Play;
        }

        private void OnDisable()
        {
            _health.DamageTaken -= Play;
        }

        private void Play(AbstractHealth health, DamageInfo info)
        {
            var velocity = info.HitDirection == Vector3.zero ? Vector3.up : info.HitDirection;
            _impulseSource.DefaultVelocity = velocity;
            _impulseSource.GenerateImpulseWithForce(_force);
        }
    }
}
