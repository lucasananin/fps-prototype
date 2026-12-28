using lutilities.Damage;
using UnityEngine;

namespace FPS
{
    public class PlayerFallDamage : MonoBehaviour
    {
        [Header("Fall Requirements")]
        [SerializeField, Min(0f)] private float _minimumFallHeight = 4f;
        [SerializeField, Min(0f)] private float _minimumFallVelocity = 15f;

        [Header("Damage Settings")]
        [SerializeField, Min(0f)] private float _damageMultiplier = 5f;
        [SerializeField, Min(0f)] private float _maximumDamage = 100f;

        private PlayerMovement _playerMovement;
        private AbstractHealth _health;
        private float _highestFallVelocity;
        private float _highestFallPosition;
        private bool _wasGrounded;
        private bool _isFalling;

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
                if (!_isFalling)
                {
                    _highestFallPosition = transform.position.y;
                    _highestFallVelocity = 0f;
                    _isFalling = true;
                }

                float downwardVelocity = -_playerMovement.Velocity.y;

                if (downwardVelocity > _highestFallVelocity)
                    _highestFallVelocity = downwardVelocity;

                if (transform.position.y > _highestFallPosition)
                    _highestFallPosition = transform.position.y;
            }
            else if (!_wasGrounded && _isFalling)
            {
                ApplyFallDamage();
                ResetFallData();
            }

            _wasGrounded = isGrounded;
        }

        private void ApplyFallDamage()
        {
            float fallHeight = _highestFallPosition - transform.position.y;

            if (fallHeight < _minimumFallHeight)
                return;

            if (_highestFallVelocity < _minimumFallVelocity)
                return;

            float damage = (_highestFallVelocity - _minimumFallVelocity)
                           * _damageMultiplier;

            damage = Mathf.Min(damage, _maximumDamage);
            var _damageInfo = new DamageInfo(damage);
            _health.TakeDamage(_damageInfo);
        }

        private void ResetFallData()
        {
            _highestFallVelocity = 0f;
            _highestFallPosition = 0f;
            _isFalling = false;
        }
    }
}
