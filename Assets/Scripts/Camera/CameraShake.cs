using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    private static CameraShake instance;
    private Transform camTransform;
    private Vector3 originalPos;

    private void Awake()
    {
        instance = this;
        camTransform = transform;
        originalPos = camTransform.localPosition;
    }

    public static void Trigger(float intensity, float duration)
    {
        if (instance != null)
            instance.StartCoroutine(instance.ShakeCo(intensity, duration));
    }

    private IEnumerator ShakeCo(float intensity, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * intensity;
            float y = Random.Range(-1f, 1f) * intensity;
            camTransform.localPosition = originalPos + new Vector3(x, y, 0f);
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }
        camTransform.localPosition = originalPos;
    }
}
