using System.Collections;
using TMPro;
using UnityEngine;

public class DamageNumber : MonoBehaviour
{
    [SerializeField] private float floatSpeed = 1.5f;
    [SerializeField] private float fadeDuration = 0.6f;
    [SerializeField] private float randomOffset = 0.5f;

    private TextMeshPro textMesh;
    private Color textColor;
    private float timer;

    private void Awake()
    {
        textMesh = gameObject.AddComponent<TextMeshPro>();
        textMesh.fontSize = 4;
        textMesh.alignment = TextAlignmentOptions.Center;
        textMesh.sortingOrder = 100;
        MeshRenderer mr = GetComponent<MeshRenderer>();
        if (mr != null) mr.sortingOrder = 100;
    }

    public void Show(float damage, bool isCrit, Color? elementColor = null)
    {
        if (textMesh == null) return;

        textMesh.text = Mathf.RoundToInt(damage).ToString();
        textColor = elementColor ?? Color.white;

        if (isCrit)
        {
            textMesh.text += "!";
            textMesh.fontSize *= 1.5f;
            textColor = Color.yellow;
        }

        textMesh.color = textColor;

        Vector3 offset = new Vector3(Random.Range(-randomOffset, randomOffset), Random.Range(0f, randomOffset), 0f);
        transform.position += offset;

        timer = fadeDuration;
        StartCoroutine(FloatAndFadeCo());
    }

    private IEnumerator FloatAndFadeCo()
    {
        Vector3 startPos = transform.position;
        while (timer > 0f)
        {
            timer -= Time.deltaTime;
            transform.position = startPos + Vector3.up * (floatSpeed * (fadeDuration - timer));
            textColor.a = Mathf.Clamp01(timer / fadeDuration);
            textMesh.color = textColor;
            yield return null;
        }
        Destroy(gameObject);
    }

    public static void SpawnAt(GameObject prefab, Vector3 position, float damage, bool isCrit, Color? elementColor = null)
    {
        if (prefab == null) return;

        GameObject obj = Instantiate(prefab, position, Quaternion.identity);
        DamageNumber dn = obj.GetComponent<DamageNumber>();
        if (dn != null)
            dn.Show(damage, isCrit, elementColor);
    }
}
