using UnityEngine;

public class PlayerFallState : PlayerAirState
{
    public PlayerFallState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Update()
    {
        base.Update();

        if (player.groundDetected)
        {
            if (player.jumpBufferTimer > 0)
            {
                player.jumpBufferTimer = 0;
                stateMachine.ChangeState(player.jumpState);
            }
            else
            {
                stateMachine.ChangeState(player.idleState);
            }
        }

        if (player.wallDetected)
        {
            stateMachine.ChangeState(player.wallSlideState);
        }
    }
}
