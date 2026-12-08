using System;
using SharedBehavioursInterfaces;
using UnityEngine;

namespace BaseEntity
{
    public class EntityCombat : MonoBehaviour
    {
        public float damageValue = 1;
    
        [Header("TargetDetection")]
        [SerializeField] private Transform targetCheck;
        [SerializeField] private float targetCheckRadius;
        [SerializeField] private LayerMask targetLayer;
        
        protected Transform AttackerTransform { get; private set; }

        private void Awake()
        {
            this.AttackerTransform = this.GetComponent<Transform>();
        }

        public void PerformAttack()
        {
            var targetColliders = this.GetDetectedColliders();
            foreach (var targetCollider in targetColliders)  
            {
                var damageable = targetCollider.GetComponent<IDamageable>();
                damageable?.TakeDamage(this.damageValue, this.AttackerTransform);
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
            Gizmos.DrawWireSphere(this.targetCheck.position, this.targetCheckRadius);
        }
    }
}