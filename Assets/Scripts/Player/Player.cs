using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.Rendering;

public class Player : Entity
{
    public static event Action OnPlayerDeath;

    private UI ui;
    public PlayerInputSet input { get; private set; }
    public PlayerSkillManager skillManager { get; private set; }

    #region State Variables
    // ToDo: �Ż�״̬��
    public PlayerIdleState idleState { get; private set; }
    public PlayerMoveState moveState { get; private set; }
    public PlayerJumpState jumpState { get; private set; }
    public PlayerFallState fallState { get; private set; }
    public PlayerWallSlideState wallSlideState { get; private set; }
    public PlayerWallJumpState wallJumpState { get; private set; }
    public PlayerDashState dashState { get; private set; }
    public PlayerBasicAttackState basicAttackState { get; private set; }
    public PlayerJumpAttackState jumpAttackState { get; private set; }
    public PlayerDeadState deadState { get; private set; }
    public PlayerCounterAttackState counterAttackState { get; private set; }
    public PlayerDoubleJumpState doubleJumpState { get; private set; }
    public PlayerHurtState hurtState { get; private set; }
    public PlayerHeavyAttackState heavyAttackState { get; private set; }
    public PlayerAirAttackState airAttackState { get; private set; }
    #endregion

    [Header("Attack details")]
    public Vector2[] attackVelocity;
    public Vector2 jumpAttackVelocity;
    public float attackVelocityDuration = 0.1f;
    public float comboResetTime = 1f;
    public float heavyAttackHoldTime = 0.25f;
    private Coroutine queueAttackCo;

    [Header("Movement details")]
    public float moveSpeed = 10f;
    public float jumpForce = 8f;
    public Vector2 wallJumpForce;
    [Range(0, 1)]
    public float airControlFactor = 0.8f; // How much control the player has in the air
    [Range(0, 1)]
    public float wallSlideFactor = 0.7f; // Speed at which the player slides down a wall
    [Space]
    public float dashSpeed = 15f;
    public float dashDuration = 0.2f;

    [Header("Jump optimization")]
    public float coyoteTime = 0.1f;
    public float jumpBufferTime = 0.1f;
    [Range(0, 1)]
    public float variableJumpCutMultiplier = 0.5f;

    [HideInInspector] public float coyoteTimer;
    [HideInInspector] public float jumpBufferTimer;
    [HideInInspector] public bool canDoubleJump;

    public Vector2 moveInput { get; private set; }

    protected override void Awake()
    {
        base.Awake();

        ui = FindFirstObjectByType<UI>(); // Updated to use FindFirstObjectByType instead of FindObjectOfType
        input = new PlayerInputSet();
        skillManager = GetComponent<PlayerSkillManager>();

        idleState = new PlayerIdleState(this, stateMachine, "Idle");
        moveState = new PlayerMoveState(this, stateMachine, "Move");
        jumpState = new PlayerJumpState(this, stateMachine, "JumpFall");
        fallState = new PlayerFallState(this, stateMachine, "JumpFall");
        wallSlideState = new PlayerWallSlideState(this, stateMachine, "WallSlide");
        wallJumpState = new PlayerWallJumpState(this, stateMachine, "JumpFall");
        dashState = new PlayerDashState(this, stateMachine, "Dash");
        basicAttackState = new PlayerBasicAttackState(this, stateMachine, "BasicAttack");
        jumpAttackState = new PlayerJumpAttackState(this, stateMachine, "JumpAttack");
        deadState = new PlayerDeadState(this, stateMachine, "Dead");
        counterAttackState = new PlayerCounterAttackState(this, stateMachine, "CounterAttack");
        doubleJumpState = new PlayerDoubleJumpState(this, stateMachine, "JumpFall");
        hurtState = new PlayerHurtState(this, stateMachine, "Hurt");
        heavyAttackState = new PlayerHeavyAttackState(this, stateMachine, "BasicAttack");
        airAttackState = new PlayerAirAttackState(this, stateMachine, "BasicAttack");
    }

    protected override void Start()
    {
        base.Start();

        health.OnHeavyDamageReceived += OnHeavyDamageReceived;

        stateMachine.Initialize(idleState);
    }

    private void OnHeavyDamageReceived(float damage)
    {
        if (stateMachine.CurrentState == deadState || stateMachine.CurrentState == hurtState) return;
        stateMachine.ChangeState(hurtState);
    }

    protected override void Update()
    {
        base.Update();

        if (groundDetected)
        {
            coyoteTimer = coyoteTime;
            canDoubleJump = true;
        }
    }

    public override void EntityDeath()
    {
        base.EntityDeath();

        OnPlayerDeath?.Invoke();
        stateMachine.ChangeState(deadState);
    }

    public void EnterAttackStateWithDelay()
    {
        if (queueAttackCo != null)
        {
            StopCoroutine(queueAttackCo);
        }
        queueAttackCo = StartCoroutine(EnterAttackStateWithDelayCo());
    }

    private IEnumerator EnterAttackStateWithDelayCo()
    {
        yield return new WaitForEndOfFrame();
        stateMachine.ChangeState(basicAttackState);
    }

    protected override IEnumerator SlowDownEntityCo(float duration, float slowMultiplier)
    {
        float originalMoveSpeed = moveSpeed;
        float originalJumpForce = jumpForce;
        float originalAnimSpeed = animator.speed;
        Vector2 originalWallJump = wallJumpForce;
        Vector2 originalJumpAttack = jumpAttackVelocity;
        Vector2[] originalAttackVelocity = attackVelocity;

        float speedMultiplier = 1f - slowMultiplier;

        moveSpeed *= speedMultiplier;
        jumpForce *= speedMultiplier;
        animator.speed *= speedMultiplier;
        wallJumpForce *= speedMultiplier;
        jumpAttackVelocity *= speedMultiplier;
        for (int i = 0; i < attackVelocity.Length; i++)
        {
            attackVelocity[i] *= speedMultiplier;
        }

        yield return new WaitForSeconds(duration);

        moveSpeed = originalMoveSpeed;
        jumpForce = originalJumpForce;
        animator.speed = originalAnimSpeed;
        wallJumpForce = originalWallJump;
        jumpAttackVelocity = originalJumpAttack;
        for (int i = 0; i < attackVelocity.Length; i++)
        {
            attackVelocity[i] = originalAttackVelocity[i];
        }
    }

    private void OnEnable()
    {
        input.Enable();

        input.Player.Movement.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        input.Player.Movement.canceled += ctx => moveInput = Vector2.zero;

        // input.Player.ToggleSkillTreeUI.performed += ctx => ui.ToggleSkillTreeUI(); // Skill tree deprecated

        var timeEchoAction = input.asset.FindAction("TimeEcho");
        if (timeEchoAction != null)
            timeEchoAction.performed += ctx => UseTimeEcho();
    }

    private void UseTimeEcho()
    {
        if (skillManager.timeEcho == null) return;
        if (stateMachine.CurrentState == deadState || stateMachine.CurrentState == dashState) return;
        skillManager.timeEcho.UseEcho(transform.position, facingDirection);
    }

    private void OnDisable()
    {
        input.Disable();
    }

}
