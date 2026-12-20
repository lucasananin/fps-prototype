using System;
using lutilities.EditorAttributes;
using UnityEngine;
using UnityEngine.Events;

namespace lutilities.Damage
{
    public abstract class AbstractHealth : MonoBehaviour
    {
        [Header("Health")]
        [SerializeField, Min(1f)] protected float _maxHealth = 100f;
        [SerializeField] protected bool _startAtFullHealth = true;
        [SerializeField, ReadOnly] protected float _currentHealth;
        [SerializeField, ReadOnly] protected bool _isDead;

        [Header("Poise")]
        [SerializeField, Min(1f)] protected float _maxPoise = 100f;
        [SerializeField, ReadOnly] protected float _currentPoise;
        [SerializeField, Min(0f)] protected float _poiseRecoveryDelay = 3f;
        [SerializeField, Min(0f)] protected float _poiseRecoveryRate = 25f;
        [SerializeField, ReadOnly] private float _poiseRecoveryTimer;

        [Header("Unity Events")]
        [SerializeField] protected DamageTakenEvent _onDamageTaken = new();
        [SerializeField] protected HealedEvent _onHealed = new();
        [SerializeField] protected UnityEvent _onDied = new();
        [SerializeField] protected HealthChangedEvent _onHealthChanged = new();

        // C# events
        public event UnityAction<AbstractHealth, DamageInfo> DamageTaken;
        public event UnityAction<AbstractHealth, float> Healed;
        public event UnityAction<AbstractHealth> Died;
        public event UnityAction<AbstractHealth, float, float> HealthChanged;

        // Read-only properties
        public float MaxHealth => _maxHealth;
        public float CurrentHealth => _currentHealth;
        public bool IsDead => _isDead;

        public float MaxPoise => _maxPoise;
        public float CurrentPoise => _currentPoise;

        protected virtual void Awake()
        {
            _maxHealth = Mathf.Max(1f, _maxHealth);
            _maxPoise = Mathf.Max(1f, _maxPoise);

            _currentHealth = _startAtFullHealth ? _maxHealth : 0f;
            _currentPoise = _maxPoise;
        }

        protected virtual void Update()
        {
            RecoverPoise();
        }

        public float GetNormalizedHealth()
        {
            return _currentHealth / _maxHealth;
        }

        public float GetNormalizedPoise()
        {
            return _currentPoise / _maxPoise;
        }

        public bool IsAlive()
        {
            return !_isDead;
        }

        public void TakeDamage(DamageInfo damageInfo)
        {
            if (!IsAlive() || damageInfo == null) return;

            float actualDamage = 0f;
            float previousHealth = _currentHealth;

            // Health damage
            if (damageInfo.Amount > 0f)
            {
                _currentHealth = Mathf.Max(0f, _currentHealth - damageInfo.Amount);
                actualDamage = previousHealth - _currentHealth;
            }

            // Poise damage
            bool receivedPoiseDamage = damageInfo.PoiseDamage > 0f;

            if (receivedPoiseDamage)
            {
                ApplyPoiseDamage(damageInfo.PoiseDamage);
            }

            // Ignore attacks that produced no actual damage.
            if (actualDamage <= 0f && !receivedPoiseDamage) return;

            DamageTaken?.Invoke(this, damageInfo);
            _onDamageTaken.Invoke(damageInfo);

            if (actualDamage > 0f)
            {
                HealthChanged?.Invoke(this, previousHealth, _currentHealth);
                _onHealthChanged.Invoke(previousHealth, _currentHealth);
            }

            OnDamageTaken(damageInfo);

            if (_currentHealth <= 0f)
            {
                Die();
            }
        }

        private void ApplyPoiseDamage(float amount)
        {
            _poiseRecoveryTimer = _poiseRecoveryDelay;
            _currentPoise = Mathf.Max(0f, _currentPoise - amount);

            if (_currentPoise <= 0f)
            {
                OnStagger();

                // Restore poise after staggering.
                _currentPoise = _maxPoise;
                _poiseRecoveryTimer = 0f;
            }
        }

        private void RecoverPoise()
        {
            if (_isDead || _currentPoise >= _maxPoise) return;

            if (_poiseRecoveryTimer > 0f)
            {
                _poiseRecoveryTimer -= Time.deltaTime;
                return;
            }

            _currentPoise = Mathf.MoveTowards(_currentPoise, _maxPoise, _poiseRecoveryRate * Time.deltaTime);
        }

        public void Heal(float amount)
        {
            if (!IsAlive() || amount <= 0f) return;

            float previousHealth = _currentHealth;

            _currentHealth = Mathf.Min(_maxHealth, _currentHealth + amount);

            float actualHealing = _currentHealth - previousHealth;

            if (actualHealing <= 0f) return;

            Healed?.Invoke(this, actualHealing);
            _onHealed.Invoke(actualHealing);
            HealthChanged?.Invoke(this, previousHealth, _currentHealth);
            _onHealthChanged.Invoke(previousHealth, _currentHealth);
            OnHealed(actualHealing);
        }

        public void Kill()
        {
            if (!IsAlive()) return;

            float previousHealth = _currentHealth;
            _currentHealth = 0f;

            if (previousHealth > 0f)
            {
                HealthChanged?.Invoke(this, previousHealth, _currentHealth);
                _onHealthChanged.Invoke(previousHealth, _currentHealth);
            }

            Die();
        }

        private void Die()
        {
            if (_isDead) return;

            _isDead = true;

            Died?.Invoke(this);
            _onDied.Invoke();

            OnDied();
        }

        // Extension points for derived classes
        protected virtual void OnDamageTaken(DamageInfo damageInfo) { }
        protected virtual void OnHealed(float amount) { }
        protected virtual void OnStagger() { }
        protected virtual void OnDied() { }
    }

    // UnityEvent types for Inspector serialization
    [Serializable]
    public class DamageTakenEvent : UnityEvent<DamageInfo> { }

    [Serializable]
    public class HealedEvent : UnityEvent<float> { }

    [Serializable]
    public class HealthChangedEvent : UnityEvent<float, float> { }
}
