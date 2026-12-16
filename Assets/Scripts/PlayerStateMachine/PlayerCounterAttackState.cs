using BaseEntity;
using UnityEngine;

namespace PlayerStateMachine
{
    public class PlayerCounterAttackState : PlayerState
    {
        private static readonly int CounterAttackPerformed = Animator.StringToHash("counterAttackPerformed");

        private readonly PlayerCombat _playerCombat;
        private bool _counteredSomebody;
        public PlayerCounterAttackState(Player player, StateMachine stateMachine, string animationBoolName) : base(player, stateMachine, animationBoolName)
        {
            this._playerCombat = player.GetComponent<PlayerCombat>();
        }

        private void ResetStateFlags()
        {
            this._counteredSomebody = false;
            this.Animator.SetBool(CounterAttackPerformed, false);
        }

        public override void Enter()
        {
            base.Enter();
            
            this.ResetStateFlags();

            this._counteredSomebody = this._playerCombat.CounterAttackPerformed();
            
            this.Animator.SetBool(CounterAttackPerformed, this._counteredSomebody);
            
            this.StateTimer = this._playerCombat.GetCounterAttackRecoveryDuration(); 
        }

        public override void Exit()
        {
            base.Exit();
            
            this.ResetStateFlags();
        }

        public override EntityState Update()
        {
            var nextState = base.Update();
            if (nextState != null) return nextState;
            
            // avoid player being able to move
            this.Player.SetHorizontalVelocity(0f);
            
            if (this.TriggerCalled)
                return this.Player.IdleState;

            if (this.StateTimer < 0 && !this._counteredSomebody)
                return this.Player.IdleState;

            return null;
        }
    }
}