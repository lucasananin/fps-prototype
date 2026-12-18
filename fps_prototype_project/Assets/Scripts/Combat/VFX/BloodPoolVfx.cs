
using System.Collections.Generic;
using DG.Tweening;
using lutilities.Damage;
using UnityEngine;

namespace FPS
{
    public class BloodPoolVfx : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform _raycastOrigin;
        [SerializeField] private SpriteRenderer _bloodPoolPrefab;
        [SerializeField] private List<Sprite> _bloodPoolSprites = new();

        [Header("Ground Detection")]
        [SerializeField] private LayerMask _groundLayer;
        [SerializeField] private float _raycastDistance = 5f;
        [SerializeField] private float _surfaceOffset = 0.01f;

        [Header("Timing")]
        [SerializeField] private float _timeUntilCast = 2f;
        [SerializeField] private float _spawnDelay = 0.1f;
        [SerializeField] private float _scaleDuration = 3f;

        [Header("Scale")]
        [SerializeField] private Vector3 _endScale = Vector3.one;

        [Header("Rotation")]
        [SerializeField] private Vector2 _randomYRotation = new Vector2(0f, 360f);

        private Tween _spawnTween;
        private AbstractHealth _health = null;

        private void Awake()
        {
            _health = GetComponent<AbstractHealth>();
        }

        private void OnEnable()
        {
            _health.Died += Health_Died;
        }

        private void OnDisable()
        {
            _health.Died -= Health_Died;
        }

        private void Health_Died(AbstractHealth arg0)
        {
            Invoke(nameof(Spawn), 2f);
        }

        public void Spawn()
        {
            if (_bloodPoolPrefab == null || _raycastOrigin == null)
                return;

            if (_bloodPoolSprites.Count == 0)
                return;

            if (!Physics.Raycast(
                _raycastOrigin.position,
                Vector3.down,
                out RaycastHit hit,
                _raycastDistance,
                _groundLayer,
                QueryTriggerInteraction.Ignore))
            {
                return;
            }

            _spawnTween?.Kill();

            _spawnTween = DOVirtual.DelayedCall(_spawnDelay, () =>
            {
                Vector3 position = hit.point + hit.normal * _surfaceOffset;
                Quaternion rotation = Quaternion.FromToRotation(Vector3.up, hit.normal);
                rotation *= Quaternion.Euler(90f, Random.Range(_randomYRotation.x, _randomYRotation.y), 0f);

                SpriteRenderer bloodPool = Instantiate(
                    _bloodPoolPrefab,
                    position,
                    rotation
                );

                bloodPool.sprite = _bloodPoolSprites[
                    Random.Range(0, _bloodPoolSprites.Count)
                ];

                bloodPool.transform.localScale = Vector3.zero;

                bloodPool.transform
                    .DOScale(_endScale, _scaleDuration)
                    .SetEase(Ease.OutQuad);
            });
        }

        private void OnDestroy()
        {
            _spawnTween?.Kill();
        }
    }
}
