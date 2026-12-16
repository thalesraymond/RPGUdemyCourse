using BaseEntity;
using UnityEngine;

namespace Enemies
{
    public class EnemyAttackState : EnemyState
    {
        public EnemyAttackState(Enemy enemyObject, StateMachine stateMachine, string animationBoolName) : base(enemyObject, stateMachine, animationBoolName)
        {
        }

        public override void Enter()
        {
            base.Enter();
            this.StateTimer = this.EnemyObject.maxAttackDuration;
            this.EnemyObject.SetVelocity(new Vector2(0, this.EnemyObject.RigidBody2D.linearVelocity.y));
        }

        public override EntityState Update()
        {
            var nextState = base.Update();
            
            if(nextState != null)
                return nextState;
            
            if (this.StateTimer <= 0)
                return this.EnemyObject.BattleState;
            
            if (this.TriggerCalled)
            {
                return this.EnemyObject.IsPlayerDead
                    ? this.EnemyObject.IdleState
                    : this.EnemyObject.BattleState;
            }

            return null;
        }

        public override void Exit()
        {
            base.Exit();
            this.EnemyObject.EnableCounterWindow(false);
            this.EnemyObject.RecordAttackTime();
        }
    }
}
