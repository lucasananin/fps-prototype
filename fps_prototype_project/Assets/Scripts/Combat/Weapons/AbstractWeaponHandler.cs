using System.Collections.Generic;
using UnityEngine;

namespace FPS
{
    public abstract class AbstractWeaponHandler : MonoBehaviour
    {
        [SerializeField] protected AbstractEntity _entitySource = null;
        [SerializeField] protected List<WeaponBehaviour> _weaponsList = null;

        protected WeaponBehaviour _currentWeapon = null;
        protected int _currentWeaponIndex = 0;
    }
}
