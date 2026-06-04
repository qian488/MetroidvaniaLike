using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class EntityVFX : MonoBehaviour
{
    private SpriteRenderer sr;
    private Entity entity;

    [Header("On Taking Damage VFX")]
    [SerializeField] private Material onDamageMaterial;
    [SerializeField] private float onDamageDuration = 0.2f;
    private Material originalMaterial;
    private Coroutine onDamageVFXCoroutine;

    [Header("On Doing Damage VFX")]
    [SerializeField] private Color hitVFXColor = Color.white;
    [SerializeField] private GameObject hitVFX;
    [SerializeField] private GameObject critHitVFX;

    [Header("Element Colors")]
    [SerializeField] private Color chillVFX = Color.cyan;
    [SerializeField] private Color burnVFX = Color.red;
    [SerializeField] private Color electrifyVFX = Color.yellow;
    private Color originalHitVFXColor;
    private Coroutine statusVFXCo;

    // ToDo:Ŀǰ����Ч������SpriteRenderer����ɫ��ռλʵ�֣��������Կ���ʹ��ParticleSystem��ʵ�ָ����ӵ�Ч����

    private void Awake()
    {
        entity = GetComponent<Entity>();
        sr = GetComponentInChildren<SpriteRenderer>();
        originalMaterial = sr.material;
        originalHitVFXColor = hitVFXColor;
    }

    public void CreateOnHitVFX(Transform target, bool isCrit)
    {
        GameObject hitPrefab = isCrit ? critHitVFX : hitVFX;
        GameObject vfx = Instantiate(hitPrefab, target.position, Quaternion.identity);
        vfx.GetComponentInChildren<SpriteRenderer>().color = hitVFXColor;

        if (entity.facingDirection == -1 && isCrit) vfx.transform.Rotate(0, 180, 0);
    }

    public void UpdateOnHitColor(ElementType elementType)
    {
        if(elementType == ElementType.Ice)
        {
            hitVFXColor = chillVFX;
        }
        
        if(elementType == ElementType.Fire)
        {
            hitVFXColor = burnVFX;
        }

        if(elementType == ElementType.Lightning)
        {
            hitVFXColor = electrifyVFX; 
        }

        if (elementType == ElementType.None)
        {
            hitVFXColor = originalHitVFXColor;
        } 
    }

    public void PlayOnStatusVFX(float duration, ElementType elementType)
    {
        if(elementType == ElementType.Ice)
        {
            StartCoroutine(PlayStatusVFXCo(duration, chillVFX));
        }
        
        if(elementType == ElementType.Fire)
        {
            StartCoroutine(PlayStatusVFXCo(duration, burnVFX));
        }

        if(elementType == ElementType.Lightning)
        {
            StartCoroutine(PlayStatusVFXCo(duration, electrifyVFX));
        }
    }

    public void StopAllVFX()
    {
        StopAllCoroutines();
        sr.color = Color.white;
        sr.material = originalMaterial;
    }

    private IEnumerator PlayStatusVFXCo(float duration, Color effectColor)
    {
        float tickInterval = 0.25f;
        float timeHasPassed = 0f;

        Color lightColor = effectColor * 1.2f;
        Color darkColor = effectColor * 0.8f;

        bool toggle = false;

        while(timeHasPassed < duration)
        {
            sr.color = toggle ? lightColor : darkColor;
            toggle = !toggle;

            yield return new WaitForSeconds(tickInterval);
            timeHasPassed += tickInterval;
        }

        sr.color = Color.white; // Reset color after effect ends
    }

    public void PlayOnDamageVFX()
    {
        if (onDamageVFXCoroutine != null)
        {
            StopCoroutine(onDamageVFXCoroutine);
        }
        onDamageVFXCoroutine = StartCoroutine(OnDamageVFXCo());
    }

    private IEnumerator OnDamageVFXCo()
    {
        sr.material = onDamageMaterial;
        sr.color = Color.white;
        yield return new WaitForSeconds(onDamageDuration * 0.5f);
        sr.color = Color.white;
        yield return new WaitForSeconds(onDamageDuration * 0.5f);
        sr.material = originalMaterial;
    }
}
