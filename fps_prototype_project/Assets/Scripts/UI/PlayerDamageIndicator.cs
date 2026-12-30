using lutilities.Damage;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FPS
{
    public class PlayerDamageIndicator : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private RectTransform _indicatorContainer;
        [SerializeField] private Image _indicatorPrefab;

        [Header("Indicator Settings")]
        [SerializeField] private float _indicatorDistance = 100f;
        [SerializeField] private float _indicatorDuration = 1f;
        [SerializeField] private AnimationCurve _fadeCurve = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);

        private readonly List<Coroutine> _activeCoroutines = new();
        private Transform _player;
        private AbstractHealth _health = null;

        private void Awake()
        {
            _player = FindAnyObjectByType<PlayerMovement>().transform;
            _health = _player.GetComponent<AbstractHealth>();
        }

        private void OnEnable()
        {
            _health.DamageTaken += Show;
        }

        private void OnDisable()
        {
            _health.DamageTaken -= Show;
        }

        private void Show(AbstractHealth health, DamageInfo info)
        {
            if (info.Instigator == null) return;

            ShowDamageIndicator(info.Instigator.transform.position);
        }

        public void ShowDamageIndicator(Vector3 damageSourcePosition)
        {
            Vector3 direction = damageSourcePosition - _player.position;

            direction.y = 0f;

            if (direction.sqrMagnitude <= 0.001f)
                return;

            direction.Normalize();

            Vector3 localDirection =
                _player.InverseTransformDirection(direction);

            float angle = Mathf.Atan2(
                localDirection.x,
                localDirection.z
            ) * Mathf.Rad2Deg;

            Image indicator = Instantiate(
                _indicatorPrefab,
                _indicatorContainer
            );

            RectTransform rect = indicator.rectTransform;

            rect.anchoredPosition =
                new Vector2(
                    Mathf.Sin(angle * Mathf.Deg2Rad),
                    Mathf.Cos(angle * Mathf.Deg2Rad)
                ) * _indicatorDistance;

            rect.localRotation = Quaternion.Euler(
                0f,
                0f,
                -angle
            );

            Coroutine coroutine = StartCoroutine(
                FadeIndicator(indicator)
            );

            _activeCoroutines.Add(coroutine);
        }

        private IEnumerator FadeIndicator(Image indicator)
        {
            float elapsed = 0f;
            Color color = indicator.color;

            while (elapsed < _indicatorDuration)
            {
                elapsed += Time.deltaTime;

                float normalizedTime =
                    Mathf.Clamp01(elapsed / _indicatorDuration);

                color.a = _fadeCurve.Evaluate(normalizedTime);

                indicator.color = color;

                yield return null;
            }

            Destroy(indicator.gameObject);
        }
    }
}
