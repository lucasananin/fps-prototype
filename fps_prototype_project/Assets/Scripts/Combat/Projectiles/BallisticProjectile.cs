using System.Collections.Generic;
using lutilities.Damage;
using lutilities.General;
using UnityEngine;

namespace FPS
{
    public class BallisticProjectile : AbstractProjectile
    {
        //[SerializeField] Vector3 _defaultVelocity = default;
        //[SerializeField] float _accelerationTime = 0f;
        [SerializeField] float _moveSpeed = 0f;

        [Header("// Ballistic - Properties")]
        [SerializeField] Rigidbody _rb = null;
        [SerializeField] SphereCollider _dummyCollider = null;

        private readonly RaycastHit[] _results = new RaycastHit[9];
        private Vector3 _velocity;
        private Vector3 _muzzlePosition = default;

        private static readonly IComparer<RaycastHit> _distanceComparer = Comparer<RaycastHit>.Create((a, b) => a.distance.CompareTo(b.distance));

        private void Awake()
        {
            if (_rb == null)
                _rb = GetComponent<Rigidbody>();
            if (_dummyCollider == null)
                _dummyCollider = GetComponent<SphereCollider>();

            _dummyCollider.enabled = false;
        }

        private void FixedUpdate()
        {
            //CheckAcceleration();
            CheckDestroyTime();
            CheckCollisions();
        }

        private void CheckCollisions()
        {
            if (_stats.UseGravity)
                _velocity += _stats.GravityMultiplier * Time.fixedDeltaTime * Physics.gravity;

            var _displacement = _velocity * Time.fixedDeltaTime;
            var _origin = transform.position;
            var _hits = Physics.SphereCastNonAlloc(_origin, _dummyCollider.radius, _displacement.normalized,
                _results, _displacement.magnitude, _so.LayerMask, _triggerInteraction);
            var _nextPosition = _rb.position + _displacement;

            //if (_hits > 1)
            //    CollectionMethods.SortByDistance(_results, transform.position, hit => hit.collider == null ? Vector3.positiveInfinity : hit.point);

            if (_hits > 1) System.Array.Sort(_results, 0, _hits, _distanceComparer);

            for (int i = 0; i < _hits; i++)
            {
                //var _raycastHit = _results[i];
                var _raycastHit = FixOverlapHit(_results[i], _origin);
                var _colliderHit = _raycastHit.collider;

                if (HasHitSource(_colliderHit.gameObject)) continue;
                if (_colliderHit.TryGetComponent(out HealthPiece _healthPiece) && !HasDamageableTag(_colliderHit.gameObject)) continue;

                AbstractHealth _mainHealth = null;
                if (_healthPiece != null) _mainHealth = _healthPiece.Health;
                if (_mainHealth != null && _healthsHit.Contains(_mainHealth)) continue;

                //if (_raycastHit.point == Vector3.zero) _raycastHit.point = transform.position;

                if (HasChanceToToBounce() && _healthPiece == null)
                {
                    TryBounce(_raycastHit);

                    if (HasReacheMaxBounceCount())
                    {
                        DestroyThis();
                    }

                    break;
                }
                else
                {
                    if (_mainHealth != null) _healthsHit.Add(_mainHealth);

                    TryDamage(_healthPiece, _raycastHit, CalculateHitDistance(_raycastHit.point));
                    SendRaycastHitEvent(_raycastHit);
                    IncreasePierceCount();

                    if (HasReachedMaxPierceCount() || _healthPiece == null)
                    {
                        DestroyThis();
                        break;
                    }
                }
            }

            // Face the direction of travel (via the Rigidbody, not the transform)
            if (_velocity.sqrMagnitude > 0.0001f)
                _rb.MoveRotation(Quaternion.LookRotation(_velocity.normalized, Vector3.up));

            _rb.MovePosition(_nextPosition);
        }

        public override void Init(ShootInfo _newShootModel)
        {
            base.Init(_newShootModel);
            //_speedMultiplier = Random.Range(_stats.MoveSpeedRange.x, _stats.MoveSpeedRange.y);
            _muzzlePosition = transform.position;
            _moveSpeed = _stats.MoveSpeed;
            _velocity = transform.forward * _moveSpeed;
            //UpdateScale();
            //InitAccelerationParameters();
        }

        private void TryBounce(RaycastHit _raycastHit)
        {
            var _dot = Vector3.Dot(_velocity.normalized, _raycastHit.normal);
            var _hasHitAnOppositeNormal = _dot < 0;

            if (_hasHitAnOppositeNormal)
            {
                SendRaycastHitEvent(_raycastHit);
                Reflect(_raycastHit);
            }
        }

        private void Reflect(RaycastHit _raycastHit)
        {
            _velocity = Vector3.Reflect(_velocity, _raycastHit.normal) * _stats.BounceEnergyKept;
            transform.rotation = Quaternion.LookRotation(_velocity.normalized, Vector3.up);
            IncreaseBounceCount();
        }

        private float CalculateHitDistance(Vector3 _hitPoint)
        {
            return _shootInfo.WeaponSource.SO.Stats.UseDistanceBonus ? (_hitPoint - _muzzlePosition).magnitude : 1;
        }

        /// <summary>
        /// SphereCast returns point = (0,0,0) and distance = 0 when the sphere starts
        /// overlapping a collider. Replace it with a usable point.
        /// </summary>
        private static RaycastHit FixOverlapHit(RaycastHit hit, Vector3 origin)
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

        //private void UpdateScale()
        //{
        //    _renderTransform.localScale *= _stats.ScaleMultiplier;
        //    _dummyCollider.radius *= _stats.ScaleMultiplier;
        //}

        //private void InitAccelerationParameters()
        //{
        //    _defaultVelocity = _rb.linearVelocity;
        //    _accelerationTime = 0f;
        //}

        //private void CheckAcceleration()
        //{
        //    if (_stats.UseAccelerationCurve)
        //    {
        //        _accelerationTime += Time.fixedDeltaTime * _stats.AcelerationMultiplier;
        //        float _curveValue = _stats.AccelerationCurve.Evaluate(_accelerationTime);

        //        Vector3 _newVelocity = _stats.InvertAcceleration ?
        //            Vector3.Lerp(Vector2.zero, _defaultVelocity, _curveValue) :
        //            Vector3.Lerp(_defaultVelocity, Vector2.zero, _curveValue);

        //        _rb.linearVelocity = _newVelocity;
        //    }

        //    if (_rb.linearVelocity == Vector3.zero && _stats.DestroyOnStop)
        //    {
        //        DestroyByStop();
        //    }
        //}

        //public float GetAccelerationCurveValue()
        //{
        //    return _stats.AccelerationCurve.Evaluate(_accelerationTime);
        //}
    }
}
