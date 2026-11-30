using UnityEngine;

namespace lutilities.Damage
{
    public class HealthPiece : MonoBehaviour
    {
        [SerializeField] AbstractHealth _health = null;

        public AbstractHealth Health { get => _health; }

        private void OnValidate()
        {
            _health = transform.root.GetComponent<AbstractHealth>();
        }

        private void Awake()
        {
            if (_health == null)
                _health = transform.root.GetComponent<AbstractHealth>();
        }

        public void TakeDamage(DamageInfo _damageInfo)
        {
            //Debug.Log($"{name} took {_damageInfo.Amount} damage!", this);
            _health.TakeDamage(_damageInfo);
        }
    }
}
