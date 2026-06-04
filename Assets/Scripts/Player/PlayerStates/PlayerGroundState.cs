using UnityEngine;

public class PlayerGroundState : PlayerState
{
    private float attackHoldTimer;
    private bool isHoldingAttack;

    public PlayerGroundState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        isHoldingAttack = false;
        attackHoldTimer = 0;
        player.jumpBufferTimer = 0;
        player.coyoteTimer = player.coyoteTime;
        player.canDoubleJump = true;
    }

    public override void Update()
    {
        base.Update();

        if(rb.linearVelocity.y < 0 && !player.groundDetected)
        {
            player.coyoteTimer = player.coyoteTime;
            stateMachine.ChangeState(player.fallState);
            return;
        }

        if (input.Player.Jump.WasPressedThisFrame() || player.jumpBufferTimer > 0)
        {
            player.jumpBufferTimer = 0;
            player.coyoteTimer = 0;
            stateMachine.ChangeState(player.jumpState);
            return;
        }

        HandleAttackInput();

        if (input.Player.CounterAttack.WasPressedThisFrame())
        {
            stateMachine.ChangeState(player.counterAttackState);
        }
    }

    private void HandleAttackInput()
    {
        if (input.Player.Attack.WasPressedThisFrame())
        {
            isHoldingAttack = true;
            attackHoldTimer = 0;
        }

        if (isHoldingAttack)
        {
            attackHoldTimer += Time.deltaTime;

            if (attackHoldTimer >= player.heavyAttackHoldTime)
            {
                isHoldingAttack = false;
                stateMachine.ChangeState(player.heavyAttackState);
                return;
            }
        }

        if (input.Player.Attack.WasReleasedThisFrame() && isHoldingAttack)
        {
            isHoldingAttack = false;
            stateMachine.ChangeState(player.basicAttackState);
        }
    }
}
