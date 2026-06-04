using UnityEngine;

public class PlayerAirAttackState : PlayerState
{
    private int attackDirection;

    public PlayerAirAttackState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        attackDirection = (player.moveInput.x != 0) ? (int)player.moveInput.x : player.facingDirection;

        SyncAttackSpeed();
        anim.SetInteger("BasicAttackIndex", 1);
        player.SetVelocity(player.attackVelocity[0].x * attackDirection, rb.linearVelocity.y);
    }

    public override void Update()
    {
        base.Update();

        if (triggerCalled)
        {
            if (player.groundDetected)
                stateMachine.ChangeState(player.idleState);
            else
                stateMachine.ChangeState(player.fallState);
        }
    }
}
