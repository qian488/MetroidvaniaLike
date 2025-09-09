using UnityEngine;

public class Enemy_Skeleton : Enemy, ICounterable
{
    public bool canBeCounter { get => canBeStunned; }

    protected override void Awake()
    {
        base.Awake();

        idleState = new EnemyIdleState(this,stateMachine,"Idle");
        moveState = new EnemyMoveState(this, stateMachine, "Move");
        attackState = new EnemyAttackState(this, stateMachine, "Attack");
        deadState = new EnemyDeadState(this, stateMachine, "Dead");
        battleState = new EnemyBattleState(this, stateMachine, "Battle");
        stunnedState = new EnemyStunnedState(this, stateMachine, "Stunned");
    }

    protected override void Start()
    {
        base.Start();
        stateMachine.Initialize(idleState);
    }

    public void HandleCounter()
    {
        if(canBeCounter) stateMachine.ChangeState(stunnedState);
    }
}
