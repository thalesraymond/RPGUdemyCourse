using SharedBehavioursInterfaces;
using StatSystem;
using UnityEngine;

namespace BaseEntity
{
    public class EntityCombat : MonoBehaviour
    {
        private EntityVFX _entityVFX;
        
        private EntityStats _entityStats;
    
        [Header("TargetDetection")]
        [SerializeField] private Transform targetCheck;
        [SerializeField] private float targetCheckRadius;
        [SerializeField] private LayerMask targetLayer;
        
        protected Transform AttackerTransform { get; private set; }

        protected virtual void Awake()
        {
            this.AttackerTransform = this.transform;
            this._entityVFX = this.GetComponent<EntityVFX>();
            this._entityStats = this.GetComponent<EntityStats>();   
        }

        public void PerformAttack()
        {
            var targetColliders = this.GetDetectedColliders();
            foreach (var targetCollider in targetColliders)  
            {
                var damageable = targetCollider.GetComponent<IDamageable>();
                
                if (damageable == null)
                    continue;

                var damageResult = this._entityStats.GetPhysicalDamage();
                var elementalDamage = this._entityStats.GetElementalDamage();
                var damageTaken = damageable.TakeDamage(damageResult, elementalDamage, this.AttackerTransform);

                if (!damageTaken) continue;
                
                if (this._entityVFX == null)
                {
                    Debug.LogWarning("No VFX assigned to entity");
                    continue;
                }
                    
                this._entityVFX.CreateOnHitVFX(targetCollider.transform, damageResult.IsCritical);
            }
        }
    
        protected Collider2D[] GetDetectedColliders()
        {
            // Leaving as is for now since attack check is not happening every frame.
            // ReSharper disable once Unity.PreferNonAllocApi
            return Physics2D.OverlapCircleAll(this.targetCheck.position, this.targetCheckRadius, this.targetLayer);
        }
    
        private void OnDrawGizmos()
        {
            if (this.targetCheck == null)
                return;

            Gizmos.DrawWireSphere(this.targetCheck.position, this.targetCheckRadius);
        }
    }
}