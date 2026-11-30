namespace PlayerStateMachine
{
    public class PlayerDeathState : PlayerState
    {
        public PlayerDeathState(Player player, StateMachine stateMachine, string animationBoolName) : base(player, stateMachine, animationBoolName)
        {
        }
    }
}