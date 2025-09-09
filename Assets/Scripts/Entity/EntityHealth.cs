using System;
using UnityEngine;
using UnityEngine.UI;

public class EntityHealth : MonoBehaviour, IDamageable
{
    private Slider healthBar;
    private EntityVFX entityVFX;
    private Entity entity;
    private EntityStats entityStats;

    [SerializeField] protected float currentHealth;
    [SerializeField] protected bool isDead;

    [Header("Health regen")]
    [SerializeField] private float regenInterval = 1f;
    [SerializeField] private bool canRegenerateHealth = true;

    [Header("On Damage Knockback")]
    [SerializeField] private Vector2 knockbackPower = new Vector2(1.5f, 2.5f);
    [SerializeField] private Vector2 heavyKnockbackPower = new Vector2(5f, 5f);
    [SerializeField] private float knockbackDuration = 0.2f;
    [SerializeField] private float heavyKnockbackDuration = 0.5f;

    [Header("On Heavy Damage")]
    [Range(0,1)]
    [SerializeField] private float heavyDamageThreshold = 0.3f; // Percentage of maxHp to trigger heavy damage effects
    
    

    protected virtual void Awake()
    {
        entityVFX = GetComponent<EntityVFX>();
        entity = GetComponent<Entity>();
        entityStats = GetComponent<EntityStats>();
        healthBar = GetComponentInChildren<Slider>();

        currentHealth = entityStats.GetMaxHealth();
        UpdateHealthBar();

        InvokeRepeating(nameof(RegenerateHealth), 0, regenInterval);
    }

    public virtual bool TakeDamage(float damage, float elementalDamage, ElementType elementType, Transform damageDealer)
    {
        if (isDead) return false;

        if (AttackEvaded())
        {
            Debug.Log($"{gameObject.name} evaded the attack from {damageDealer.name}.");
            return false;
        }

        EntityStats attackStats = damageDealer.GetComponent<EntityStats>();
        float armorReduction = attackStats != null ? attackStats.GetArmorReduction() : 0f;

        float mitigation = entityStats.GetArmorMitigation(armorReduction);
        float physicalDamageTaken = damage * (1 - mitigation);

        float resistance = entityStats.GetElementalResistance(elementType);
        float elementalDamageTaken = elementalDamage * (1 - resistance);

        float finalDamage = physicalDamageTaken + elementalDamageTaken;
        TakeKnockback(damageDealer, physicalDamageTaken);
        ReduceHealth(finalDamage);

        Debug.Log($"{gameObject.name} took {finalDamage} damage from {damageDealer.name}. Remaining HP: {currentHealth}");
        return true;
    }

    private void TakeKnockback(Transform damageDealer, float fianlDamage)
    {
        Vector2 knockback = CalculateKnockback(fianlDamage, damageDealer);
        float duration = CalculateDuration(fianlDamage);


        entity?.ReciveKnockback(knockback, duration);
    }

    private bool AttackEvaded() => UnityEngine.Random.Range(0f, 100f) < entityStats.GetEvasion();

    private void RegenerateHealth()
    {
        if (!canRegenerateHealth) return;

        float regenAmount = entityStats.resources.healthRegen.GetValue();
        IncreaseHealth(regenAmount);
    }

    public void IncreaseHealth(float healthAmount)
    {
        if(isDead) return;

        float newHealth = currentHealth + healthAmount;
        float maxHealth = entityStats.GetMaxHealth();

        currentHealth = Mathf.Min(newHealth, maxHealth);
        UpdateHealthBar();
    }

    public void ReduceHealth(float damage)
    {
        entityVFX?.PlayOnDamageVFX();
        currentHealth -= damage;
        UpdateHealthBar();
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        isDead = true;
        // entityVFX?.StopAllCoroutines();
        entity?.EntityDeath();
    }

    private void UpdateHealthBar()
    { 
        if (healthBar == null) return;
        healthBar.value = currentHealth / entityStats.GetMaxHealth(); 
    }

    private Vector2 CalculateKnockback(float damage, Transform damageDealer)
    {
        int direction = damageDealer.position.x < transform.position.x ? 1 : -1;
        Vector2 knockback = IsHeavyDamage(damage) ? heavyKnockbackPower : knockbackPower;
        knockback.x *= direction;

        return knockback;
    }

    private float CalculateDuration(float damage)
    {
        return IsHeavyDamage(damage) ? heavyKnockbackDuration : knockbackDuration;
    }

    private bool IsHeavyDamage(float damage) => (damage / entityStats.GetMaxHealth()) >= heavyDamageThreshold;

    // ToDo: 轻重攻击的判定需要修改，目前先使用攻击造成的伤害比例来判断
}
