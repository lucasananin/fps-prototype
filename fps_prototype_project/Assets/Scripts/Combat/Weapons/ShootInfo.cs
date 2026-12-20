using UnityEngine;

namespace FPS
{
    [System.Serializable]
    public class ShootInfo
    {
        [SerializeField] AbstractEntity _sourceEntity = null;
        [SerializeField] WeaponBehaviour _weaponSource = null;
        [SerializeField] ProjectileSO _projectileSO = null;
        [SerializeField] bool _isLastShot = false;

        public AbstractEntity SourceEntity { get => _sourceEntity; }
        public WeaponBehaviour WeaponSource { get => _weaponSource; }
        public ProjectileSO ProjectileSO { get => _projectileSO; }

        public ShootInfo(AbstractEntity _sourceEntity, WeaponBehaviour _weaponSource, ProjectileSO _projectileSO, bool _isLastShot)
        {
            this._sourceEntity = _sourceEntity;
            this._weaponSource = _weaponSource;
            this._projectileSO = _projectileSO;
            this._isLastShot = _isLastShot;
        }

        internal int GetDamage(float _hitDistance)
        {
            var _finalValue = 0;
            _finalValue += GetBaseDamage();
            _finalValue *= GetDistanceDamage(_hitDistance);
            return _finalValue;
        }

        private int GetBaseDamage()
        {
            return _isLastShot ? _weaponSource.GetLastShotDamage() : _weaponSource.GetDamage();
        }

        public int GetDistanceDamage(float _hitDistance)
        {
            if (!_weaponSource.SO.Stats.UseDistanceBonus) return 1;

            var _stats = _weaponSource.SO.Stats;

            // Outside the bonus area: no bonus
            if (_hitDistance > _stats.MaxBonusDistance) return 1;

            return (int)_stats.MaxDamageMultiplier;

            //// 0 at the edge of the bonus area, 1 at point blank
            //float t = 1f - (_hitDistance / _stats.MaxBonusDistance);
            //float _multiplier = Mathf.Lerp(_stats.MinDamageMultiplier, _stats.MaxDamageMultiplier, t);

            //return (int)_multiplier;
        }

        public int GetExplosiveDamage()
        {
            return _weaponSource.GetExplosiveDamage();
        }

        public int GetPoiseDamage()
        {
            return _weaponSource.GetPoiseDamage();
        }
    }
}