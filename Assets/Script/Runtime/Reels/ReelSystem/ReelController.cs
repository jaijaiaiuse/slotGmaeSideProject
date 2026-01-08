using UnityEngine;
using System.Collections;

namespace SlotGameFramework
{
    /// <summary>
    /// ReelSystem (ReelController)
    /// 只負責表現：開始轉、依序停輪、加速停輪（非瞬停）
    /// 不得知道流程狀態、Auto、Bet、Menu 等規則
    /// </summary>
    public class ReelController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private EventHub eventHub;

        [Header("Config")]
        [SerializeField] private int reelCount = 5;
        [SerializeField] private float normalStopInterval = 0.5f; // 一般停輪間隔
        [SerializeField] private float acceleratedStopInterval = 0.2f; // 加速停輪間隔
        [SerializeField] private float stopDecelerationTime = 0.3f; // 減速時間

        private StopProfile currentStopProfile = StopProfile.Normal;
        private SpinResult currentSpinResult;
        private bool isSpinning = false;
        private int currentStoppingReelIndex = 0;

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

            eventHub.OnReelSpinStart.AddListener(HandleReelSpinStart);
            eventHub.OnReelStopSequenceStart.AddListener(HandleReelStopSequenceStart);
            eventHub.OnReelStopAccelerationRequested.AddListener(HandleReelStopAccelerationRequested);
        }

        private void UnsubscribeFromEvents()
        {
            if (eventHub == null) return;

            eventHub.OnReelSpinStart.RemoveListener(HandleReelSpinStart);
            eventHub.OnReelStopSequenceStart.RemoveListener(HandleReelStopSequenceStart);
            eventHub.OnReelStopAccelerationRequested.RemoveListener(HandleReelStopAccelerationRequested);
        }

        #endregion

        #region 事件處理

        private void HandleReelSpinStart(SpinContext context)
        {
            // 開始轉輪（視覺表現）
            isSpinning = true;
            currentStoppingReelIndex = 0;
            // TODO: 實際的轉輪視覺邏輯
        }

        private void HandleReelStopSequenceStart(StopProfile profile, SpinResult result)
        {
            currentStopProfile = profile;
            currentSpinResult = result;
            StartCoroutine(StopSequenceCoroutine());
        }

        private void HandleReelStopAccelerationRequested()
        {
            // 切換到加速停輪
            if (isSpinning && currentStopProfile == StopProfile.Normal)
            {
                currentStopProfile = StopProfile.Accelerated;
            }
        }

        #endregion

        #region 停輪序列

        private IEnumerator StopSequenceCoroutine()
        {
            // 依序停輪
            for (int i = 0; i < reelCount; i++)
            {
                currentStoppingReelIndex = i;

                // 等待停輪間隔
                float interval = currentStopProfile == StopProfile.Accelerated 
                    ? acceleratedStopInterval 
                    : normalStopInterval;
                yield return new WaitForSeconds(interval);

                // 停輪（減速）
                yield return StartCoroutine(StopReelCoroutine(i));

                // TODO: 實際的停輪視覺邏輯
            }

            // 所有輪都停完
            isSpinning = false;
            eventHub?.OnReelsFullyStopped?.Invoke();
        }

        private IEnumerator StopReelCoroutine(int reelIndex)
        {
            // 減速時間（可根據 StopProfile 調整）
            float decelerationTime = currentStopProfile == StopProfile.Accelerated 
                ? stopDecelerationTime * 0.5f 
                : stopDecelerationTime;

            yield return new WaitForSeconds(decelerationTime);

            // TODO: 實際的停輪視覺邏輯（例如：動畫、音效等）
        }

        #endregion
    }
}

