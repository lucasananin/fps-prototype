using lutilities.Damage;
using UnityEngine;

namespace FPS
{
    public class PlayerFallDamage : MonoBehaviour
    {
        [Header("Damage Settings")]
        [SerializeField, Min(0f)] private float _minimumFallVelocity = 15f;
        [SerializeField, Min(0f)] private float _damageMultiplier = 5f;
        [SerializeField, Min(0f)] private float _maximumDamage = 100f;

        private PlayerMovement _playerMovement;
        private AbstractHealth _health = null;
        private float _highestFallVelocity;
        private bool _wasGrounded;

        private void Awake()
        {
            _playerMovement = GetComponent<PlayerMovement>();
            _health = GetComponent<AbstractHealth>();
            _wasGrounded = _playerMovement.IsGrounded;
        }

        private void Update()
        {
            bool isGrounded = _playerMovement.IsGrounded;

            if (!isGrounded)
            {
                float downwardVelocity = -_playerMovement.Velocity.y;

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

        private void ApplyFallDamage()
        {
            if (_highestFallVelocity <= _minimumFallVelocity)
                return;

            float damage = (_highestFallVelocity - _minimumFallVelocity)
                           * _damageMultiplier;

            damage = Mathf.Min(damage, _maximumDamage);

            var _damageInfo = new DamageInfo(damage);
            _health.TakeDamage(_damageInfo);
        }
    }
}
