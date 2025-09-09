using UnityEngine;
using System.Collections;

public class DissolveEffect : MonoBehaviour
{
    [Header("Dissolve Settings")]
    [SerializeField] private Material dissolveMaterial;
    [SerializeField] private float dissolveDuration = 1f;
    [SerializeField, Range(0, 1)] private float dissolveAmount = 0f;  
    [SerializeField, Range(0, 1)] private float outlineThickness = 0.1f;
    [SerializeField] private Color outlineColor = Color.magenta;
    [SerializeField] private float noiseScale = 250f;

    private Material matInstance;
    private SpriteRenderer sr;

    void Awake() {
        sr = GetComponentInChildren<SpriteRenderer>();
        if (sr == null) 
        {
            Debug.LogError("DissolveEffect: SpriteRenderer not found on the same GameObject!");
            return;
        }
    }

    public void StartDissolve() {
        matInstance = new Material(dissolveMaterial);
        sr.material = matInstance;

        // 只在开始时设置一次
        matInstance.SetFloat("_OutlineThickness", outlineThickness);
        matInstance.SetColor("_OutlineColor", outlineColor);
        matInstance.SetFloat("_NoiseScale", noiseScale);
        matInstance.SetFloat("_DissolveAmount", dissolveAmount);

        StartCoroutine(DissolveCoroutine());
    }

    private IEnumerator DissolveCoroutine() {
        float t = 0;
        while (t < dissolveDuration) {
            float amount = Mathf.Lerp(0.5f, 1f, t / dissolveDuration);
            sr.material = matInstance; // 防止材质被覆盖
            matInstance.SetFloat("_DissolveAmount", amount);
            // Debug.Log("_DissolveAmount: " + amount);
            // Debug.Log("Current Material: " + sr.material.name);
            t += Time.deltaTime;
            yield return null;
        }
        matInstance.SetFloat("_DissolveAmount", 1);
        sr.material = matInstance;
        Destroy(transform.root.gameObject);
    }

    // ToDo: 幽灵敌人可以复用此效果，将溶解的dissolveAmount设置为1
}