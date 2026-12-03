using System;
using SharedBehavioursInterfaces;
using UnityEngine;

namespace Enemies
{
    public class MeleeSkeleton : Enemy, ICounterable
    {
        protected override void Start()
        {
            base.Start();
            this.StateMachine.Initialize(this.IdleState);
        }

        protected override void Update()
        {
            base.Update();
        }

        public override void HandleCounterAttackReceived()
        {
            if (!this.canBeStunned)
                return;

            this.RequestState(this.StunnedState);
        }
    }
}
