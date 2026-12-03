using UnityEngine;

namespace Enemies
{
    public class MeleeSkeleton : Enemy
    {
        protected override void Start()
        {
            base.Start();
            this.StateMachine.Initialize(this.IdleState);
        }

        protected override void OnCounterAttackReceived(Transform attacker)
        {
            this.RequestState(this.StunnedState);
        }
    }
}
