using DG.Tweening;
using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace FPS
{
    public class DecalHitVfx : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private DecalProjector _decalPrefab;
        [SerializeField] private float _lifetime = 10f;
        [SerializeField] private float _fadeDuration = 1f;
        [SerializeField] private float _surfaceOffset = 0.01f;

        [Header("Random Rotation")]
        [SerializeField] private Vector2 _randomZRotation = new(0f, 360f);

        [Header("Random Size")]
        [SerializeField] private Vector2 _randomSize = new(0.2f, 0.4f);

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
            if (_decalPrefab == null) return;

            Vector3 position = hit.point + hit.normal * _surfaceOffset;
            Quaternion rotation = Quaternion.LookRotation(-hit.normal, Vector3.up);
            float randomRotation = Random.Range(_randomZRotation.x, _randomZRotation.y);
            rotation *= Quaternion.Euler(0f, 0f, randomRotation);

            var holder = hit.collider.GetComponent<HitVfxHolder>();

            if (holder != null && !holder.CanSpawn) return;
            if (holder != null && !holder.UseDecal) return;

            var prefab = holder == null ? _decalPrefab : holder.DecalPrefab;
            var decalInstance = Instantiate(prefab, position, rotation);

            if (decalInstance != null)
            {
                decalInstance.transform.SetParent(hit.collider.transform);
                decalInstance.fadeFactor = _decalPrefab.fadeFactor;
                RandomizeSize(decalInstance);

                DOTween.Sequence()
                    .SetDelay(_lifetime)
                    .Append(
                        DOTween.To(
                            () => decalInstance.fadeFactor,
                            value => decalInstance.fadeFactor = value,
                            0f,
                            _fadeDuration
                        )
                    )
                    .OnComplete(() =>
                    {
                        if (decalInstance != null)
                            Destroy(decalInstance.gameObject);
                    });
            }
            else
            {
                Destroy(decalInstance.gameObject, _lifetime);
            }
        }

        private void RandomizeSize(DecalProjector decal)
        {
            float randomSize = Random.Range(_randomSize.x, _randomSize.y);

            Vector3 size = decal.size;
            size.x = randomSize;
            size.y = randomSize;

            decal.size = size;
        }
    }
}
