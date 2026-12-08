using BaseEntity;
using SharedBehavioursInterfaces;
using UnityEngine;

namespace PlayerStateMachine
{
    public class PlayerCombat : EntityCombat
    {
        [Header("Counter Attack Details")]
        [SerializeField] private float counterRecovery;
        
        public bool CounterAttackPerformed()
        {
            var hasCounteredSomebody = false;

            foreach (var target in this.GetDetectedColliders())
            {
                var counterable = target.GetComponent<ICounterable>();

                if (counterable == null || !counterable.CanBeCountered) continue;

                hasCounteredSomebody = true;
                counterable.HandleCounterAttackReceived(this.AttackerTransform);
            }
            
            return hasCounteredSomebody;
        }
        
        public float GetCounterAttackRecoveryDuration() => this.counterRecovery;

    }
}