using System.Collections.Generic;
using lutilities.Damage;
using lutilities.General;
using UnityEngine;
using UnityEngine.Events;

namespace FPS
{
    public class HitscanProjectile : AbstractProjectile
    {
        [Header("// Hitscan - Properties")]
        [SerializeField] SphereCollider _dummyCollider = null;

        private readonly RaycastHit[] _results = new RaycastHit[9];
        private readonly List<RaycastHit> _hitsList = new();

        public event UnityAction<List<RaycastHit>> OnCastEnd = null;

        private void Awake()
        {
            if (_dummyCollider == null)
                _dummyCollider = GetComponent<SphereCollider>();

            _dummyCollider.enabled = false;
        }

        public override void Init(ShootInfo _newShootModel)
        {
            base.Init(_newShootModel);

            int _hits = Physics.SphereCastNonAlloc(transform.position, _dummyCollider.radius, transform.forward,
                _results, _stats.MaxCastDistance, _so.LayerMask, _triggerInteraction);

            if (_hits > 1)
                CollectionMethods.SortByDistance(_results, transform.position, hit => hit.collider == null ? Vector3.positiveInfinity : hit.point);

            for (int i = 0; i < _hits; i++)
            {
                var _raycastHit = _results[i];
                var _colliderHit = _raycastHit.collider;

                if (HasHitSource(_colliderHit.gameObject)) continue;
                if (_colliderHit.TryGetComponent(out HealthPiece _healthPiece) && !HasDamageableTag(_colliderHit.gameObject)) continue;

                AbstractHealth _mainHealth = null;
                if (_healthPiece != null) _mainHealth = _healthPiece.Health;
                if (_mainHealth != null && _healthsHit.Contains(_mainHealth)) continue;
                if (_mainHealth != null) _healthsHit.Add(_mainHealth);

                TryDamage(_healthPiece, _raycastHit, _raycastHit.distance);

                _hitsList.Add(_raycastHit);
                SendRaycastHitEvent(_raycastHit);
                IncreasePierceCount();

                if (HasReachedMaxPierceCount() || _healthPiece == null)
                {
                    break;
                }
            }

            OnCastEnd?.Invoke(_hitsList);
            StartCoroutine(DestroyRoutine());
        }
    }
}