using System.Collections.Generic;
using UnityEngine;

public class DashCloneController : MonoBehaviour
{
    [Header("Clone settings")]
    [SerializeField] private float fadeDuration = 0.8f;
    [SerializeField] private float aggroRadius = 4f;
    [SerializeField] private LayerMask enemyLayer;

    private SpriteRenderer spriteRenderer;
    private readonly List<Enemy> tauntedEnemies = new();
    private float timer;

    private void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Initialize(Sprite playerSprite, int facingDirection)
    {
        if (spriteRenderer != null)
            spriteRenderer.sprite = playerSprite;

        if (facingDirection == -1)
            transform.Rotate(0f, 180f, 0f);
    }

    private void Start()
    {
        timer = fadeDuration;
        TauntNearbyEnemies();
    }

    private void Update()
    {
        timer -= Time.deltaTime;
        if (spriteRenderer != null)
        {
            Color c = spriteRenderer.color;
            c.a = Mathf.Clamp01(timer / fadeDuration);
            spriteRenderer.color = c;
        }

        if (timer <= 0f)
            Destroy(gameObject);
    }

    private void TauntNearbyEnemies()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, aggroRadius, enemyLayer);
        foreach (var hit in hits)
        {
            if (hit.TryGetComponent<Enemy>(out var enemy))
            {
                enemy.ForceRetarget(transform);
                tauntedEnemies.Add(enemy);
            }
        }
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
