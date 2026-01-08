using UnityEngine;
using System.Collections;

namespace SlotGameFramework
{
    /// <summary>
    /// 遊戲流程狀態機（唯一權威）
    /// 負責：狀態切換、InputLock 決策、何時結算、何時觸發下一局（AutoSpin）
    /// </summary>
    public class GameFlow : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private EventHub eventHub;
        [SerializeField] private SpinService spinService;
        [SerializeField] private AutoSpinController autoSpinController;
        [SerializeField] private BetController betController;

        [Header("Config")]
        [SerializeField] private float returnToIdleDelaySeconds = 0.5f;

        // 當前狀態
        private FlowState currentState = FlowState.Idle;

        // 本局資料
        private SpinResult currentSpinResult;
        private bool currentSpinTurboLocked = false;

        // 延遲協程
        private Coroutine returnToIdleDelayCoroutine;

        private void Awake()
        {
            if (eventHub == null)
                eventHub = FindObjectOfType<EventHub>();

            if (spinService == null)
                spinService = GetComponent<SpinService>();

            if (autoSpinController == null)
                autoSpinController = FindObjectOfType<AutoSpinController>();

            if (betController == null)
                betController = FindObjectOfType<BetController>();
        }

        private void OnEnable()
        {
            SubscribeToEvents();
        }

        private void OnDisable()
        {
            UnsubscribeFromEvents();
        }

        private void Start()
        {
            // 初始化狀態
            ChangeState(FlowState.Idle);
        }

        #region 事件訂閱

        private void SubscribeToEvents()
        {
            if (eventHub == null) return;

            // UI → Flow (Intent)
            eventHub.OnSpinPressed.AddListener(HandleSpinPressed);
            eventHub.OnBetUp.AddListener(HandleBetUp);
            eventHub.OnBetDown.AddListener(HandleBetDown);
            eventHub.OnBetSet.AddListener(HandleBetSet);
            eventHub.OnAutoSpinToggled.AddListener(HandleAutoSpinToggled);
            eventHub.OnTurboToggled.AddListener(HandleTurboToggled);
            eventHub.OnMenuPressed.AddListener(HandleMenuPressed);

            // Systems → Flow (LifecycleEvent)
            eventHub.OnReelsFullyStopped.AddListener(HandleReelsFullyStopped);
            eventHub.OnWinPresentationCompleted.AddListener(HandleWinPresentationCompleted);
        }

        private void UnsubscribeFromEvents()
        {
            if (eventHub == null) return;

            eventHub.OnSpinPressed.RemoveListener(HandleSpinPressed);
            eventHub.OnBetUp.RemoveListener(HandleBetUp);
            eventHub.OnBetDown.RemoveListener(HandleBetDown);
            eventHub.OnBetSet.RemoveListener(HandleBetSet);
            eventHub.OnAutoSpinToggled.RemoveListener(HandleAutoSpinToggled);
            eventHub.OnTurboToggled.RemoveListener(HandleTurboToggled);
            eventHub.OnMenuPressed.RemoveListener(HandleMenuPressed);

            eventHub.OnReelsFullyStopped.RemoveListener(HandleReelsFullyStopped);
            eventHub.OnWinPresentationCompleted.RemoveListener(HandleWinPresentationCompleted);
        }

        #endregion

        #region 狀態管理

        private void ChangeState(FlowState newState)
        {
            if (currentState == newState) return;

            FlowState oldState = currentState;
            currentState = newState;

            // 通知狀態變更
            eventHub?.OnFlowStateChanged?.Invoke(newState);

            // 更新 InputLock
            UpdateInputLock();

            // 狀態進入邏輯
            OnStateEntered(newState, oldState);
        }

        private void OnStateEntered(FlowState newState, FlowState oldState)
        {
            switch (newState)
            {
                case FlowState.Idle:
                    OnIdleEntered();
                    break;
                case FlowState.Spinning:
                    OnSpinningEntered();
                    break;
                case FlowState.Celebrating:
                    OnCelebratingEntered();
                    break;
                case FlowState.ReturnToIdleDelay:
                    OnReturnToIdleDelayEntered();
                    break;
            }
        }

        private void OnIdleEntered()
        {
            // 檢查 AutoSpin
            if (autoSpinController != null && autoSpinController.IsEnabled)
            {
                // 延遲一幀後觸發下一局（避免狀態機循環）
                StartCoroutine(TriggerNextSpinAfterFrame());
            }
        }

        private IEnumerator TriggerNextSpinAfterFrame()
        {
            yield return null;
            HandleSpinPressed();
        }

        private void OnSpinningEntered()
        {
            // 鎖定本局 Turbo
            if (autoSpinController != null)
            {
                currentSpinTurboLocked = autoSpinController.IsTurboEnabled;
            }

            // 決定本局結果
            if (spinService != null && betController != null)
            {
                currentSpinResult = spinService.GenerateSpinResult(betController.CurrentBet);
            }

            // 開始轉輪
            SpinContext context = new SpinContext
            {
                IsTurbo = currentSpinTurboLocked,
                BetAmount = betController != null ? betController.CurrentBet : 0
            };
            eventHub?.OnReelSpinStart?.Invoke(context);

            // 開始依序停輪
            eventHub?.OnReelStopSequenceStart?.Invoke(StopProfile.Normal, currentSpinResult);
        }

