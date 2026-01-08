using UnityEngine;
using System.Collections;

namespace SlotGameFramework
{
    /// <summary>
    /// PresentationSequencer：負責播獎（中獎的視覺/音效/計數等），並支援 SkipWin
    /// 不得自行驅動流程跳轉；只能回報播獎完成事件
    /// </summary>
    public class PresentationSequencer : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private EventHub eventHub;

        [Header("Config")]
        [SerializeField] private float presentationDuration = 2.0f; // 預設播獎時間

        private bool isPresenting = false;
        private bool skipRequested = false;
        private Coroutine presentationCoroutine;

        private void Awake()
        {
            if (eventHub == null)
                eventHub = FindObjectOfType<EventHub>();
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

            eventHub.OnWinPresentationStart.AddListener(HandleWinPresentationStart);
            eventHub.OnWinPresentationSkipRequested.AddListener(HandleWinPresentationSkipRequested);
        }

        private void UnsubscribeFromEvents()
        {
            if (eventHub == null) return;

            eventHub.OnWinPresentationStart.RemoveListener(HandleWinPresentationStart);
            eventHub.OnWinPresentationSkipRequested.RemoveListener(HandleWinPresentationSkipRequested);
        }

        #endregion

        #region 事件處理

        private void HandleWinPresentationStart(SpinResult result)
        {
            if (isPresenting)
            {
                // 如果正在播獎，先停止
                StopPresentation();
            }

            skipRequested = false;
            isPresenting = true;
            presentationCoroutine = StartCoroutine(PresentationCoroutine(result));
        }

        private void HandleWinPresentationSkipRequested()
        {
            skipRequested = true;
            StopPresentation();
        }

        #endregion

        #region 播獎邏輯

        private IEnumerator PresentationCoroutine(SpinResult result)
        {
            // TODO: 實際的播獎邏輯（視覺、音效、計數等）
            // 這裡只是 Demo 實現

            float elapsed = 0f;
            while (elapsed < presentationDuration && !skipRequested)
            {
                elapsed += Time.deltaTime;
                yield return null;
            }

            // 播獎完成
            CompletePresentation();
        }

        private void StopPresentation()
        {
            if (presentationCoroutine != null)
            {
                StopCoroutine(presentationCoroutine);
                presentationCoroutine = null;
            }

            // TODO: 停止播獎視覺/音效
        }

        private void CompletePresentation()
        {
            isPresenting = false;
            skipRequested = false;

            // 回報播獎完成
            eventHub?.OnWinPresentationCompleted?.Invoke();
        }

        #endregion
    }
}

