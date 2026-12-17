using System.Collections.Generic;
using UnityEngine;

namespace FPS
{
    public class AiWeaponHandler : AbstractWeaponHandler
    {
        [Header("// AI - PROPERTIES")]
        [SerializeField] Transform _aim = null;
        [SerializeField] Vector3 _aimOffset = Vector3.up;
        [SerializeField] bool _debug = false;
        [SerializeField] LineRenderer _line = null;

        private EnemyDetector _detector = null;

        private void Awake()
        {
            _detector = GetComponent<EnemyDetector>();
            _line.useWorldSpace = true;

            if (_weaponsList.Count <= 0) return;

            var _initInfo = new WeaponInitInfo(_entitySource, null, _aim, _aimMask, _maxAimDistance);
            _currentWeapon = _weaponsList[_currentWeaponIndex];
            _currentWeapon.Init(_initInfo);
        }

        private void LateUpdate()
        {
            if (_detector.CurrentTarget != null)
            {
                var _targetPosition = _detector.CurrentTarget.transform.position + _aimOffset;
                _aim.LookAt(_targetPosition);
                DebugLine(_targetPosition);
            }
        }

        public void Shoot()
        {
            //_currentWeapon.Shoot();
            Debug.Log($"SHOOT!");
        }

        private void DebugLine(Vector3 _endPosition)
        {
            if (_line == null) return;

            _line.gameObject.SetActive(_debug);

            if (!_debug) return;

            _line.SetPosition(0, _aim.position);
            _line.SetPosition(1, _endPosition);
        }
    }
}
