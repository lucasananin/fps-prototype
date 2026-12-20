using UnityEngine;

namespace FPS
{
    [CreateAssetMenu(fileName = "Weapon_", menuName = "Scriptable Objects/Combat/Weapon")]
    public class WeaponSO : ScriptableObject
    {
        [SerializeField] private string _id = "warmaker_mg";
        [SerializeField] private string _displayName = "Warmaker";
        [SerializeField] private string _typeName = "Machine Gun";
        [SerializeField] private WeaponBehaviour _prefab = null;
        [SerializeField] private ProjectileSO _projectileSO = null;
        [SerializeField] private AmmoSO _ammoSO = null;
        [SerializeField] private WeaponStats _stats = null;
        [SerializeField] private ProjectileStats _projectileStats = null;

        public WeaponBehaviour Prefab { get => _prefab; }
        public string Id { get => _id; }
        public string DisplayName { get => _displayName; }
        public string TypeName { get => _typeName; }
        public ProjectileSO ProjectileSO { get => _projectileSO; }
        public AmmoSO AmmoSO { get => _ammoSO; }
        public WeaponStats Stats { get => _stats; }
        public ProjectileStats ProjectileStats { get => _projectileStats; }

        public bool IsTriggerEqual(TriggerType _type)
        {
            return _stats.TriggerType == _type;
        }

        public bool HasChargeTime()
        {
            return _stats.UseCharge && _stats.ChargeDuration > 0;
        }

        public bool CanOverheat()
        {
            return _stats.UseHeat && _stats.MaxHeat > 0;
        }

        public float GetPullTriggerTotalTime()
        {
            float _offset = 0.1f;
            return _stats.ChargeDuration + _offset;
        }

        public float GetTimeUntilAnotherShot()
        {
            float _totalFireRate = _stats.ShotsPerBurst > 0 ? _stats.FireRate * _stats.ShotsPerBurst : _stats.FireRate;
            float _offset = 0.1f;
            return _totalFireRate + _stats.BurstRate + _offset;
        }

        public Quaternion GetProjectileRotation(int _projectileIndex)
        {
            return GetProjectileRotation(_stats.BaseSpreadAngle, _projectileIndex);
        }

        public Quaternion GetProjectileRotation(float _shootAngle, int _projectileIndex)
        {
            if (_shootAngle <= 0)
                return Quaternion.identity;

            float _halfAngle = _shootAngle / 2f;

            if (_stats.SpreadMode == ShootSpreadMode.Evenly && _stats.ProjectilesPerShot > 1)
            {
                // Evenly spaced pellets around the edge of the cone
                float _roll = 360f / _stats.ProjectilesPerShot * _projectileIndex;
                return Quaternion.AngleAxis(_roll, Vector3.forward)
                     * Quaternion.AngleAxis(_halfAngle, Vector3.up);
            }
            else
            {
                float _roll = Random.Range(0f, 360f);
                float _tilt = _halfAngle * Mathf.Sqrt(Random.value);
                return Quaternion.AngleAxis(_roll, Vector3.forward)
                     * Quaternion.AngleAxis(_tilt, Vector3.up);
            }
        }

        public float GetRandomYaw()
        {
            return Random.Range(-_stats.RecoilYaw, _stats.RecoilYaw);
        }

        public bool UseMagazine()
        {
            return _stats.MagazineSize > 0;
        }
    }

    [System.Serializable]
    public class WeaponStats
    {
        [Header("// Trigger")]
        [SerializeField] TriggerType _triggerType = default;

        [Header("// Damage")]
        [SerializeField, Range(0, 100)] int _damage = 1;
        [SerializeField, Range(0, 100)] int _explosiveDamage = 1;
        [SerializeField, Range(0, 100)] int _poiseDamage = 1;
        [SerializeField] bool _useLastShotBonus = false;
        [SerializeField, Range(1, 10)] float _lastShotMultiplier = 1;
        [SerializeField] bool _useDistanceBonus = false;
        [SerializeField, Range(0, 10)] float maxBonusDistance = 0f;
        [SerializeField, Range(1, 10)] float minDamageMultiplier = 1f;  // at the edge of the bonus range
        [SerializeField, Range(1, 10)] float maxDamageMultiplier = 10f;  // at point blank

        [Header("// Fire Rate")]
        [SerializeField, Range(0.01f, 2f)] float _fireRate = 0.1f;

