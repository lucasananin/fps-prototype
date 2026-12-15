using lutilities.Damage;
using UnityEngine;
using UnityEngine.UI;

namespace FPS
{
    /// <summary>
    /// Drives a UI health bar from any AbstractHealth.
    /// Setup: add an Image (Image Type = Filled, Fill Method = Horizontal) as the fill,
    /// optionally a second Image behind it as the "damage trail", and assign them below.
    /// </summary>
    public class HealthBarUI : MonoBehaviour
    {
        [Header("Source")]
        [SerializeField] private AbstractHealth _health;

        [Header("Bar")]
        [SerializeField] private Image _fillImage;
        [Tooltip("Optional. Slowly catches up to the main fill after taking damage.")]
        [SerializeField] private Image _trailImage;

        [Header("Animation")]
        [SerializeField, Min(0f)] private float _fillSpeed = 8f;
        [SerializeField, Min(0f)] private float _trailDelay = 0.4f;
        [SerializeField, Min(0f)] private float _trailSpeed = 1.5f;

        [Header("Optional")]
        [SerializeField] private bool _hideOnDeath = false;
        [SerializeField] private Gradient _colorByHealth;
        [SerializeField] private bool _useGradient = false;

        private float _targetFill = 1f;
        private float _trailTimer;

        private void Reset()
        {
            _health = GetComponentInParent<AbstractHealth>();
            _fillImage = GetComponent<Image>();
        }

        private void OnEnable()
        {
            if (_health == null) return;

            _health.HealthChanged += HandleHealthChanged;
            _health.Died += HandleDied;
        }

        private void OnDisable()
        {
            if (_health == null) return;

            _health.HealthChanged -= HandleHealthChanged;
            _health.Died -= HandleDied;
        }

        // Start (not OnEnable) so AbstractHealth.Awake has already set the current health.
        private void Start()
        {
            if (_health == null)
            {
                Debug.LogWarning($"{nameof(HealthBarUI)} on {name} has no AbstractHealth assigned.", this);
                enabled = false;
                return;
            }

            _targetFill = _health.GetNormalizedHealth();
            SetFill(_fillImage, _targetFill);
            SetFill(_trailImage, _targetFill);
            ApplyColor(_targetFill);
        }

        private void Update()
        {
            if (_fillImage != null)
            {
                float current = _fillImage.fillAmount;
                if (!Mathf.Approximately(current, _targetFill))
                {
                    float next = Mathf.Lerp(current, _targetFill, 1f - Mathf.Exp(-_fillSpeed * Time.unscaledDeltaTime));
                    if (Mathf.Abs(next - _targetFill) < 0.001f) next = _targetFill;
                    _fillImage.fillAmount = next;
                    ApplyColor(next);
                }
            }

            if (_trailImage != null)
            {
                if (_trailTimer > 0f)
                {
                    _trailTimer -= Time.unscaledDeltaTime;
                }
                else if (_trailImage.fillAmount > _targetFill)
                {
                    _trailImage.fillAmount = Mathf.MoveTowards(
                        _trailImage.fillAmount, _targetFill, _trailSpeed * Time.unscaledDeltaTime);
                }
                else
                {
                    // Healing: trail never lags behind the fill.
                    _trailImage.fillAmount = _targetFill;
                }
            }
        }

        private void HandleHealthChanged(AbstractHealth source, float previous, float current)
        {
            _targetFill = source.GetNormalizedHealth();

            // Took damage: hold the trail briefly before it drains.
            if (current < previous) _trailTimer = _trailDelay;
        }

        private void HandleDied(AbstractHealth source)
        {
            if (_hideOnDeath) gameObject.SetActive(false);
        }

        private static void SetFill(Image image, float value)
        {
            if (image != null) image.fillAmount = value;
        }

        private void ApplyColor(float normalized)
        {
            if (_useGradient && _fillImage != null)
                _fillImage.color = _colorByHealth.Evaluate(normalized);
        }
    }
}