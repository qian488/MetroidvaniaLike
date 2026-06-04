using UnityEngine;
using UnityEngine.UI;

namespace DemoFrameWork.UI
{
    /// <summary>
    /// 框架级场景加载面板。ScreenId 与预制体资源名一致（默认：LoadingPanel）。
    /// </summary>
    public class LoadingPanelController : APanelController<LoadingPanelProperties>
    {
        [Tooltip("可选：仅不用 Slider、单独用 Image 时填写，且 Image Type 须为 Filled。使用标准 Slider 时请留空。")]
        [SerializeField] private Image _progressFill;

        [Tooltip("推荐：Unity Slider（min=0 max=1）。与上面 Fill 二选一即可。")]
        [SerializeField] private Slider _progressSlider;

        [Tooltip("勾选后在 Console 输出每次 SetLoadingProgress 的数值")]
        [SerializeField] private bool _debugLogProgress;

        private bool _warnedNoRefs;
        private bool _warnedFillType;
        private bool _warnedBothRefs;

        protected override void OnPropertiesSet()
        {
            if (Properties != null)
                Properties.Priority = PanelPriority.Blocker;
        }

        protected override void HierarchyFixOnShow()
        {
        }

        public void SetLoadingProgress(float progress)
        {
            float p = Mathf.Clamp01(progress);

            if (_progressFill == null && _progressSlider == null && !_warnedNoRefs)
            {
                _warnedNoRefs = true;
                Debug.LogWarning(
                    "[LoadingPanelController] 未绑定 Progress Fill 或 Progress Slider，进度不会显示。");
            }

            if (_progressSlider != null && _progressFill != null && !_warnedBothRefs)
            {
                _warnedBothRefs = true;
                Debug.Log(
                    "[LoadingPanelController] 同时绑定了 Slider 与 Progress Fill，将只使用 Slider。");
            }

            if (_progressSlider != null)
            {
                _progressSlider.value = p;
            }
            else if (_progressFill != null)
            {
                if (_progressFill.type != Image.Type.Filled && !_warnedFillType)
                {
                    _warnedFillType = true;
                    Debug.LogWarning(
                        "[LoadingPanelController] Progress Fill 的 Image Type 不是 Filled，请改为 Filled 或改用 Slider。");
                }
                _progressFill.fillAmount = p;
            }

            if (_debugLogProgress)
                Debug.Log($"[LoadingPanelController] progress={p:F3}");
        }

        protected override void AddListeners()
        {
        }

        protected override void RemoveListeners()
        {
        }
    }
}
