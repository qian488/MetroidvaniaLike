using System;
using System.Collections;
using UnityEngine;

namespace DemoFrameWork.UI
{
    /// <summary>
    /// 窗口缩放回弹动画：从小变大，略微超过正常尺寸再回弹到目标原本的缩放。
    /// </summary>
    public class ScaleBounceAni : AniComponent
    {
        [Tooltip("起始缩放系数（0=从无到有，1=从当前尺寸开始）")]
        [SerializeField] private float startScale = 0f;

        [Tooltip("峰值相对静止 scale 的倍数（如 1.08 表示先放大到 restScale 的 1.08 倍再回弹）")]
        [SerializeField] private float peakScale = 1.08f;

        [Tooltip("从小到峰值的时间")]
        [SerializeField] private float durationToPeak = 0.2f;

        [Tooltip("从峰值回弹到静止 scale 的时间")]
        [SerializeField] private float durationToNormal = 0.15f;

        public override void Animate(Transform target, Action callWhenFinished)
        {
            if (target == null)
            {
                callWhenFinished?.Invoke();
                return;
            }

            StopAllCoroutines();
            StartCoroutine(AnimateCo(target, callWhenFinished));
        }

        private IEnumerator AnimateCo(Transform target, Action callWhenFinished)
        {
            Vector3 restScale = target.localScale;
            if (restScale.x <= 0f || restScale.y <= 0f || restScale.z <= 0f)
                restScale = Vector3.one;

            Vector3 startVec = new Vector3(
                restScale.x * startScale,
                restScale.y * startScale,
                restScale.z * startScale);

            Vector3 peakVec = new Vector3(
                restScale.x * peakScale,
                restScale.y * peakScale,
                restScale.z * peakScale);

            target.localScale = startVec;

            // Start -> Peak (ease out)
            float elapsed = 0f;
            while (elapsed < durationToPeak)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = 1f - (1f - elapsed / durationToPeak) * (1f - elapsed / durationToPeak); // EaseOutQuad
                target.localScale = Vector3.Lerp(startVec, peakVec, t);
                yield return null;
            }

            // Peak -> Rest (ease out)
            elapsed = 0f;
            while (elapsed < durationToNormal)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = 1f - (1f - elapsed / durationToNormal) * (1f - elapsed / durationToNormal);
                target.localScale = Vector3.Lerp(peakVec, restScale, t);
                yield return null;
            }

            target.localScale = restScale;
            callWhenFinished?.Invoke();
        }
    }
}
