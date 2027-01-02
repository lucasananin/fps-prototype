using UnityEngine;

namespace FPS
{
    public class AmmoPickUp : AbstractTrigger
    {
        [Header("// AMMO - PROPERTIES")]
        [SerializeField] AmmoSO _so = null;
        [SerializeField, Range(0, 100)] int _amount = 10;

        public override void OnTriggerEnter_(Collider other)
        {
            base.OnTriggerEnter_(other);

            if (other.TryGetComponent(out AmmoHandler handler))
            {
                handler.RestoreAmmo(_so, _amount);
            }
        }
    }
}
