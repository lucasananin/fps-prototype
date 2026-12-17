using UnityEngine;

namespace lutilities.Damage
{
    public class HealthPiece : MonoBehaviour
    {
        [SerializeField] AbstractHealth _health = null;
        [SerializeField] float _damageMultiplier = 1;

        public AbstractHealth Health { get => _health; }

        //private void OnValidate()
        //{
        //    _health = transform.root.GetComponent<AbstractHealth>();
        //}

        //private void Awake()
        //{
        //    if (_health == null)
        //        _health = transform.root.GetComponent<AbstractHealth>();

        //    if (_health == null)
        //        _health = transform.GetComponent<AbstractHealth>();
        //}

        public void TakeDamage(DamageInfo _damageInfo)
        {
            //Debug.Log($"{_health.gameObject.name} took {_damageInfo.Amount} damage!", this);
            _damageInfo.MultiplyAmount(_damageMultiplier);
            _health.TakeDamage(_damageInfo);
        }
    }
}
