using UnityEngine;

namespace FPS
{
    public class HitVfx : MonoBehaviour
    {
        [SerializeField] ParticleSystem _defaultVfx = null;

        private AbstractProjectile _projectile = null;

        private void Awake()
        {
            _projectile = GetComponent<AbstractProjectile>();
        }

        private void OnEnable()
        {
            _projectile.OnRaycastHit += SpawnVfx;
        }

        private void OnDisable()
        {
            _projectile.OnRaycastHit -= SpawnVfx;
        }

        private void SpawnVfx(RaycastHit _hitInfo)
        {
            var _holder = _hitInfo.collider.GetComponent<HitVfxHolder>();

            if (_holder != null && !_holder.CanSpawn) return;

            var _prefab = _holder == null ? _defaultVfx : _holder.ParticlePrefab;
            var _instance = Instantiate(_prefab, _hitInfo.point, Quaternion.identity);
            _instance.transform.forward = _hitInfo.normal;
        }
    }
}