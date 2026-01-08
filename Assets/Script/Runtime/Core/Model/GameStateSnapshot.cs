namespace SlotGameFramework
{
    /// <summary>
    /// 遊戲狀態快照（用於 HUD 刷新）
    /// </summary>
    public class GameStateSnapshot
    {
        public FlowState CurrentState { get; set; }
        public int CurrentBet { get; set; }
        public int Balance { get; set; }
        public bool AutoSpinEnabled { get; set; }
        public bool TurboEnabled { get; set; }
        public int LastWinAmount { get; set; }

        public GameStateSnapshot()
        {
            CurrentState = FlowState.Idle;
            CurrentBet = 0;
            Balance = 0;
            AutoSpinEnabled = false;
            TurboEnabled = false;
            LastWinAmount = 0;
        }
    }
}

