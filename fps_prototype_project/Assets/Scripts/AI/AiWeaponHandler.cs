using System.Collections.Generic;
using UnityEngine;

namespace FPS
{
    public class AiWeaponHandler : AbstractWeaponHandler
    {
        private void Awake()
        {
            _currentWeapon = _weaponsList[_currentWeaponIndex];
        }

        public void Shoot()
        {
            Debug.Log($"SHOOT!");
        }
    }
}
