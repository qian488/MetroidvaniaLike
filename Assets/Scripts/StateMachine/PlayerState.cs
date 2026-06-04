using UnityEngine;

public abstract class PlayerState : EntityState
{
    protected Player player;
    protected PlayerInputSet input;
    protected PlayerSkillManager skillManager;
    
    

    public PlayerState(Player player, StateMachine stateMachine, string animBoolName) : base(stateMachine, animBoolName)
    {
        this.player = player;

        anim = player.animator;
        rb = player.rb;
        input = player.input;
        stats = player.stats;
        skillManager = player.skillManager;   
    }

    public override void Update()
    {
        base.Update();

        if (player.coyoteTimer > 0)
            player.coyoteTimer -= Time.deltaTime;

        if (player.jumpBufferTimer > 0)
            player.jumpBufferTimer -= Time.deltaTime;

        if (input.Player.Dash.WasPerformedThisFrame() && CanDash())
        {
            skillManager.dash.SetSkillOnCooldown();
            stateMachine.ChangeState(player.dashState);
        }
    }

    public override void UpdateAnimationParameters()
    {
        base.UpdateAnimationParameters();

        anim.SetFloat("YVolecity", rb.linearVelocity.y);
    }


    private bool CanDash()
    {
        if (!skillManager.dash.CanUseSkill()) return false;

        if (player.wallDetected) return false;

        if (stateMachine.CurrentState == player.dashState) return false;

        return true;
    }
}
