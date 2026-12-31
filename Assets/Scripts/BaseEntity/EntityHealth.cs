using System;
using SharedBehavioursInterfaces;
using StatSystem;
using UnityEngine;
using Random = UnityEngine.Random;

namespace BaseEntity
{
    public class EntityHealth : MonoBehaviour, IDamageable
    {
        private EntityVFX _entityVFX;
        private Entity _entity;
        private EntityStats _entityStats;
        
        [SerializeField] private float currentHealth;

        public float CurrentHealth
        {
            get => this.currentHealth;
            private set
            {
                this.currentHealth = Mathf.Clamp(value, 0f, this._entityStats.GetMaxHealth());
                this.OnHealthChanged?.Invoke(this.currentHealth, this._entityStats.GetMaxHealth());
            }
        }

        public float HealthRatio
        {
            get
            {
                if (this._entityStats.GetMaxHealth() <= 0f)
                    return 0f;

                return this.CurrentHealth / this._entityStats.GetMaxHealth();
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
            this._entityStats = this.GetComponent<EntityStats>();
        
            this.CurrentHealth = this._entityStats.GetMaxHealth();
            
            if(this._entityVFX == null)
                throw new MissingComponentException("EntityVFX");
        }
        

        public virtual bool TakeDamage(PhysicalDamage physicalDamage, ElementalDamage elementalDamage, Transform attacker)
        {
            if (this.IsDead)
                return false;

            if (this.AttackEvaded())
                return false;
            
            var attackerStats = attacker.GetComponent<EntityStats>();
            var armorReduction = attackerStats != null ? attackerStats.GetArmorReduction() : 0f;
            
            var mitigation = this._entityStats.GetArmorMitigation(armorReduction);
            
            var realDamage = physicalDamage.Damage * (1 - mitigation);

            Debug.Log($"ElementalDamage: {elementalDamage.Damage}");

            this._entityVFX.PlayOnDamageVFX();

            this.ReduceHealth(realDamage);
        
            var isHeavyDamage = this.IsHeavyDamage(realDamage);

            if (!this.IsDead)
            {
                this._entity.ReceiveKnockback(
                    this.CalculateKnockbackPower(attacker, isHeavyDamage),
                    this.CalculateKnockbackDuration(isHeavyDamage));
            }

            return true;
        }

        private bool AttackEvaded() => Random.Range(0f, 100f) < this._entityStats.GetEvasion();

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
    
        private bool IsHeavyDamage(float damage) => damage / this._entityStats.GetMaxHealth() >= this.heavyDamageThreshold;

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