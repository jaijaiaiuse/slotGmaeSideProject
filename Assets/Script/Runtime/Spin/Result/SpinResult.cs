namespace SlotGameFramework
{
    /// <summary>
    /// 本局結果資料（由 SpinService 產生）
    /// </summary>
    public class SpinResult
    {
        /// <summary>
        /// 停輪資訊（例如：每個 reel 的最終 symbol 位置）
        /// </summary>
        public int[] ReelStops { get; set; }

        /// <summary>
        /// 是否中獎
        /// </summary>
        public bool HasWin { get; set; }

        /// <summary>
        /// 贏分（總贏分）
        /// </summary>
        public int WinAmount { get; set; }

        /// <summary>
        /// 播獎所需資料（可擴充，例如：中獎線路、symbol 組合等）
        /// </summary>
        public object PresentationData { get; set; }

        public SpinResult()
        {
            ReelStops = new int[0];
            HasWin = false;
            WinAmount = 0;
            PresentationData = null;
        }
    }
}

