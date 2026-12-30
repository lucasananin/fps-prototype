using System.Collections;
using System.Collections.Generic;
using lutilities.Damage;
using UnityEngine;
using UnityEngine.Events;

namespace FPS
{
    public abstract class AbstractProjectile : MonoBehaviour
    {
        [Header("// Debug")]
        [SerializeField] protected ShootInfo _shootInfo = null;
        [SerializeField] protected ProjectileSO _so = null;
        [SerializeField] protected ProjectileStats _stats = null;
        [SerializeField] protected float _timeUntilDestroy = 0f;
        [SerializeField] protected float _destroyTimer = 0f;
        [SerializeField] protected int _pierceCount = 0;
        [SerializeField] protected int _bounceCount = 0;
        //[SerializeField] protected List<string> _tagsList = null;

        protected readonly Collider[] _explosionResults = new Collider[99];
        protected readonly RaycastHit[] _obstacleResults = new RaycastHit[99];
        protected QueryTriggerInteraction _triggerInteraction = QueryTriggerInteraction.Collide;
        protected List<AbstractHealth> _healthsHit = new();
        protected List<AbstractHealth> _healthsExploded = new();
        //private readonly List<AbstractEntity> _entitiesFound = new();

        public event UnityAction<ShootInfo> OnInit = null;
        public event UnityAction<RaycastHit> OnRaycastHit = null;
        public event UnityAction OnDestroy_TimerEnd = null;
        public event UnityAction OnDestroy_Stop = null;
        public event UnityAction OnExplode = null;

        //const string PROJECTILE_TAG = "Projectile";

        public ShootInfo ShootModel { get => _shootInfo; }
        public ProjectileStats Stats { get => _stats; }
        public float TimeUntilDestroy { get => _timeUntilDestroy; }

        public virtual void Init(ShootInfo _shootInfoValue)
        {
            _shootInfo = _shootInfoValue;
            _so = _shootInfoValue.ProjectileSO;
            _stats = _shootInfoValue.WeaponSource.SO.ProjectileStats;
            _healthsHit.Clear();
            _healthsExploded.Clear();
            //UpdateTagsList();
            SetDestroyTimer();
            //TryAutoRotate();
        }

        protected void SendInitEvent()
        {
            OnInit?.Invoke(_shootInfo);
        }

        protected void SendRaycastHitEvent(RaycastHit _value)
        {
            OnRaycastHit?.Invoke(_value);
        }

        protected void CheckDestroyTime()
        {
            _destroyTimer += Time.fixedDeltaTime;

            if (_destroyTimer >= _timeUntilDestroy)
            {
                DestroyByTime();
            }
        }

        protected void SetDestroyTimer()
        {
            _timeUntilDestroy = Random.Range(_stats.DestroyTimeRange.x, _stats.DestroyTimeRange.y);
            _destroyTimer = 0f;
        }

        public void Explode()
        {
            Explode(transform.position);
        }

        public void Explode(Vector3 _point)
        {
            int _hits = Physics.OverlapSphereNonAlloc(_point, _stats.ExplosionRadius, _explosionResults, _so.LayerMask);
            float _halfRadius = _stats.ExplosionRadius * 0.5f;

            for (int i = 0; i < _hits; i++)
            {
                var _colliderHit = _explosionResults[i];

                //if (!_stats.CanDamageSource && HasHitSource(_colliderHit.gameObject)) continue;
                if (!_colliderHit.TryGetComponent(out HealthPiece _healthPiece)) continue;

                AbstractHealth _mainHealth = null;
                if (_healthPiece != null) _mainHealth = _healthPiece.Health;
                if (_mainHealth != null && _healthsExploded.Contains(_mainHealth)) continue;
                if (_mainHealth != null) _healthsExploded.Add(_mainHealth);

                float _damageMultiplier = 1f;
                float _halfValue = 0.5f;

                // 1. Far away: beyond half the radius -> half damage
                Vector3 _closestPoint = _colliderHit.ClosestPoint(_point);
                float _distance = Vector3.Distance(_point, _closestPoint);
                if (_distance > _halfRadius)
                    _damageMultiplier *= _halfValue;

                // 2. Obstacle between -> half damage
                if (HasObstacleBetween(_point, _colliderHit.transform.position))
                    _damageMultiplier *= _halfValue;

                // 2. Hit himself -> half damage
                if (HasHitSource(_shootInfo.SourceEntity.gameObject))
                    _damageMultiplier *= _halfValue;

                var _instigator = _shootInfo.SourceEntity.gameObject;
                var _damage = _shootInfo.GetExplosiveDamage() * GetAllyMultiplier(_healthPiece) * _damageMultiplier;
                var _poiseDamage = _shootInfo.GetPoiseDamage();
                var _hitDirection = (_colliderHit.transform.position - transform.position).normalized;
                var _damageInfo = new DamageInfo(_damage, gameObject, _instigator, _closestPoint, _hitDirection, _poiseDamage);
                _healthPiece.TakeDamage(_damageInfo);
            }

            OnExplode?.Invoke();
        }

        private bool HasObstacleBetween(Vector3 _origin, Vector3 _targetPoint)
        {
            var _vector = _targetPoint - _origin;
            var _rayHitCount = Physics.RaycastNonAlloc(_origin, _vector.normalized, _obstacleResults, _vector.magnitude, _so.ObstacleLayerMask);
            bool _hitObstacle = _rayHitCount > 0;
            return _hitObstacle;
        }

