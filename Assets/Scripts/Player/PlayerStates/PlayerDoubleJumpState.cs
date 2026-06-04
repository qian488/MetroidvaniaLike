using UnityEngine;

public class PlayerDoubleJumpState : PlayerAirState
{
    public PlayerDoubleJumpState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        player.SetVelocity(rb.linearVelocity.x, player.jumpForce);
        player.canDoubleJump = false;
    }

    public override void Update()
    {
        base.Update();
        if (rb.linearVelocity.y < 0 && stateMachine.CurrentState != player.jumpAttackState)
        {
            stateMachine.ChangeState(player.fallState);
        }
    }
}
