using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace FPS
{
    public class ChromaticPulseFx : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Volume _volume;

        [Header("Settings")]
        [SerializeField] private float _duration = 1f;
        [SerializeField] private AnimationCurve _easeCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        private ChromaticAberration _chromaticAberration;
        private Coroutine _transitionCoroutine;

        private void Awake()
        {
            if (_volume != null)
                _volume.profile.TryGet(out _chromaticAberration);
        }

        private void OnEnable()
        {
            AiHealth.OnAnyDead += TryPlay;
        }

        private void OnDisable()
        {
            AiHealth.OnAnyDead -= TryPlay;
        }

        private void TryPlay(AiHealth arg0)
        {
            if (arg0.CompareFaction(1))
            {
                FadeOut();
            }
        }

        public void FadeOut()
        {
            if (_chromaticAberration == null)
                return;

            if (_transitionCoroutine != null)
                StopCoroutine(_transitionCoroutine);

            _transitionCoroutine = StartCoroutine(InterpolateIntensity());
        }

        private IEnumerator InterpolateIntensity()
        {
            float elapsedTime = 0f;

            _chromaticAberration.intensity.value = 1f;

            while (elapsedTime < _duration)
            {
                elapsedTime += Time.deltaTime;

                float t = Mathf.Clamp01(elapsedTime / _duration);
                float curveValue = _easeCurve.Evaluate(t);

                _chromaticAberration.intensity.value = Mathf.Lerp(1f, 0f, curveValue);

                yield return null;
            }

            _chromaticAberration.intensity.value = 0f;
            _transitionCoroutine = null;
        }
    }
}
