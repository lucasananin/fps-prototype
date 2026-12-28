using lutilities.Damage;
using UnityEngine;

namespace FPS
{
    public class RbFallDamage : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] AbstractHealth _health = null;
        [SerializeField] private Rigidbody _rigidbody;

        [Header("Damage Settings")]
        [SerializeField] private float _minimumFallVelocity = 10f;
        [SerializeField] private float _damageMultiplier = 5f;
        [SerializeField] private float _maximumDamage = 100f;

        private float _highestFallVelocity;
        private bool _wasGrounded;

        private void Awake()
        {
            if (_health)
                _health.GetComponent<AbstractHealth>();
        }

        private void Update()
        {
            bool isGrounded = IsGrounded();

            if (!isGrounded)
            {
                _wasGrounded = false;

                float downwardVelocity = -_rigidbody.linearVelocity.y;

                if (downwardVelocity > _highestFallVelocity)
                    _highestFallVelocity = downwardVelocity;
            }
            else if (!_wasGrounded)
            {
                ApplyFallDamage();
                _highestFallVelocity = 0f;
            }

            _wasGrounded = isGrounded;
        }

        private bool IsGrounded()
        {
            return Physics.Raycast(
                transform.position,
                Vector3.down,
                1.1f
            );
        }

        private void ApplyFallDamage()
        {
            if (_highestFallVelocity < _minimumFallVelocity)
                return;

            float damage = (_highestFallVelocity - _minimumFallVelocity)
                           * _damageMultiplier;

            damage = Mathf.Min(damage, _maximumDamage);

            var _damageInfo = new DamageInfo(damage);
            _health.TakeDamage(_damageInfo);
        }
    }
}