        private void OnCelebratingEntered()
        {
            // 開始播獎
            if (currentSpinResult != null && currentSpinResult.HasWin)
            {
                eventHub?.OnWinPresentationStart?.Invoke(currentSpinResult);
            }
            else
            {
                // 沒有中獎，直接進入 ReturnToIdleDelay
                ChangeState(FlowState.ReturnToIdleDelay);
            }
        }

        private void OnReturnToIdleDelayEntered()
        {
            // 停止延遲協程（如果正在執行）
            if (returnToIdleDelayCoroutine != null)
            {
                StopCoroutine(returnToIdleDelayCoroutine);
            }

            // 開始延遲
            returnToIdleDelayCoroutine = StartCoroutine(ReturnToIdleDelayCoroutine());
        }

        private IEnumerator ReturnToIdleDelayCoroutine()
        {
            yield return new WaitForSeconds(returnToIdleDelaySeconds);
            ChangeState(FlowState.Idle);
        }

        #endregion

        #region InputLock 管理

        private void UpdateInputLock()
        {
            InputLockMask mask = GetInputLockMaskForState(currentState);
            eventHub?.OnInputLockChanged?.Invoke(mask);
        }

        private InputLockMask GetInputLockMaskForState(FlowState state)
        {
            switch (state)
            {
                case FlowState.Idle:
                    return InputLockMask.None; // 全部開啟

                case FlowState.Spinning:
                    return InputLockMask.Bet | InputLockMask.SkipWin; // Bet 和 SkipWin 關閉

                case FlowState.Celebrating:
                    return InputLockMask.Bet; // 只有 Bet 關閉

                case FlowState.ReturnToIdleDelay:
                    return InputLockMask.Spin | InputLockMask.Bet | InputLockMask.SkipWin; // Spin, Bet, SkipWin 關閉

                default:
                    return InputLockMask.None;
            }
        }

        #endregion

        #region Intent 處理

        private void HandleSpinPressed()
        {
            switch (currentState)
            {
                case FlowState.Idle:
                    // 開始新局
                    ChangeState(FlowState.Spinning);
                    break;

                case FlowState.Spinning:
                    // 加速停輪
                    eventHub?.OnReelStopAccelerationRequested?.Invoke();
                    break;

                case FlowState.Celebrating:
                    // SkipWin
                    eventHub?.OnWinPresentationSkipRequested?.Invoke();
                    ChangeState(FlowState.ReturnToIdleDelay);
                    break;

                case FlowState.ReturnToIdleDelay:
                    // 預設無效（避免破壞延遲目的）
                    break;
            }
        }

        private void HandleBetUp()
        {
            if (currentState == FlowState.Idle && betController != null)
            {
                betController.IncreaseBet();
                RefreshHud();
            }
        }

        private void HandleBetDown()
        {
            if (currentState == FlowState.Idle && betController != null)
            {
                betController.DecreaseBet();
                RefreshHud();
            }
        }

        private void HandleBetSet(int bet)
        {
            if (currentState == FlowState.Idle && betController != null)
            {
                betController.SetBet(bet);
                RefreshHud();
            }
        }

        private void HandleAutoSpinToggled(bool enabled)
        {
            // 任何狀態都可以切換 AutoSpin
            if (autoSpinController != null)
            {
                autoSpinController.SetEnabled(enabled);
                RefreshHud();
            }
        }

        private void HandleTurboToggled(bool enabled)
        {
            // 任何狀態都可以切換 Turbo（但本局 Turbo 已在開局時鎖定）
            if (autoSpinController != null)
            {
                autoSpinController.SetTurboEnabled(enabled);
                RefreshHud();
            }
        }

        private void HandleMenuPressed()
        {
            // Menu 任何時候可開，且不影響流程
            // 這裡可以觸發 Menu 開啟事件（如果需要）
        }

        #endregion

        #region LifecycleEvent 處理

        private void HandleReelsFullyStopped()
        {
            if (currentState != FlowState.Spinning) return;

            // 判斷是否中獎
            if (currentSpinResult != null && currentSpinResult.HasWin)
            {
                ChangeState(FlowState.Celebrating);
            }
            else
            {
                ChangeState(FlowState.ReturnToIdleDelay);
            }
        }

        private void HandleWinPresentationCompleted()
        {
            if (currentState != FlowState.Celebrating) return;

            ChangeState(FlowState.ReturnToIdleDelay);
        }

        #endregion

        #region HUD 刷新

        private void RefreshHud()
        {
            GameStateSnapshot snapshot = new GameStateSnapshot
            {
                CurrentState = currentState,
                CurrentBet = betController != null ? betController.CurrentBet : 0,
                Balance = 0, // TODO: 從 Balance 系統取得
                AutoSpinEnabled = autoSpinController != null && autoSpinController.IsEnabled,
                TurboEnabled = autoSpinController != null && autoSpinController.IsTurboEnabled,
                LastWinAmount = currentSpinResult != null ? currentSpinResult.WinAmount : 0
            };

            eventHub?.OnHudRefreshRequested?.Invoke(snapshot);
        }

        #endregion
    }
}

