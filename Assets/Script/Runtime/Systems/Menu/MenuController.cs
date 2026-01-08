using UnityEngine;

namespace SlotGameFramework
{
    /// <summary>
    /// MenuController：Menu 任何時候可開，且不影響流程（不暫停、不改狀態、不鎖 Input）
    /// </summary>
    public class MenuController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private EventHub eventHub;

        [Header("Config")]
        [SerializeField] private GameObject menuPanel;

        private bool isMenuOpen = false;

        private void Awake()
        {
            if (eventHub == null)
                eventHub = FindObjectOfType<EventHub>();

            if (menuPanel != null)
            {
                menuPanel.SetActive(false);
            }
        }

        private void OnEnable()
        {
            SubscribeToEvents();
        }

        private void OnDisable()
        {
            UnsubscribeFromEvents();
        }

        #region 事件訂閱

        private void SubscribeToEvents()
        {
            if (eventHub == null) return;
            eventHub.OnMenuPressed.AddListener(HandleMenuPressed);
        }

        private void UnsubscribeFromEvents()
        {
            if (eventHub == null) return;
            eventHub.OnMenuPressed.RemoveListener(HandleMenuPressed);
        }

        #endregion

        #region 事件處理

        private void HandleMenuPressed()
        {
            ToggleMenu();
        }

        #endregion

        #region Menu 邏輯

        /// <summary>
        /// 切換選單開關
        /// </summary>
        public void ToggleMenu()
        {
            isMenuOpen = !isMenuOpen;

            if (menuPanel != null)
            {
                menuPanel.SetActive(isMenuOpen);
            }

            // TODO: 其他選單相關邏輯（例如：音效、動畫等）
        }

        /// <summary>
        /// 關閉選單
        /// </summary>
        public void CloseMenu()
        {
            if (isMenuOpen)
            {
                ToggleMenu();
            }
        }

        #endregion
    }
}

