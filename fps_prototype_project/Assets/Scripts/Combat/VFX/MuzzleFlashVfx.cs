using DG.Tweening;
using UnityEngine;

namespace FPS
{
    public class MuzzleFlashVfx : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private SpriteRenderer _spriteRenderer;
        [SerializeField] private Light _light;

        [Header("Animation")]
        [SerializeField] private float _duration = 0.05f;
        [SerializeField] private float _lightDuration = 0.1f;
        [SerializeField] private bool _playOnStart;
        [SerializeField] private Ease _ease = Ease.Unset;

        [Header("Scale")]
        [SerializeField] private Vector3 _startScale = Vector3.one;
        [SerializeField] private Vector3 _endScale = Vector3.zero;
        //[SerializeField] private Ease _scaleEase = Ease.OutQuad;

        [Header("Sprite Alpha")]
        [SerializeField, Range(0f, 1f)] private float _startAlpha = 1f;
        [SerializeField, Range(0f, 1f)] private float _endAlpha = 0f;
        //[SerializeField] private Ease _alphaEase = Ease.OutQuad;

        [Header("Random Rotation")]
        [SerializeField] private Vector2 _randomZRotation = new(0f, 360f);

        [Header("Light")]
        [SerializeField] private bool _animateLightIntensity = true;
        [SerializeField] private float _startIntensity = 1f;
        [SerializeField] private float _endIntensity = 0f;
        //[SerializeField] private Ease _lightIntensityEase = Ease.OutQuad;

        //[SerializeField, Range(0f, 1f)] private float _lightStartAlpha = 1f;
        //[SerializeField, Range(0f, 1f)] private float _lightEndAlpha = 0f;
        //[SerializeField] private Ease _lightAlphaEase = Ease.OutQuad;

        private WeaponBehaviour _weapon = null;
        private Sequence _sequence;

        private void Awake()
        {
            _weapon = GetComponent<WeaponBehaviour>();

            if (_spriteRenderer != null)
                _spriteRenderer.enabled = false;

            if (_light != null)
                _light.intensity = 0;
        }

        private void Start()
        {
            if (_playOnStart)
            {
                Play();
            }
        }

        private void OnEnable()
        {
            _weapon.OnShoot += Play;
        }

        private void OnDisable()
        {
            _weapon.OnShoot -= Play;
        }

        public void Play()
        {
            Stop();

            if (_spriteRenderer != null)
            {
                _spriteRenderer.enabled = true;

                Color color = _spriteRenderer.color;
                color.a = _startAlpha;
                _spriteRenderer.color = color;

                _spriteRenderer.transform.localScale = _startScale;

                float randomRotation = Random.Range(
                    _randomZRotation.x,
                    _randomZRotation.y
                );

                _spriteRenderer.transform.localRotation =
                    Quaternion.Euler(0f, 0f, randomRotation);
            }

            if (_light != null)
            {
                _light.intensity = _startIntensity;

                Color color = _light.color;
                //color.a = _lightStartAlpha;
                _light.color = color;
            }

            _sequence = DOTween.Sequence();

            if (_spriteRenderer != null)
            {
                _sequence.Join(
                    _spriteRenderer.transform
                        .DOScale(_endScale, _duration)
                        .SetEase(_ease)
                );

                _sequence.Join(
                    DOTween.To(
                        () => _spriteRenderer.color.a,
                        value =>
                        {
                            Color color = _spriteRenderer.color;
                            color.a = value;
                            _spriteRenderer.color = color;
                        },
                        _endAlpha,
                        _duration
                    ).SetEase(_ease)
                );
            }

            if (_light != null)
            {
                if (_animateLightIntensity)
                {
                    _sequence.Join(
                        _light.DOIntensity(_endIntensity, _lightDuration)
                            .SetEase(_ease)
                    );
                }

                //_sequence.Join(
                //    DOTween.To(
                //        () => _light.color.a,
                //        value =>
                //        {
                //            Color color = _light.color;
                //            color.a = value;
                //            _light.color = color;
                //        },
                //        _lightEndAlpha,
                //        _duration
                //    ).SetEase(_lightAlphaEase)
                //);
            }

            _sequence.OnComplete(() =>
            {
                if (_spriteRenderer != null)
                    _spriteRenderer.enabled = false;
            });
        }

        public void Stop()
        {
            if (_sequence != null && _sequence.IsActive())
                _sequence.Kill();

            _sequence = null;
        }

        private void OnDestroy()
        {
            Stop();
        }
    }
}
