using UnityEngine;

namespace FPS
{
    public class NoiseOnShoot : NoiseEmitter
    {
        [SerializeField] WeaponBehaviour _weapon = null;

        private void Awake()
        {
            if (_weapon == null)
                _weapon = GetComponent<WeaponBehaviour>();
        }

        private void OnEnable()
        {
            _weapon.OnShoot += EmitNoise;
        }

        private void OnDisable()
        {
            _weapon.OnShoot -= EmitNoise;
        }

        public override void EmitNoise()
        {
            if (_source == null)
            {
                _source = _weapon.SourceEntity.gameObject;
            }

            base.EmitNoise();
        }
    }
}
