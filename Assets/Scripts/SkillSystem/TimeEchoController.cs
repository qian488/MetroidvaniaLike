using System.Collections.Generic;
using UnityEngine;

public class TimeEchoController : MonoBehaviour
{
    [Header("Echo settings")]
    [SerializeField] private float echoDuration = 4f;
    [SerializeField] private float fadeDuration = 0.8f;

    [Header("Aggro")]
    [SerializeField] private float aggroRadius = 5f;
    [SerializeField] private float aggroInterval = 0.5f;
    [SerializeField] private LayerMask enemyLayer;

    [Header("Timeless Attack")]
    [SerializeField] private float attackRadius = 2f;
    [SerializeField] private float echoAttackDamage = 10f;

    [Header("Healing Wisp")]
    [SerializeField] private GameObject wispPrefab;

    private SpriteRenderer spriteRenderer;
    private readonly List<Enemy> tauntedEnemies = new();

    private bool hasTimelessAttack;
    private bool hasHealingWise;
    private bool hasCleanse;
    private bool hasQuickThinking;
    private bool attackPerformed;
    private float timer;

    private void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Initialize(Sprite playerSprite, int facingDirection,
        bool timelessAttack, bool healingWise, bool cleanse, bool quickThinking)
    {
        if (spriteRenderer != null)
            spriteRenderer.sprite = playerSprite;

        if (facingDirection == -1)
            transform.Rotate(0f, 180f, 0f);

        hasTimelessAttack = timelessAttack;
        hasHealingWise = healingWise;
        hasCleanse = cleanse;
        hasQuickThinking = quickThinking;
    }

    private void Start()
    {
        timer = echoDuration;
        TauntNearbyEnemies();
        InvokeRepeating(nameof(TauntNearbyEnemies), aggroInterval, aggroInterval);
    }

    private void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= fadeDuration && !attackPerformed)
        {
            attackPerformed = true;
            if (hasTimelessAttack)
                PerformEchoAttack();
        }

        if (timer <= fadeDuration && spriteRenderer != null)
        {
            Color c = spriteRenderer.color;
            c.a = Mathf.Clamp01(timer / fadeDuration);
            spriteRenderer.color = c;
        }

        if (timer <= 0f)
        {
            if (hasHealingWise)
                ReleaseHealingWisp();

            Destroy(gameObject);
        }
    }

    private void TauntNearbyEnemies()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, aggroRadius, enemyLayer);
        foreach (var hit in hits)
        {
            if (hit.TryGetComponent<Enemy>(out var enemy))
            {
                enemy.ForceRetarget(transform);
                if (!tauntedEnemies.Contains(enemy))
                    tauntedEnemies.Add(enemy);
            }
        }
    }

    private void PerformEchoAttack()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, attackRadius, enemyLayer);
        foreach (var hit in hits)
        {
            IDamageable damageable = hit.GetComponent<IDamageable>();
            if (damageable != null)
            {
                damageable.TakeDamage(echoAttackDamage, 0f, ElementType.None, transform);
            }
        }
    }

    private void ReleaseHealingWisp()
    {
        if (wispPrefab == null) return;

        GameObject wisp = Instantiate(wispPrefab, transform.position, Quaternion.identity);
        HealingWispController wispController = wisp.GetComponent<HealingWispController>();
        if (wispController != null)
            wispController.Initialize(hasCleanse, hasQuickThinking);
    }

    private void OnDestroy()
    {
        foreach (var enemy in tauntedEnemies)
        {
            if (enemy != null)
                enemy.ClearCloneTarget(transform);
        }
    }
}