        protected void TryDamage(HealthPiece _healthPiece, RaycastHit _raycastHit, float _hitDistance)
        {
            if (_healthPiece == null) return;

            var _instigator = _shootInfo.SourceEntity.gameObject;
            var _damage = _shootInfo.GetDamage(_hitDistance) * GetAllyMultiplier(_healthPiece);
            var _poiseDamage = _shootInfo.GetPoiseDamage();
            var _damageInfo = new DamageInfo(_damage, gameObject, _instigator, _raycastHit.point, transform.forward, _poiseDamage);
            _healthPiece.TakeDamage(_damageInfo);
        }

        private float GetAllyMultiplier(HealthPiece _healthPiece)
        {
            if (_healthPiece.Health.TryGetComponent(out AbstractEntity _entity))
            {
                return _entity.Faction == _shootInfo.SourceEntity.Faction ? 0 : 1;
            }

            return 1;
        }

        //private void TryAutoRotate()
        //{
        //    var _so = _projectileSO;

        //    if (!_stats.CanAutoAim) return;

        //    _entitiesFound.Clear();
        //    var _myPosition = transform.position;
        //    var _hits = Physics.OverlapSphereNonAlloc(_myPosition, _stats.AutoAimDistance, _explosionResults, _so.EntityLayerMask);

        //    for (int i = 0; i < _hits; i++)
        //    {
        //        var _colliderHit = _explosionResults[i];

        //        if (HasHitSource(_colliderHit.gameObject)) continue;

        //        if (_colliderHit.TryGetComponent(out AbstractEntity _entity))
        //        {
        //            _entitiesFound.Add(_entity);
        //        }
        //    }

        //    _entitiesFound = GeneralMethods.OrderListByDistance(_entitiesFound, _myPosition);

        //    int _count = _entitiesFound.Count;

        //    for (int i = 0; i < _count; i++)
        //    {
        //        var _entityPosition = _entitiesFound[i].transform.position;
        //        var _angle = GeneralMethods.CalculateAngle(_entityPosition, transform);

        //        if (_angle < _stats.AutoAimAngle / 2f)
        //        {
        //            transform.rotation = GeneralMethods.GetLookRotation(_myPosition, _entityPosition);
        //            break;
        //        }
        //    }
        //}

        public float GetExplosionRadius()
        {
            return _stats.ExplosionRadius;
        }

        public void IncreasePierceCount()
        {
            _pierceCount++;
        }

        public void IncreaseBounceCount()
        {
            _bounceCount++;
        }

        //protected void UpdateTagsList()
        //{
        //    _tagsList.Clear();
        //    _tagsList.AddRange(_shootInfo.EntitySource.GetDamageableTags());

        //    //if (_stats.CanDamageProjectiles)
        //    //    _tagsList.Add(PROJECTILE_TAG);
        //}

        protected bool HasReachedMaxPierceCount()
        {
            return _pierceCount >= _stats.MaxPierceCount;
        }

        protected bool HasReacheMaxBounceCount()
        {
            return _bounceCount >= _stats.MaxBounces + 1;
        }

        public bool HasHitSource(GameObject _gameobjectHit)
        {
            var _source = _shootInfo.SourceEntity;
            return _gameobjectHit == _source.gameObject
                || _gameobjectHit.transform.IsChildOf(_source.transform);
        }

        public AbstractEntity GetSource()
        {
            return _shootInfo.SourceEntity;
        }

        //public bool HasDamageableTag(GameObject _gameObjectHit)
        //{
        //    return GeneralMethods.HasAvailableTag(_gameObjectHit, _tagsList);
        //}

        //public bool HasBounceTag(GameObject _gameObjectHit)
        //{
        //    return GeneralMethods.HasAvailableTag(_gameObjectHit, _stats.BounceTags.GetTags());
        //}

        //public bool HasBlockPierceTag(GameObject _gameObjectHit)
        //{
        //    return GeneralMethods.HasAvailableTag(_gameObjectHit, _stats.BlockPierceTags.GetTags());
        //}

        public float GetExplodeTimeNormalized()
        {
            return Mathf.InverseLerp(0, _timeUntilDestroy, _destroyTimer);
        }

        protected IEnumerator DestroyRoutine()
        {
            yield return new WaitForSeconds(_timeUntilDestroy);
            DestroyByTime();
        }

        public void DestroyByTime()
        {
            OnDestroy_TimerEnd?.Invoke();
            DestroyThis();
        }

        public void DestroyByStop()
        {
            OnDestroy_Stop?.Invoke();
            DestroyThis();
        }

        public void DestroyThis()
        {
            Destroy(gameObject);
        }

        public bool HasChanceToToBounce()
        {
            return Random.Range(0, 100) < _stats.BounceChance;
        }

        protected static readonly IComparer<RaycastHit> _distanceComparer = Comparer<RaycastHit>.Create((a, b) => a.distance.CompareTo(b.distance));

        /// <summary>
        /// SphereCast returns point = (0,0,0) and distance = 0 when the sphere starts
        /// overlapping a collider. Replace it with a usable point.
        /// </summary>
        protected static RaycastHit FixOverlapHit(RaycastHit hit, Vector3 origin)
        {
            if (hit.distance > 0f || hit.point != Vector3.zero)
                return hit; // normal hit, nothing to fix

            var col = hit.collider;
            Vector3 point = origin;

            // ClosestPoint only works on primitives and convex mesh colliders
            bool supportsClosestPoint =
                col is BoxCollider || col is SphereCollider || col is CapsuleCollider ||
                (col is MeshCollider mc && mc.convex);

            if (supportsClosestPoint)
                point = col.ClosestPoint(origin);

            hit.point = point; // RaycastHit.point has a setter
            return hit;
        }
    }
}