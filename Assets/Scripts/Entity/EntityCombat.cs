using System;
using UnityEngine;

public class EntityCombat : MonoBehaviour
{
    private EntityVFX vfx;
    private EntityStats stats;

    [Header("Target detection")]
    [SerializeField] private Transform targetCheck;
    [SerializeField] private float targetCheckRadius = 0.5f;
    [SerializeField] private LayerMask targetLayer;

    [Header("Status effect details")]
    [SerializeField] private float defaultDuration = 3f;
    [SerializeField] private float chilledSlowMultiplier = 0.2f;
    [SerializeField] private float electrifyChargeBuildUp = 0.5f;

    [Space]
    [SerializeField] private float fireScale = 0.6f;
    [SerializeField] private float lightningScale = 1.5f;

    protected void Awake()
    {
        vfx = GetComponent<EntityVFX>();
        stats = GetComponent<EntityStats>();
    }

    public void PerformAttack()
    {
        foreach (var target in GetDetectedColliders())
        {
            IDamageable damageable = target.GetComponent<IDamageable>();
            
            if (damageable == null) continue;

            float damage = stats.GetPhysicalDamage(out bool isCrit);
            float elementalDamage = stats.GetElementalDamage(out ElementType elementType, 0.6f);

            bool targetGoHit = damageable.TakeDamage(damage, elementalDamage , elementType, transform);

            if(elementType != ElementType.None) ApplyStatusEffect(target.transform, elementType);

            if (targetGoHit)
            { 
                vfx.UpdateOnHitColor(elementType);
                vfx.CreateOnHitVFX(target.transform, isCrit); 
            }
        }
    }

    public void ApplyStatusEffect(Transform target, ElementType elementType, float scaleFactor = 0.5f)
    {
        EntityStatusHandler statusHandler = target.GetComponent<EntityStatusHandler>();
        
        if (statusHandler == null || !statusHandler.CanBeApplied(elementType)) return;
        
        if(elementType == ElementType.Ice)
        {
            statusHandler.ApplyChillEffect(defaultDuration, chilledSlowMultiplier);
        }
        else if (elementType == ElementType.Fire)
        {
            scaleFactor = fireScale;
            float fireDamage = stats.offense.fireDamage.GetValue() * scaleFactor;
            statusHandler.ApplyBurningEffect(defaultDuration, fireDamage);
        }
        else if (elementType == ElementType.Lightning)
        {
            scaleFactor = lightningScale;
            float lightningDamage = stats.offense.lightingDamage.GetValue() * scaleFactor;
            statusHandler.ApplyElectrifyEffect(defaultDuration, lightningDamage, electrifyChargeBuildUp);
        }
        else
        {
            Debug.LogWarning($"Unknown element type: {elementType}");
        }
    }

    protected Collider2D[] GetDetectedColliders()
    {
        return Physics2D.OverlapCircleAll(targetCheck.position, targetCheckRadius, targetLayer);
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(targetCheck.position, targetCheckRadius);
    }
}
