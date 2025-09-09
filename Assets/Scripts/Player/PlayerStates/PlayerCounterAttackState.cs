using UnityEngine;

public class PlayerCounterAttackState : PlayerState
{
    private PlayerCombat playerCombat;
    private bool isCountering;
    private float counterOffset = 5f;
    public PlayerCounterAttackState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
        playerCombat = player.GetComponent<PlayerCombat>();
    }

    public override void Enter()
    {
        base.Enter();

        stateTimer = playerCombat.GetCounterRecoveryDuration();
        isCountering = playerCombat.CounterAttackPerformed();

        anim.SetBool("CounterAttackPerformed", isCountering);
    }

    public override void Update()
    {
        base.Update();

        player.SetVelocity(player.facingDirection * counterOffset, rb.linearVelocity.y);

        if(triggerCalled) stateMachine.ChangeState(player.idleState);

        if (stateTimer < 0 && !isCountering) stateMachine.ChangeState(player.idleState);
    }
}