        [Header("// Charge")]
        [SerializeField] bool _useCharge = false;
        [SerializeField, Range(0f, 2f)] float _chargeDuration = 0f;

        [Header("// Heat")]
        [SerializeField] bool _useHeat = false;
        [SerializeField, Range(0f, 100f)] float _maxHeat = 0f;
        [SerializeField, Range(0f, 100f)] float _heatPerShot = 0f;
        [SerializeField, Range(0f, 100f)] float _heatDecreasePerSecond = 0f;
        [SerializeField, Range(0f, 9f)] float _overheatDuration = 0f;
        [SerializeField, Range(1f, 9f)] float _overheatDecreaseMultiplier = 2f;

        [Header("// Precision")]
        [SerializeField] ShootSpreadMode _spreadMode = default;
        [SerializeField, Range(0, 135)] float _baseSpreadAngle = 0;
        [SerializeField, Range(0f, 10f)] float _spreadIncreasePerShot = 1f;
        [SerializeField, Range(0f, 135f)] float _maxAdditionalSpread = 10f;
        [SerializeField, Range(0f, 2f)] float _precisionRecoveryDelay = 0.2f;
        [SerializeField, Range(0f, 180f)] float _precisionRecoverySpeed = 30f;

        [Header("// Recoil")]
        [SerializeField, Range(0f, 10f)] float _recoilPitch = 1f;
        [SerializeField, Range(0, 5f)] float _recoilYaw = 0f;

        [Header("// Ammo")]
        [SerializeField, Range(1, 36)] int _projectilesPerShot = 1;
        [SerializeField, Range(0, 36)] int _ammoPerShot = 1;
        [SerializeField, Range(0, 200)] int _magazineSize = 0;

        [Header("// Semi-Auto Properties")]
        [SerializeField] bool _autoFireOnFullCharge = false;
        [SerializeField, Range(0f, 2f)] float _burstRate = 0f;
        [SerializeField, Range(0, 99)] int _shotsPerBurst = 0;

        public TriggerType TriggerType { get => _triggerType; }
        public int Damage { get => _damage; }
        public int ExplosiveDamage { get => _explosiveDamage; }
        public int PoiseDamage { get => _poiseDamage; }
        public bool UseLastShotBonus { get => _useLastShotBonus; }
        public float LastShotMultiplier { get => _lastShotMultiplier; }

        public bool UseDistanceBonus { get => _useDistanceBonus; }
        public float MaxBonusDistance { get => maxBonusDistance; }
        public float MinDamageMultiplier { get => minDamageMultiplier; }
        public float MaxDamageMultiplier { get => maxDamageMultiplier; }

        public float FireRate { get => _fireRate; }

        public bool UseCharge { get => _useCharge; }
        public float ChargeDuration { get => _chargeDuration; }

        public bool UseHeat { get => _useHeat; }
        public float MaxHeat { get => _maxHeat; }
        public float HeatPerShot { get => _heatPerShot; }
        public float HeatDecreasePerSecond { get => _heatDecreasePerSecond; }
        public float OverheatDuration { get => _overheatDuration; }
        public float OverheatDecreaseMultiplier { get => _overheatDecreaseMultiplier; }

        public ShootSpreadMode SpreadMode { get => _spreadMode; }
        public float BaseSpreadAngle { get => _baseSpreadAngle; }
        public float ShootAngleIncreasePerShot { get => _spreadIncreasePerShot; }
        public float MaxAdditionalShootAngle { get => _maxAdditionalSpread; }
        public float PrecisionRecoveryDelay { get => _precisionRecoveryDelay; }
        public float PrecisionRecoverySpeed { get => _precisionRecoverySpeed; }

        public float RecoilPitch { get => _recoilPitch; }
        public float RecoilYaw { get => _recoilYaw; }

        public int ProjectilesPerShot { get => _projectilesPerShot; }
        public int AmmoPerShot { get => _ammoPerShot; }
        public int MagazineSize { get => _magazineSize; }
        public bool AutoFireOnFullCharge { get => _autoFireOnFullCharge; }
        public float BurstRate { get => _burstRate; }
        public int ShotsPerBurst { get => _shotsPerBurst; }
    }

    public enum TriggerType
    {
        Semi_Automatic,
        Full_Automatic,
    }

    public enum ShootSpreadMode
    {
        Random,
        Evenly,
    }
}
