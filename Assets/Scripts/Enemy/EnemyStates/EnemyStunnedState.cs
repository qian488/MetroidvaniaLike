using UnityEngine;
using UnityEngine.Rendering;

public class EnemyStunnedState : EnemyState
{
    private EnemyVFX enemyVFX;
    private EnemyHealth enemyHealth;
    public EnemyStunnedState(Enemy enemy, StateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName)
    {
        enemyVFX = enemy.GetComponent<EnemyVFX>();
        enemyHealth = enemy.GetComponent<EnemyHealth>();
    }

    public override void Enter()
    {
        base.Enter();

        enemyVFX.EnableAttackAlert(false);
        enemy.EnableCounterable(false);

        stateTimer = enemy.stunnedDruation;
        float damage = stats.GetMaxHealth() * 0.1f;
        enemyHealth.ReduceHealth(damage);
        rb.linearVelocity = new Vector2(enemy.stunnedVelocity.x * (-1) * enemy.facingDirection, enemy.stunnedVelocity.y);
    }

    public override void Update()
    {
        base.Update();

        if (stateTimer <= 0f) stateMachine.ChangeState(enemy.idleState);
        // enemy.TryEnterBattleState(enemy.player);
    }
}
