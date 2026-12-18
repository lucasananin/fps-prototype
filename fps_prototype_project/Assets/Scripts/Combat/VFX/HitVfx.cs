using UnityEngine;

namespace FPS
{
    public class HitVfx : MonoBehaviour
    {
        [SerializeField] AbstractProjectile _projectile = null;
        [SerializeField] ParticleSystem _defaultVfx = null;

        //[Header("// DECAL")]
        //[SerializeField] GameObject _decalPrefab = null;

        private void OnValidate()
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

            if (_holder != null && _holder.IsBlocked) return;

            var _prefab = _holder == null ? _defaultVfx : _holder.Prefab;
            var _instance = Instantiate(_prefab, _hitInfo.point, Quaternion.identity);
            _instance.transform.forward = _hitInfo.normal;

            //var _decal = _holder == null ? _decalPrefab : _holder.DecalPrefab;
            //var _decalInstance = Instantiate(_decal, _hitInfo.point + _hitInfo.transform.forward * -0.05f, Quaternion.identity);
            //_decalInstance.transform.forward = _hitInfo.normal;
        }
    }
}