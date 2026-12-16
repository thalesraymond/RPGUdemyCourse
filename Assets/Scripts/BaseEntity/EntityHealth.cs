using System;
using SharedBehavioursInterfaces;
using UnityEngine;

namespace BaseEntity
{
    public class EntityHealth : MonoBehaviour, IDamageable
    {
        private EntityVFX _entityVFX;
        private Entity _entity;
    
        [SerializeField] protected float maxHealth = 100f;
        [SerializeField] private float currentHealth;
        
        public float MaxHealth => this.maxHealth;

        public float CurrentHealth
        {
            get => this.currentHealth;
            private set
            {
                this.currentHealth = Mathf.Clamp(value, 0f, this.maxHealth);
                this.OnHealthChanged?.Invoke(this.currentHealth, this.maxHealth);
            }
        }

        public float HealthRatio
        {
            get
            {
                if (this.MaxHealth <= 0f)
                    return 0f;

                return this.CurrentHealth / this.MaxHealth;
            }
        }
        
        [SerializeField] protected bool isDead;
    
        public event Action OnDied;
        public bool IsDead => this.isDead;
        public event Action<float,float> OnHealthChanged; // Current and Max Health
    
        [Header("On Damage Knockback")]
        [SerializeField] protected Vector2 knockbackPower = new(1.5f, 2.5f);
        [SerializeField] protected float knockbackDuration = 0.2f;
        [SerializeField] private Vector2 heavyKnockbackPower = new(7, 7);
        [SerializeField] private float heavyKnockbackDuration = 0.5f;
    
        [Header("On Heavy Damage")]
        [SerializeField] protected float heavyDamageThreshold = 0.3f;

        protected virtual void Awake()
        {
            this._entityVFX = this.GetComponent<EntityVFX>();
            this._entity = this.GetComponent<Entity>();
        
            this.CurrentHealth = this.maxHealth;
            if(this._entityVFX == null)
                throw new MissingComponentException("EntityVFX");
        }
        

        public virtual bool TakeDamage(float damage, Transform attacker)
        {
            if (this.IsDead)
                return false;
        
            this._entityVFX.PlayOnDamageVFX();

            this.ReduceHealth(damage);
        
            var isHeavyDamage = this.IsHeavyDamage(damage);

            if (!this.IsDead)
            {
                this._entity.ReceiveKnockback(
                    this.CalculateKnockbackPower(attacker, isHeavyDamage),
                    this.CalculateKnockbackDuration(isHeavyDamage));
            }

            return true;
        }

        private Vector2 CalculateKnockbackPower(Transform attacker, bool isHeavyDamage)
        {
            var direction = this.transform.position.x > attacker.position.x
                ? 1
                : -1;
        
            var adjustedKnockback = isHeavyDamage ? this.heavyKnockbackPower : this.knockbackPower;

            adjustedKnockback.x *= direction;
        
            return adjustedKnockback;
        }
    
        private float CalculateKnockbackDuration(bool isHeavyDamage) => isHeavyDamage 
            ? this.heavyKnockbackDuration 
            : this.knockbackDuration;
    
        private bool IsHeavyDamage(float damage) => damage / this.maxHealth >= this.heavyDamageThreshold;

        private void ReduceHealth(float damage)
        {
            this.CurrentHealth -= damage;
            if (this.CurrentHealth <= 0) this.Die();
        }

        private void Die()
        {
            if (this.isDead)
                return;

            this.isDead = true;
            Debug.Log("Entity died.");
            this.OnDied?.Invoke();
        }
    }
}