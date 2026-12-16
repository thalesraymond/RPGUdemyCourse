using System;
using BaseEntity;
using PlayerStateMachine;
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

        public override bool TakeDamage(float damage, Transform attacker)
        {
            var canTakeDamage = base.TakeDamage(damage, attacker);

            if (this.IsDead || damage <= 0f || !canTakeDamage) return false;
            
            this._enemy.RecordDamage(attacker);
            
            return true;
        }
    }
}
