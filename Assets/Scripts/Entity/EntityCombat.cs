using System.Collections;
using UnityEngine;

public class EntityCombat : MonoBehaviour
{
    private EntityVFX vfx;
    private EntityStats stats;
    private Entity entity;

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

    [Header("Hit feedback")]
    [SerializeField] private float hitStopDuration = 0.08f;
    [SerializeField] private float hitStopTimeScale = 0.05f;
    [SerializeField] private float cameraShakeIntensity = 0.3f;

    private float damageMultiplier = 1f;
    public void SetAttackDamageMultiplier(float multiplier) => damageMultiplier = multiplier;

    protected void Awake()
    {
        vfx = GetComponent<EntityVFX>();
        stats = GetComponent<EntityStats>();
        entity = GetComponent<Entity>();
    }

    public void PerformAttack()
    {
        foreach (var target in GetDetectedColliders())
        {
            IDamageable damageable = target.GetComponent<IDamageable>();

            if (damageable == null) continue;

            float damage = stats.GetPhysicalDamage(out bool isCrit) * damageMultiplier;
            float elementalDamage = stats.GetElementalDamage(out ElementType elementType, 0.6f) * damageMultiplier;

            bool targetGoHit = damageable.TakeDamage(damage, elementalDamage , elementType, transform);

            if(elementType != ElementType.None) ApplyStatusEffect(target.transform, elementType);

            if (targetGoHit)
            {
                StartCoroutine(HitStopCo(hitStopDuration));

                if (isCrit)
                    TriggerCameraShake();

                vfx.UpdateOnHitColor(elementType);
                vfx.CreateOnHitVFX(target.transform, isCrit);

                EntityHealth targetHealth = target.GetComponent<EntityHealth>();
                if (targetHealth != null)
                {
                    float totalDamage = damage + elementalDamage;
                    Color? elementColor = elementType == ElementType.Fire ? Color.red :
                                          elementType == ElementType.Ice ? Color.cyan :
                                          elementType == ElementType.Lightning ? Color.yellow : null;
                    targetHealth.SpawnDamageNumber(totalDamage, isCrit, elementColor);
                }
            }
        }
    }

    private IEnumerator HitStopCo(float duration)
    {
        Time.timeScale = hitStopTimeScale;
        yield return new WaitForSecondsRealtime(duration);
        Time.timeScale = 1f;
    }

    private void TriggerCameraShake()
    {
        CameraShake.Trigger(cameraShakeIntensity, 0.15f);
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
