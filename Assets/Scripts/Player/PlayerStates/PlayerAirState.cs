using UnityEngine;

public class PlayerAirState : PlayerState
{
    public PlayerAirState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Update()
    {
        base.Update();
        if (player.moveInput.x != 0)
        {
            player.SetVelocity(player.moveInput.x * (player.moveSpeed * player.airControlFactor), rb.linearVelocity.y);
        }

        if (input.Player.Jump.WasPressedThisFrame())
        {
            if (player.coyoteTimer > 0)
            {
                player.coyoteTimer = 0;
                stateMachine.ChangeState(player.jumpState);
            }
            else if (player.canDoubleJump)
            {
                stateMachine.ChangeState(player.doubleJumpState);
            }
            else
            {
                player.jumpBufferTimer = player.jumpBufferTime;
            }
        }

        if (input.Player.Attack.WasPerformedThisFrame())
        {
            if (player.moveInput.y < -0.5f)
                stateMachine.ChangeState(player.jumpAttackState);
            else
                stateMachine.ChangeState(player.airAttackState);
        }
    }
}
