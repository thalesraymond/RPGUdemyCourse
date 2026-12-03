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

        public void HandleCounterAttackReceived()
        {
            this.RequestState(this.StunnedState);
        }
    }
}
