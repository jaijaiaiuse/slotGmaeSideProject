using UnityEngine;
using UnityEngine.UI;

namespace SlotGameFramework
{
    /// <summary>
    /// AutoSpinController：僅管理 enabled 狀態（可隨時切換）
    /// 不得直接開局；由 Flow 在回 Idle 時決定是否觸發下一局
    /// </summary>
    public class AutoSpinController : MonoBehaviour
    {
        private bool isEnabled = false;
        private bool isTurboEnabled = false;

        public bool IsEnabled => isEnabled;
        public bool IsTurboEnabled => isTurboEnabled;
        private Button btn;

        /// <summary>
        /// 設定 AutoSpin 啟用狀態
        /// </summary>
        public void SetEnabled(bool enabled)
        {
            isEnabled = enabled;
        }

        /// <summary>
        /// 設定 Turbo 啟用狀態
        /// </summary>
        public void SetTurboEnabled(bool enabled)
        {
            isTurboEnabled = enabled;
            btn.onClick.AddListener(() => Debug.Log("HIHIHIHI"));
        }
    }
}

