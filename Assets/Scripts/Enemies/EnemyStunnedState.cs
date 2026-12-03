using BaseEntity;
using UnityEngine;

namespace Enemies
{
    public class EnemyStunnedState : EnemyState
    {
        public EnemyStunnedState(Enemy enemyObject, StateMachine stateMachine, string animationBoolName) : base(enemyObject, stateMachine, animationBoolName)
        {
        }

        public override void Enter()
        {
            base.Enter();
            this.EnemyObject.EnableCounterWidow(false);

            this.StateTimer = this.EnemyObject.stunnedDuration;
            this.RigidBody2D.linearVelocity = new Vector2(
                this.EnemyObject.stunVelocity.x * -this.EnemyObject.FacingDirection,
                this.EnemyObject.stunVelocity.y
            );
            
        }

        public override EntityState Update()
        {
            var nextState =  base.Update();
            if (nextState != null)
                return nextState;
            
            if (this.StateTimer <= 0)
                return this.EnemyObject.IdleState;

            return null;
        }
    }
}