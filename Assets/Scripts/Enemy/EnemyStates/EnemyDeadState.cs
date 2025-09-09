using Unity.VisualScripting;
using UnityEngine;

public class EnemyDeadState : EnemyState
{
    public EnemyDeadState(Enemy enemy, StateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        anim.enabled = false;

        if (enemy.GetComponentInChildren<DissolveEffect>().gameObject.activeInHierarchy)
        {
            Disslove();
        }
        else
        {
            Falldown();
        }

        stateMachine.SwitchOffStateMachine();
    }

    public override void Update()
    {
        // base.Update();
    }

    private void Falldown()
    {
        rb.gravityScale = 12f;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 15f);

        enemy.GetComponent<Collider2D>().enabled = false;
    }

    private void Disslove()
    {
        enemy.GetComponentInChildren<DissolveEffect>()?.StartDissolve();
    }
}
