using UnityEngine;

public class PlayerDashState : PlayerState
{
    private float originalGravityScale;
    private float dashDirection;
    public PlayerDashState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }
    public override void Enter()
    {
        base.Enter();

        skillManager.dash.OnStartEffect();

        player.health.isInvulnerable = true;

        dashDirection = (player.moveInput.x != 0) ? (int)player.moveInput.x : player.facingDirection;
        stateTimer = player.dashDuration;

        originalGravityScale = rb.gravityScale; 
        rb.gravityScale = 0; 
    }

    public override void Update()
    {
        base.Update();
        CancelDashIfNeeded();
        player.SetVelocity(player.dashSpeed * dashDirection, 0);

        if(stateTimer <= 0)
        {
            if(player.groundDetected)
            {
                stateMachine.ChangeState(player.idleState);
            }
            else
            {
                stateMachine.ChangeState(player.fallState);
            }
        }

    }

    public override void Exit()
    {
        base.Exit();

        player.health.isInvulnerable = false;

        skillManager.dash.OnEndEffect();

        player.SetVelocity(0, 0); // Reset velocity after dash
        rb.gravityScale = originalGravityScale; // Restore gravity scale
    }

    private void CancelDashIfNeeded()
    {
        if (player.wallDetected)
        {
            if(player.groundDetected)
            {
                stateMachine.ChangeState(player.idleState);
            }
            else
            {
                stateMachine.ChangeState(player.wallSlideState);
            }
        }
    }
}
