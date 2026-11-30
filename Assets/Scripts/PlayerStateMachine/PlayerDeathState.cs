namespace PlayerStateMachine
{
    public class PlayerDeathState : PlayerState
    {
        public PlayerDeathState(Player player, StateMachine stateMachine, string animationBoolName) : base(player, stateMachine, animationBoolName)
        {
        }

        public override void Enter()
        {
            base.Enter();
            
            this.PlayerInputSet.Disable();
            this.Player.InvokeDeath();
        }
    }
}