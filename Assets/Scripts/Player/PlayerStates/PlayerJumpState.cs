using UnityEngine;

public class PlayerJumpState : PlayerAirState
{
    public PlayerJumpState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        player.SetVelocity(rb.linearVelocity.x, player.jumpForce);
        player.coyoteTimer = 0;
    }

    public override void Update()
    {
        base.Update();

        if (input.Player.Jump.WasReleasedThisFrame() && rb.linearVelocity.y > 0)
        {
            player.SetVelocity(rb.linearVelocity.x, rb.linearVelocity.y * player.variableJumpCutMultiplier);
        }

        if (rb.linearVelocity.y < 0 && stateMachine.CurrentState != player.jumpAttackState)
        {
            stateMachine.ChangeState(player.fallState);
        }
    }
}
