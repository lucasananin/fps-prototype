using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace FPS
{
    public class WeaponBehaviour : MonoBehaviour
    {
        [SerializeField] protected WeaponSO _so = null;
        [SerializeField] protected Transform _muzzle = null;
        [SerializeField] private float _minAimDistance = 1f; // extra distance past the muzzle
        //[SerializeField] private bool _alignToScreenCenter = true;

        private Transform _camera;
        private LayerMask _aimMask = default;
        private float _maxAimDistance = 100f;

        protected AbstractEntity _entitySource = null;
        protected AmmoHandler _ammoHandler = null;
        private PlayerLook _playerLook;

        protected float _nextFire = 0;
        protected float _chargeTimer = 0f;
        protected bool _isCharging = false;
        protected int _magazineAmmo = 0;
        protected bool _isReloading = false;

        protected float _currentHeat = 0f;
        protected float _overheatTimer = 0f;
        protected bool _isOverheated = false;

        protected float _nextBurst = 0;
        protected int _currentShootCount = 0;
        protected bool _isBursting = false;
        protected bool _isHoldingTrigger = false;

        protected float _currentSpreadAngle = 0f;
        protected float _precisionRecoveryTimer = 0f;

        protected bool _isBehindMuzzle = false;
        protected Vector3 _pointPosition = default;

        public event UnityAction<WeaponBehaviour> OnInit = null;
        public event UnityAction OnShoot = null;
        public event UnityAction OnPullTrigger = null;
        public event UnityAction OnReleaseTrigger = null;

        public WeaponSO SO { get => _so; }
        public Transform Muzzle { get => _muzzle; }
        public AbstractEntity SourceEntity { get => _entitySource; }
        public float ChargingTime { get => _so.Stats.ChargeDuration; }

        protected virtual void Awake()
        {
            ResetRuntimeValues();
        }

        private void FixedUpdate()
        {
            UpdateTriggers();
        }

        private void Update()
        {
            DecreaseHeat();
            UpdateOverheatState();
            UpdatePrecision();
        }

        public virtual void Init(WeaponInitInfo _info)
        {
            _entitySource = _info.entity;
            _ammoHandler = _info.ammoHandler;
            _camera = _info.camera;
            _aimMask = _info.aimMask;
            _maxAimDistance = _info.maxAimDistance;
            _playerLook = _camera != null ? _entitySource.GetComponent<PlayerLook>() : null;

            if (IsMagazineEmpty())
                ReloadMagazine();

            OnInit?.Invoke(this);
        }

        #region Triggers

        public void UpdateTriggers()
        {
            if (_so.IsTriggerEqual(TriggerType.Semi_Automatic))
            {
                if (_so.HasChargeTime() && _isHoldingTrigger)
                {
                    UpdateChargeTimer();

                    if (HasEnoughChargeTimer() && _so.Stats.AutoFireOnFullCharge)
                        _isBursting = true;
                }

                if (_isBursting)
                {
                    _isCharging = false;
                    _chargeTimer = 0;

                    _nextFire += _nextFire < _so.Stats.FireRate ? Time.fixedDeltaTime : 0;

                    if (_nextFire >= _so.Stats.FireRate)
                    {
                        Shoot();

                        _currentShootCount++;

                        if (_currentShootCount >= _so.Stats.ShotsPerBurst)
                        {
                            _nextFire = _so.Stats.FireRate;
                            _isBursting = false;
                        }
                    }
                }
                else
                {
                    _nextBurst += _nextBurst < _so.Stats.BurstRate ? Time.fixedDeltaTime : 0;
                }
            }
            else if (_so.IsTriggerEqual(TriggerType.Full_Automatic))
            {
                _nextFire += _nextFire < _so.Stats.FireRate ? Time.fixedDeltaTime : 0;

                UpdateChargeTimer();

                if (!HasAmmoToShoot()) return;
                if (_isOverheated) return;
                if (!HasEnoughChargeTimer()) return;

                if (_nextFire >= _so.Stats.FireRate && _isHoldingTrigger)
                {
                    Shoot();
                }
            }
        }

        public virtual void PullTrigger()
        {
            if (_isReloading) return;

            if (_so.IsTriggerEqual(TriggerType.Semi_Automatic))
            {
                if (!HasAmmoToShoot()) return;
                if (_isOverheated) return;
                if (_nextBurst < _so.Stats.BurstRate) return;

                _nextBurst -= _so.Stats.BurstRate;
                _currentShootCount = 0;

                if (!_so.HasChargeTime()) _isBursting = true;
            }

            if (_so.HasChargeTime())
                _isCharging = true;

            _isHoldingTrigger = true;
            OnPullTrigger?.Invoke();
        }

        public virtual void ReleaseTrigger()
        {
            if (_so.IsTriggerEqual(TriggerType.Semi_Automatic))
            {
                if (!_so.Stats.AutoFireOnFullCharge && HasEnoughChargeTimer() && _so.HasChargeTime())
                {
                    _isBursting = true;
                }

                _chargeTimer = 0;
            }

            _isCharging = false;
            _isHoldingTrigger = false;

            if (IsMagazineEmpty())
                ReloadMagazine();

            OnReleaseTrigger?.Invoke();
        }

        #endregion

        public virtual void Shoot()
        {
            _nextFire = 0;
            PrepareProjectile(_so.ProjectileSO);
            DecreaseAmmoOnShoot();
            IncreaseHeat();
            IncreaseShootAngle();

            if (_playerLook != null)
                _playerLook.ApplyRecoil(_so.Stats.RecoilPitch, _so.GetRandomYaw());

            OnShoot?.Invoke();
        }

        private void PrepareProjectile(ProjectileSO _projectileSO)
        {
            var _aimRotation = GetAimRotation();

            for (int i = 0; i < _so.Stats.ProjectilesPerShot; i++)
            {
                var _position = CalculateProjectilePosition(_projectileSO);
                var _rotation = _aimRotation * _so.GetProjectileRotation(_currentSpreadAngle, i);
                var _projectileInstance = Instantiate(_projectileSO.Prefab, !_isBehindMuzzle ? _position : _pointPosition, _rotation);
                var _shootInfo = new ShootInfo(_entitySource, this, _projectileSO, IsLastShot());
                _projectileInstance.Init(_shootInfo);
            }
        }

        private bool IsLastShot()
        {
            if (!_so.Stats.UseLastShotBonus) return false;

            var _isLastShotBeforeOverheat = _currentHeat + _so.Stats.HeatPerShot >= _so.Stats.MaxHeat;
            var _isLastShotFromMagazine = _so.UseMagazine() ? _magazineAmmo - _so.Stats.AmmoPerShot <= 0 : _ammoHandler.GetAmmoAmount(_so.AmmoSO) - _so.Stats.AmmoPerShot <= 0;
            return _isLastShotBeforeOverheat || _isLastShotFromMagazine;
        }

        protected Quaternion GetAimRotation()
        {
            //if (_camera == null)
            //    _camera = Camera.main;

            if (_camera == null)
                return transform.rotation;

            //Ray ray = _camera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            Ray ray = new(_camera.position, _camera.forward);
            Vector3 aimPoint = ray.GetPoint(_maxAimDistance);

            if (Physics.Raycast(ray, out RaycastHit hit, _maxAimDistance, _aimMask, QueryTriggerInteraction.Ignore))
            {
                // How far the muzzle is along the camera's aim ray
                float muzzleDepth = Vector3.Dot(_muzzle.position - ray.origin, ray.direction);

                // Only converge on the hit if it's clearly beyond the muzzle
                if (hit.distance > muzzleDepth + _minAimDistance)
                    aimPoint = hit.point;
            }

            Vector3 direction = aimPoint - _muzzle.position;

            if (direction.sqrMagnitude < 0.0001f)
                direction = ray.direction;

            return Quaternion.LookRotation(direction.normalized, Vector3.up);
        }

        protected Vector3 CalculateProjectilePosition(ProjectileSO _projectileSO)
        {
            Vector3 muzzlePos = _muzzle.position + _muzzle.forward * _projectileSO.SpawnPositionOffset.z;

            if (_camera != null)
            {
                Vector3 camPos = _camera.position;
                if (Physics.Linecast(camPos, muzzlePos, out RaycastHit hit, _aimMask, QueryTriggerInteraction.Ignore))
                    return hit.point + hit.normal * 0.01f; // spawn at the wall surface instead of behind it
            }

            return muzzlePos;
        }

        #region PRECISION

        protected virtual void IncreaseShootAngle()
        {
            var _stats = _so.Stats;

            float _maxAngle = _stats.BaseSpreadAngle + _stats.MaxAdditionalShootAngle;

            _currentSpreadAngle = Mathf.Min(
                _currentSpreadAngle + _stats.ShootAngleIncreasePerShot,
                _maxAngle
            );

            _precisionRecoveryTimer = 0f;
        }

        protected virtual void UpdatePrecision()
        {
            var _stats = _so.Stats;

            if (_currentSpreadAngle <= _stats.BaseSpreadAngle)
                return;

            _precisionRecoveryTimer += Time.deltaTime;

            if (_precisionRecoveryTimer < _stats.PrecisionRecoveryDelay)
                return;

            _currentSpreadAngle = Mathf.MoveTowards(
                _currentSpreadAngle,
                _stats.BaseSpreadAngle,
                _stats.PrecisionRecoverySpeed * Time.deltaTime
            );
        }

        #endregion

        protected void UpdateChargeTimer()
        {
            if (!_so.HasChargeTime()) return;

            if (_isCharging)
            {
                _chargeTimer += _chargeTimer < _so.Stats.ChargeDuration ? Time.fixedDeltaTime : 0;
            }
            else
            {
                _chargeTimer -= _chargeTimer > 0 ? Time.fixedDeltaTime : 0;
            }
        }

        protected bool HasEnoughChargeTimer()
        {
            if (!_so.HasChargeTime()) return true;
            return _chargeTimer >= _so.Stats.ChargeDuration;
        }

        #region HEAT

        protected void IncreaseHeat()
        {
            if (!_so.CanOverheat()) return;

            _currentHeat += _so.Stats.HeatPerShot;

            if (_currentHeat >= _so.Stats.MaxHeat)
            {
                _currentHeat = _so.Stats.MaxHeat;
                _overheatTimer = 0;
                _isOverheated = true;
            }
        }

        protected void DecreaseHeat()
        {
            if (!_so.CanOverheat()) return;

            var _overheatMultiplier = _isOverheated ? _so.Stats.OverheatDecreaseMultiplier : 1;
            _currentHeat -= _currentHeat > 0 ? _so.Stats.HeatDecreasePerSecond * _overheatMultiplier * Time.deltaTime : 0;
        }

        protected void UpdateOverheatState()
        {
            if (!_so.CanOverheat()) return;

            if (_isOverheated)
            {
                _overheatTimer += _overheatTimer < _so.Stats.OverheatDuration ? Time.deltaTime : 0;

                if (_overheatTimer >= _so.Stats.OverheatDuration)
                {
                    _isOverheated = false;
                }
            }
        }

        #endregion

        public float GetPullTriggerTotalTime()
        {
            return _so.GetPullTriggerTotalTime();
        }

        public float GetTimeUntilAnotherShot()
        {
            return _overheatTimer + _so.GetTimeUntilAnotherShot();
        }

        public string GetId()
        {
            return _so.Id;
        }

        #region AMMO

        private void DecreaseAmmoOnShoot()
        {
            if (_ammoHandler == null) return;

            if (_so.UseMagazine())
                _magazineAmmo -= _so.Stats.AmmoPerShot;
            else
                _ammoHandler.DecreaseAmmo(_so.AmmoSO, _so.Stats.AmmoPerShot);
        }

        public bool HasAmmoToShoot()
        {
            if (_ammoHandler == null) return true;

            return _so.UseMagazine() ? _magazineAmmo >= _so.Stats.AmmoPerShot : _ammoHandler.HasAmmo(_so);
        }

        public string GetAmmoString()
        {
            if (_ammoHandler == null) return $"NULL";
            if (_so.Stats.AmmoPerShot <= 0) return $"-";

            var _reserveAmmo = _ammoHandler.InfiniteAmmo ? 999 : _ammoHandler.GetAmmoAmount(_so.AmmoSO);

            if (_so.UseMagazine())
            {
                return $"{_magazineAmmo}/{_reserveAmmo}";
            }

            return $"{_reserveAmmo}";
        }

        public void ReloadMagazine()
        {
            if (IsMagazineFull()) return;
            if (!_ammoHandler.HasAmmo(_so)) return;
            if (_isHoldingTrigger) return;

            StopAllCoroutines();
            StartCoroutine(Reload_Routine());
            // Play reload animation.
        }

        private IEnumerator Reload_Routine()
        {
            _isReloading = true;
            yield return new WaitForSeconds(1f);
            _isReloading = false;

            var _amountNeeded = Mathf.Abs(_magazineAmmo - _so.Stats.MagazineSize);
            var _amountAvailable = Mathf.Abs(_ammoHandler.GetAmmoAmount(_so.AmmoSO) - _magazineAmmo);
            var _finalAmount = _amountNeeded <= _amountAvailable ? _amountNeeded : _amountAvailable;
            _magazineAmmo += _finalAmount;
            _ammoHandler.DecreaseAmmo(_so.AmmoSO, _finalAmount);
        }

        private bool IsMagazineFull()
        {
            return !_so.UseMagazine() || _magazineAmmo == _so.Stats.MagazineSize;
        }

        private bool IsMagazineEmpty()
        {
            return _so.UseMagazine() && _magazineAmmo == 0;
        }

        #endregion

        public int GetDamage()
        {
            return _so.Stats.Damage;
        }

        public int GetExplosiveDamage()
        {
            return _so.Stats.ExplosiveDamage;
        }

        public int GetPoiseDamage()
        {
            return _so.Stats.PoiseDamage;
        }

        public int GetLastShotDamage()
        {
            return (int)(_so.Stats.Damage * _so.Stats.LastShotMultiplier);
        }

        public float GetCastProjectileMaxDistance()
        {
            return _so.ProjectileStats.MaxCastDistance;
        }

        public virtual void ResetRuntimeValues()
        {
            _nextFire = _so.Stats.FireRate;
            _nextBurst = _so.Stats.BurstRate;
            _chargeTimer = 0f;
            _isCharging = false;
            _isBursting = false;
            _isHoldingTrigger = false;
            _currentSpreadAngle = _so.Stats.BaseSpreadAngle;
            _precisionRecoveryTimer = 0f;
        }
    }
}