using System.Collections.Generic;
using UnityEngine;

namespace FPS
{
    public class AiWeaponHandler : AbstractWeaponHandler
    {
        private void Awake()
        {
            if (_weaponsList.Count <= 0) return;

            //var _initInfo = new WeaponInitInfo(_entitySource, null, null, _aimMask, _maxAimDistance);
            //_currentWeapon = _weaponsList[_currentWeaponIndex];
            //_currentWeapon.Init(_initInfo);
        }

        public void Shoot()
        {
            Debug.Log($"SHOOT!");
        }
    }
}
