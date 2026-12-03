using BaseEntity;
using UnityEngine;

namespace Enemies
{
    public class EnemyAttackState : EnemyState
    {
        public EnemyAttackState(Enemy enemyObject, StateMachine stateMachine, string animationBoolName) : base(enemyObject, stateMachine, animationBoolName)
        {
        }

        public override EntityState Update()
        {
            var nextState = base.Update();
            
            if(nextState != null)
                return nextState;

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
        }
    }
}
