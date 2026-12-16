using BaseEntity;
using UnityEngine;

namespace Enemies
{
    public class EnemyBattleState : EnemyState
    {
        private const float HorizontalDeadzone = 0.1f;

        public EnemyBattleState(Enemy enemyObject, StateMachine stateMachine, string animationBoolName) 
            : base(enemyObject, stateMachine, animationBoolName)
        {
        }

        public override void Enter()
        {
            base.Enter();
            
            var hit = this.EnemyObject.PlayerDetection();
            
            if (hit)
                this.EnemyObject.RegisterTarget(hit.transform);

            if (this.ShouldRetreat())
                this.RetreatFromPlayer();
        }

        public override EntityState Update()
        {
            var nextState = base.Update();
            
            if (nextState != null)
                return nextState;
            
            if (this.EnemyObject.IsPlayerDead)
                return this.EnemyObject.IdleState;

            var hit = this.EnemyObject.PlayerDetection();
            if (hit)
                this.EnemyObject.RegisterTarget(hit.transform);

            var	timeSincePlayerDetected = Time.time - this.EnemyObject.LastTimeTargetDetected;
            
            if (timeSincePlayerDetected > this.EnemyObject.battleTimeDuration)
                return this.EnemyObject.IdleState;
            
            if (!this.EnemyObject.IsGrounded)
                return null;

            if (this.WithinAttackRange() && hit && !this.ShouldRetreat())
            {
                // Wait for attack cooldown if necessary
                if (this.EnemyObject.CanAttack())
                    return this.EnemyObject.AttackState;
                
                // if attack cooldown is not ready, do not move towards player and keep looking at player
                this.EnemyObject.SetVelocity(new Vector2(0f, this.RigidBody2D.linearVelocity.y));
                this.EnemyObject.HandleRotate(this.GetDirectionToPlayer());
                return null;
                
            }
            
            this.MoveTowardsPlayer();

            return null;
        }

        private void RetreatFromPlayer()
        {
            var directionToPlayer = this.GetDirectionToPlayer();
            var directionToRetreat = directionToPlayer == 0 ? 1 : -directionToPlayer;

            this.RigidBody2D.linearVelocity = new Vector2(
                this.EnemyObject.retreatVelocity.x * directionToRetreat,
                this.EnemyObject.retreatVelocity.y);

            this.EnemyObject.HandleRotate(directionToPlayer);
        }

        private void MoveTowardsPlayer()
        {
            if (this.ShouldRetreat())
                return;
            
            this.EnemyObject.SetVelocity(new Vector2(
                this.EnemyObject.battleMoveSpeed * this.GetDirectionToPlayer(),
                this.RigidBody2D.linearVelocity.y));
        }

        private bool WithinAttackRange() =>
            this.GetDistanceToPlayer() <= this.EnemyObject.attackDistance &&
            this.IsPlayerAtSameHeight();
        
        private bool ShouldRetreat() => this.GetDistanceToPlayer() <= this.EnemyObject.minimumRetreatDistance;

        private bool IsPlayerAtSameHeight()
        {
            if (!this.EnemyObject.Target)
                return false;

            return Mathf.Abs(this.EnemyObject.Target.position.y - this.EnemyObject.transform.position.y)
                   <= this.EnemyObject.attackHeightTolerance;
        }

        private float GetDistanceToPlayer()
        {
            return !this.EnemyObject.Target 
                ? float.MaxValue 
                : Mathf.Abs(this.EnemyObject.Target.position.x - this.EnemyObject.transform.position.x);
        }

        private int GetDirectionToPlayer()
        {
            if (!this.EnemyObject.Target)
                return 0;

            var deltaX = this.EnemyObject.Target.position.x - this.EnemyObject.transform.position.x;

            if (Mathf.Abs(deltaX) <= HorizontalDeadzone)
                return 0;

            return deltaX > 0 ? 1 : -1;
        }
    }
}
