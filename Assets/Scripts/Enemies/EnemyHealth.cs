using BaseEntity;
using StatSystem;
using UnityEngine;

namespace Enemies
{
    public class EnemyHealth : EntityHealth
    {
        private Enemy _enemy;

        protected override void Awake()
        {
            base.Awake();
            
            this._enemy = this.GetComponent<Enemy>();
        }

        public override bool TakeDamage(PhysicalDamage physicalDamage, ElementalDamage elementalDamage, Transform attacker)
        {
            var canTakeDamage = base.TakeDamage(physicalDamage, elementalDamage, attacker);

            if (this.IsDead || physicalDamage.Damage <= 0f || !canTakeDamage) return false;
            
            this._enemy.RecordDamage(attacker);
            
            return true;
        }
    }
}
