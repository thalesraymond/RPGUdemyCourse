using System;
using BaseEntity;
using PlayerStateMachine;
using SharedBehavioursInterfaces;
using UnityEngine;

namespace Enemies
{
    public class Enemy : Entity, ICounterable
    {
        [Header("Stun Details")] 
        public float stunnedDuration = 1;
        public Vector2 stunVelocity = new Vector2(7,7);
        
        [Header("Battle Details")]
        public float attackCooldown = 1f;
        public float battleMoveSpeed = 3f;
        public float attackDistance = 2f;
        public float attackHeightTolerance = 1f;
        public float battleTimeDuration = 5f;
        public float maxAttackDuration = 5f;
        public float minimumRetreatDistance = 1f;
        public Vector2 retreatVelocity;
        public float BattleMoveAnimationMultiplier { get; private set; }
        public float LastAttackTime { get; private set; } = float.NegativeInfinity;
        
        [Header("Enemy Movement Settings")]
        public float idleTime;
        [Range(0,2)]
        public float moveAnimationMultiplier;
        
        [Header("Player Detection")]
        [SerializeField] private LayerMask playerLayer;

        [SerializeField] private Transform playerCheck;
        [SerializeField] private float playerCheckDistance = 10;
        
        [Header("Death Details")]
        public float deathGravityScale = 12f;
        public float deathVelocityY = 15f;
        
        public EnemyHealth HealthComponent { get; private set; }
        
        public EnemyIdleState IdleState { get; private set; }
        public EnemyMoveState MoveState { get; private set; }
        public EnemyAttackState AttackState { get; private set; }
        public EnemyBattleState BattleState { get; private set; }
        public EnemyDeadState DeadState { get; private set; }
        public EnemyStunnedState StunnedState { get; private set; }
        
        public bool IsPlayerDead { get; private set; }
        
        private EntityState _pendingState;
        protected EnemyVFX EnemyVFX;
        protected bool InCounterWindow { get; set; }

        public virtual bool CanBeCountered => this.InCounterWindow && !this.IsDead;
        
        public Transform Target { get; private set; }
        public float LastTimeTargetDetected { get; private set; }

        private void OnEnable()
        {
            Player.OnPlayerDeath += this.HandlePlayerDeath;
        }

        private void OnDisable()
        {
            Player.OnPlayerDeath -= this.HandlePlayerDeath;
        }
        
        private void HandlePlayerDeath()
        {
            this.IsPlayerDead = true;
        }

        public void EnableCounterWindow(bool enable)
        {
            this.InCounterWindow = enable;

            if (this.EnemyVFX)
                this.EnemyVFX.EnableCounterWindow(enable);
        }

        public bool HandleCounterAttackReceived(Transform attacker)
        {
            if (!this.CanBeCountered)
                return false;

            this.EnableCounterWindow(false);

            if (attacker)
                this.HandleRotate(attacker.position.x - this.transform.position.x);

            this.OnCounterAttackReceived(attacker);
            return true;
        }

        protected virtual bool OnCounterAttackReceived(Transform attacker)
        {
            return false;
        }

        protected override void Awake()
        {
            base.Awake();
            
            this.EnemyVFX = this.GetComponent<EnemyVFX>();

            this.HealthComponent = this.GetComponent<EnemyHealth>();
            this.IdleState = new EnemyIdleState(this, this.StateMachine, "idle");
            this.MoveState = new EnemyMoveState(this, this.StateMachine, "move");
            this.AttackState = new EnemyAttackState(this, this.StateMachine, "attack");
            this.BattleState = new EnemyBattleState(this, this.StateMachine, "battle");
            this.DeadState = new EnemyDeadState(this, this.StateMachine, "empty");
            this.StunnedState = new EnemyStunnedState(this, this.StateMachine, "stunned");
            
            var speedRatio = this.moveSpeed > 0f
                ? this.battleMoveSpeed / this.moveSpeed
                : 1f;

            this.BattleMoveAnimationMultiplier =
                this.moveAnimationMultiplier * speedRatio;
        }

        protected override void Update()
        {
            base.Update();
        }
        
        public void RecordAttackTime() => this.LastAttackTime = Time.time;
        public bool CanAttack() => Time.time >= this.LastAttackTime + this.attackCooldown;
        
        public void RegisterTarget(Transform target)
        {
            if (!target)
                return;

            this.Target = target;
            this.LastTimeTargetDetected = Time.time;
        }
        
        // Move enemy towards player when attacked. Useful if a player is attacking from behind
        public void RecordDamage(Transform attacker)
        {
            if (!attacker)
                return;

            this.RegisterTarget(attacker);
            
            if (this.StateMachine.CurrentState is EnemyGroundedState && this._pendingState == null)
                this.RequestState(this.BattleState);
        }

        public RaycastHit2D PlayerDetection()
        {
            if (this.IsPlayerDead)
                return default;

            var hit =  Physics2D.Raycast(
                this.playerCheck.position, 
                Vector2.right * this.FacingDirection, 
                this.playerCheckDistance,
                this.playerLayer | this.groundLayer);
            
            if (!hit.collider || hit.collider.gameObject.layer != LayerMask.NameToLayer("player"))
            {
                return default;
            }

            return hit;
        }
        
        protected void RequestState(EntityState state)
        {
            if (this.IsDead || state == null)
                return;

            this._pendingState = state;
        }
        
        public EntityState ConsumePendingState()
        {
            var state = this._pendingState;
            this._pendingState = null;
            return state;
        }
        
        
        protected override void OnDrawGizmosSelected()
        {
            base.OnDrawGizmosSelected();

            Gizmos.color = Color.yellow;

            var checkDistance = new Vector3(
                this.playerCheck.position.x + (this.FacingDirection * this.playerCheckDistance),
                this.playerCheck.position.y);
            Gizmos.DrawLine(this.playerCheck.position, checkDistance);
            
            Gizmos.color = Color.blue;
            var attackDistanceVector = new Vector3(
                this.playerCheck.position.x + (this.FacingDirection * this.attackDistance),
                this.playerCheck.position.y);
            Gizmos.DrawLine(this.playerCheck.position, attackDistanceVector);
            
            Gizmos.color = Color.cadetBlue;
            Gizmos.DrawLine(
                attackDistanceVector + Vector3.down * this.attackHeightTolerance,
                attackDistanceVector + Vector3.up * this.attackHeightTolerance);

            Gizmos.color = Color.blueViolet;
            var retreatDistanceVector = new Vector3(
                this.playerCheck.position.x + (this.FacingDirection * this.minimumRetreatDistance),
                this.playerCheck.position.y);
            Gizmos.DrawLine(this.playerCheck.position, retreatDistanceVector);
        }
    }
}
