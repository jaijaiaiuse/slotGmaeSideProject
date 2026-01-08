namespace SlotGameFramework
{
    /// <summary>
    /// 開局上下文（含本局 Turbo 鎖定資訊）
    /// </summary>
    public class SpinContext
    {
        /// <summary>
        /// 本局是否為 Turbo 模式（開局時鎖定）
        /// </summary>
        public bool IsTurbo { get; set; }

        /// <summary>
        /// 當前投注額
        /// </summary>
        public int BetAmount { get; set; }

        public SpinContext()
        {
            IsTurbo = false;
            BetAmount = 0;
        }
    }
}

