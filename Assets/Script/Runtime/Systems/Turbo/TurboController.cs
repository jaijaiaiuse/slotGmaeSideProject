using UnityEngine;

namespace SlotGameFramework
{
    /// <summary>
    /// TurboController：Turbo 狀態/設定（本局鎖定規則由 Flow 實施）
    /// 注意：Turbo 功能目前整合在 AutoSpinController 中，此為預留的獨立控制器
    /// </summary>
    public class TurboController : MonoBehaviour
    {
        private bool isTurboEnabled = false;

        public bool IsTurboEnabled => isTurboEnabled;

        /// <summary>
        /// 設定 Turbo 啟用狀態
        /// </summary>
        public void SetTurboEnabled(bool enabled)
        {
            isTurboEnabled = enabled;
        }
    }
}

