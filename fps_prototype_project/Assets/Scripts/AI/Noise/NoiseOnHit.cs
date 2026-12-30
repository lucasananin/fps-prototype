using UnityEngine;

namespace FPS
{
    public class NoiseOnHit : NoiseEmitter
    {
        [SerializeField] AbstractProjectile _projectile = null;

        private void Awake()
        {
            if (_projectile == null)
                _projectile = GetComponent<AbstractProjectile>();
        }

        private void OnEnable()
        {
            _projectile.OnRaycastHit += EmitNoise;
        }

        private void OnDisable()
        {
            _projectile.OnRaycastHit -= EmitNoise;
        }

        private void EmitNoise(RaycastHit hit)
        {
            if (_source == null)
            {
                _source = _projectile.GetSource().gameObject;
            }

            EmitNoise(hit.point);
        }
    }
}
