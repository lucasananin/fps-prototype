using UnityEngine;

namespace FPS
{
    public class NoiseOnDetect : NoiseEmitter
    {
        [SerializeField] EnemyDetector _detector = null;

        private void Awake()
        {
            if (_detector == null)
                _detector = GetComponent<EnemyDetector>();
        }

        private void OnEnable()
        {
            _detector.OnDetect += EmitNoise;
        }

        private void OnDisable()
        {
            _detector.OnDetect -= EmitNoise;
        }

        private void EmitNoise(Targetable targetable)
        {
            if (_source == null)
                _source = targetable.gameObject;

            EmitNoise(transform.position);
        }
    }
}
