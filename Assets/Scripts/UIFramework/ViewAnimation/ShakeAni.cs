using System;
using System.Collections;
using UnityEngine;

namespace DemoFrameWork.UI
{
    /// <summary>
    /// 窗口抖动动画：对 RectTransform 的 anchoredPosition 做短时抖动。
    /// </summary>
    public class ShakeAni : AniComponent
    {
        [Tooltip("抖动时长")]
        [SerializeField] private float duration = 0.4f;

        [Tooltip("抖动强度（像素）")]
        [SerializeField] private float strength = 25f;

        [Tooltip("振动次数")]
        [SerializeField] private int vibrato = 15;

        [Tooltip("随机度 (0~90 推荐)")]
        [SerializeField] private float randomness = 60f;

        [Tooltip("是否在结束时平滑淡出")]
        [SerializeField] private bool fadeOut = true;

        public override void Animate(Transform target, Action callWhenFinished)
        {
            if (target == null)
            {
                callWhenFinished?.Invoke();
                return;
            }

            var rect = target as RectTransform;
            if (rect == null)
            {
                callWhenFinished?.Invoke();
                return;
            }

            StopAllCoroutines();
            StartCoroutine(ShakeCo(rect, callWhenFinished));
        }

        private IEnumerator ShakeCo(RectTransform rect, Action callWhenFinished)
        {
            Vector2 originalPos = rect.anchoredPosition;
            float elapsed = 0f;
            float interval = duration / vibrato;
            float strengthDecay = fadeOut ? 1f : 1f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                if (fadeOut)
                    strengthDecay = 1f - elapsed / duration;

                float x = UnityEngine.Random.Range(-1f, 1f) * strength * strengthDecay;
                float r = UnityEngine.Random.Range(-1f, 1f) * randomness;
                float y = Mathf.Sin(r * Mathf.Deg2Rad) * strength * strengthDecay;

                rect.anchoredPosition = originalPos + new Vector2(x, y);
                yield return null;
            }

            rect.anchoredPosition = originalPos;
            callWhenFinished?.Invoke();
        }
    }
}
