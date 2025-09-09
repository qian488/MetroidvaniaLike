using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

[Serializable]
public class Buff
{
    public StatType type;
    public float value;
}

public class ObjectBuff : MonoBehaviour
{
    private SpriteRenderer sr;
    private EntityStats statsToModifier;

    [Header("Buff details")]
    [SerializeField] private Buff[] buffs;
    [SerializeField] private string buffName;
    [SerializeField] private float buffDuration = 8f;
    [SerializeField] private bool canBeUsed = true;

    [Header("float details")]
    [SerializeField] private float floatSpeed = 1f;
    [SerializeField] private float floatRange = 0.2f;
    private Vector3 startPosition;

    private void Awake()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
        startPosition = transform.position;
    }

    private void Update()
    {
        float yOffset = Mathf.Cos(floatSpeed * Time.deltaTime) * floatRange;
        transform.position = startPosition + new Vector3(0, yOffset);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!canBeUsed) return;
        statsToModifier = collision.GetComponent<EntityStats>();
        StartCoroutine(BuffCo(buffDuration));
    }

    private IEnumerator BuffCo(float buffDuration)
    {
        canBeUsed = false;
        sr.color = Color.clear;

        Debug.Log("Buff is applied for : " +  buffDuration);
        ApplyBuff(true);

        yield return new WaitForSeconds(buffDuration);

        Debug.Log("Buff is removed");
        ApplyBuff(false);

        Destroy(gameObject);
    }

    private void ApplyBuff(bool apply)
    {
        foreach (var buff in buffs)
        {
            if (apply)
            {
                statsToModifier.GetStatByType(buff.type).AddModifier(buff.value, buffName);
            }
            else
            {
                statsToModifier.GetStatByType(buff.type).RemoveModifier(buffName);
            }
        }
    }
}
