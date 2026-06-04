using System.Collections;
using UnityEngine;

public class EntityStatusHandler : MonoBehaviour
{
    private Entity entity;
    private EntityVFX entityVFX;
    private EntityStats entityStats;
    private EntityHealth entityHealth;
    private ElementType currentEffect = ElementType.None;

    [Header("Electrify effect details")]
    [SerializeField] private GameObject lighingStrikeVFX;
    [SerializeField] private float currentCharge;
    [SerializeField] private float maximunCharge = 1f;
    private Coroutine electrifyCo;

    private void Awake()
    {
        entityStats = GetComponent<EntityStats>();
        entity = GetComponent<Entity>();
        entityHealth = GetComponent<EntityHealth>();
        entityVFX = GetComponent<EntityVFX>();
    }

    public void ApplyChillEffect(float duration, float slowMultplier)
    {
        float iceResistance = entityStats.GetElementalResistance(ElementType.Ice);
        float reducedDuration = duration * (1 - iceResistance);

        StartCoroutine(ChillEffectCo(duration, slowMultplier));
    }

    private IEnumerator ChillEffectCo(float duration, float slowMultplier)
    {
        entity.SlowDownEntity(duration, slowMultplier);
        currentEffect = ElementType.Ice;
        entityVFX.PlayOnStatusVFX(duration, ElementType.Ice);
        yield return new WaitForSeconds(duration);
        currentEffect = ElementType.None;
    }

    public void ApplyBurningEffect(float duration, float fireDamage)
    {
        float fireResistance = entityStats.GetElementalResistance(ElementType.Fire);
        float reducedDuration = duration * (1 - fireResistance);

        StartCoroutine(BurnEffectCo(reducedDuration, fireDamage));
    }
    // ToDo: ��ȼ�ո�Ϊ����Ч���������˺��������˺�ʹ����Ч�ļ���
    private IEnumerator BurnEffectCo(float duration, float totalDamage)
    {
        currentEffect = ElementType.Fire;
        entityVFX.PlayOnStatusVFX(duration, ElementType.Fire);

        int ticksPerSecond = 2;
        int tickCount = Mathf.CeilToInt(duration * ticksPerSecond);
        float damagePerTick = totalDamage / tickCount;
        float tickInterval = 1f / ticksPerSecond;

        for (int i = 0; i < tickCount; i++)
        {
            entityHealth.ReduceHealth(damagePerTick);
            yield return new WaitForSeconds(tickInterval);
        }

        currentEffect = ElementType.None;
    }

    public void ApplyElectrifyEffect(float duration, float damage, float charge)
    {
        float lightningResistance = entityStats.GetElementalResistance(ElementType.Lightning);
        float finalCharge = charge * (1 - lightningResistance);
        currentCharge += finalCharge;

        if(currentCharge >= maximunCharge)
        {
            DoLightningStrike(damage);
            StopElectrifyEffect();
            return;
        }

        if(electrifyCo != null)
        {
            StopCoroutine(electrifyCo);
        }

        electrifyCo = StartCoroutine(ElectrifyEffectCo(duration));
    }

    public void ClearStatusEffects()
    {
        currentEffect = ElementType.None;
        currentCharge = 0;
        entityVFX.StopAllVFX();
    }

    private void StopElectrifyEffect()
    {
        ClearStatusEffects();
    }

    private void DoLightningStrike(float damage)
    {
        Instantiate(lighingStrikeVFX, transform.position, Quaternion.identity);
        entityHealth.ReduceHealth(damage);
    }

    private IEnumerator ElectrifyEffectCo(float duration)
    {
        currentEffect = ElementType.Lightning;
        entityVFX.PlayOnStatusVFX(duration, ElementType.Lightning);

        yield return new WaitForSeconds(duration);
        StopElectrifyEffect();
    }

    public bool CanBeApplied(ElementType elementType)
    {
        if (elementType == ElementType.Lightning && currentEffect == ElementType.Lightning)
        {
            return true;
        }

        return currentEffect == ElementType.None; 
    }
}
