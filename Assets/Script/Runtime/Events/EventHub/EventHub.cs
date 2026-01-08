using UnityEngine;
using UnityEngine.Events;

namespace SlotGameFramework
{
    /// <summary>
    /// UnityEvent 事件中心（EventHub）
    /// 承接 UI→Flow 的 Intent、Flow→Systems 的 Command、Systems→Flow 的 LifecycleEvent
    /// </summary>
    public class EventHub : MonoBehaviour
    {
        #region UI → Flow (Intent)
        
        [Header("UI → Flow (Intent)")]
        public UnityEvent OnSpinPressed;
        public UnityEvent OnBetUp;
        public UnityEvent OnBetDown;
        public UnityEventInt OnBetSet;
        public UnityEventBool OnAutoSpinToggled;
        public UnityEventBool OnTurboToggled;
        public UnityEvent OnMenuPressed;

        #endregion

        #region Flow → Systems (Command)

        [Header("Flow → Systems (Command)")]
        public UnityEventFlowState OnFlowStateChanged;
        public UnityEventInputLockMask OnInputLockChanged;
        public UnityEventSpinContext OnReelSpinStart;
        public UnityEventStopProfileSpinResult OnReelStopSequenceStart;
        public UnityEvent OnReelStopAccelerationRequested;
        public UnityEventSpinResult OnWinPresentationStart;
        public UnityEvent OnWinPresentationSkipRequested;
        public UnityEventGameStateSnapshot OnHudRefreshRequested;

        #endregion

        #region Systems → Flow (LifecycleEvent)

        [Header("Systems → Flow (LifecycleEvent)")]
        public UnityEvent OnReelsFullyStopped;
        public UnityEvent OnWinPresentationCompleted;

        #endregion

        private void Awake()
        {
            // 初始化所有事件（如果為 null）
            InitializeEvents();
        }

        private void InitializeEvents()
        {
            OnSpinPressed ??= new UnityEvent();
            OnBetUp ??= new UnityEvent();
            OnBetDown ??= new UnityEvent();
            OnBetSet ??= new UnityEventInt();
            OnAutoSpinToggled ??= new UnityEventBool();
            OnTurboToggled ??= new UnityEventBool();
            OnMenuPressed ??= new UnityEvent();

            OnFlowStateChanged ??= new UnityEventFlowState();
            OnInputLockChanged ??= new UnityEventInputLockMask();
            OnReelSpinStart ??= new UnityEventSpinContext();
            OnReelStopSequenceStart ??= new UnityEventStopProfileSpinResult();
            OnReelStopAccelerationRequested ??= new UnityEvent();
            OnWinPresentationStart ??= new UnityEventSpinResult();
            OnWinPresentationSkipRequested ??= new UnityEvent();
            OnHudRefreshRequested ??= new UnityEventGameStateSnapshot();

            OnReelsFullyStopped ??= new UnityEvent();
            OnWinPresentationCompleted ??= new UnityEvent();
        }
    }

    #region UnityEvent 擴充類別

    [System.Serializable]
    public class UnityEventInt : UnityEvent<int> { }

    [System.Serializable]
    public class UnityEventBool : UnityEvent<bool> { }

    [System.Serializable]
    public class UnityEventFlowState : UnityEvent<FlowState> { }

    [System.Serializable]
    public class UnityEventInputLockMask : UnityEvent<InputLockMask> { }

    [System.Serializable]
    public class UnityEventSpinContext : UnityEvent<SpinContext> { }

    [System.Serializable]
    public class UnityEventStopProfileSpinResult : UnityEvent<StopProfile, SpinResult> { }

    [System.Serializable]
    public class UnityEventSpinResult : UnityEvent<SpinResult> { }

    [System.Serializable]
    public class UnityEventGameStateSnapshot : UnityEvent<GameStateSnapshot> { }

    #endregion
}

