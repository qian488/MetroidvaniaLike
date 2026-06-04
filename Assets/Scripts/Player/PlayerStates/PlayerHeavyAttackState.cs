using UnityEngine;

public class PlayerHeavyAttackState : PlayerState
{
    private float heavyAttackSpeedMultiplier = 0.45f;
    private float heavyDamageMultiplier = 1.8f;

    private int attackDirection;

    public PlayerHeavyAttackState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        attackDirection = (player.moveInput.x != 0) ? (int)player.moveInput.x : player.facingDirection;
        player.SetVelocity(0, 0);

        anim.SetFloat("AttackSpeedMultiplier", heavyAttackSpeedMultiplier);
        anim.SetInteger("BasicAttackIndex", 1);

        PlayerCombat playerCombat = player.GetComponent<PlayerCombat>();
        if (playerCombat != null)
            playerCombat.SetAttackDamageMultiplier(heavyDamageMultiplier);
    }

    public override void Update()
    {
        base.Update();

        if (triggerCalled)
        {
            stateMachine.ChangeState(player.idleState);
        }
    }

    public override void Exit()
    {
        base.Exit();

        PlayerCombat playerCombat = player.GetComponent<PlayerCombat>();
        if (playerCombat != null)
            playerCombat.SetAttackDamageMultiplier(1f);

        anim.SetFloat("AttackSpeedMultiplier", 1f);
    }
}
