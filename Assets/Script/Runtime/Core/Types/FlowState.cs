namespace SlotGameFramework
{
    /// <summary>
    /// 流程狀態定義
    /// </summary>
    public enum FlowState
    {
        Idle,                    // 等待玩家操作
        Spinning,                // 轉輪轉動中
        Celebrating,             // 播獎中
        ReturnToIdleDelay        // 回 Idle 前的延遲
    }
}

