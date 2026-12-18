using UnityEngine;

namespace FPS
{
    public class DecalHitVfx : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private GameObject _decalPrefab;
        [SerializeField] private float _lifetime = 10f;
        [SerializeField] private float _surfaceOffset = 0.01f;

        private AbstractProjectile _projectile = null;

        private void Awake()
        {
            _projectile = GetComponent<AbstractProjectile>();
        }

        private void OnEnable()
        {
            _projectile.OnRaycastHit += Spawn;
        }

        private void OnDisable()
        {
            _projectile.OnRaycastHit -= Spawn;
        }

        public void Spawn(RaycastHit hit)
        {
            if (_decalPrefab == null)
                return;

            Vector3 position = hit.point + hit.normal * _surfaceOffset;

            Quaternion rotation = Quaternion.LookRotation(
                -hit.normal,
                Vector3.up
            );

            GameObject decal = Instantiate(
                _decalPrefab,
                position,
                rotation
            );

            Destroy(decal, _lifetime);
        }
    }
}
