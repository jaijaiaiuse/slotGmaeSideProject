using UnityEngine;

namespace SlotGameFramework
{
    /// <summary>
    /// SpinService：在「按下 Spin 開局」時決定本局結果（Demo 用本地 RNG）
    /// </summary>
    public class SpinService : MonoBehaviour
    {
        [Header("Config")]
        [SerializeField] private int reelCount = 5; // 預設 5 輪
        [SerializeField] private int symbolsPerReel = 10; // 每輪的 symbol 數量
        [SerializeField] private float winProbability = 0.3f; // 中獎機率（Demo 用）

        /// <summary>
        /// 產生本局結果
        /// </summary>
        public SpinResult GenerateSpinResult(int betAmount)
        {
            SpinResult result = new SpinResult();

            // 決定停輪位置（Demo：隨機）
            result.ReelStops = new int[reelCount];
            for (int i = 0; i < reelCount; i++)
            {
                result.ReelStops[i] = Random.Range(0, symbolsPerReel);
            }

            // 決定是否中獎（Demo：簡單機率）
            result.HasWin = Random.value < winProbability;

            if (result.HasWin)
            {
                // Demo：簡單計算贏分（可擴充為 Paytable 查詢）
                result.WinAmount = betAmount * Random.Range(1, 5);
            }
            else
            {
                result.WinAmount = 0;
            }

            // PresentationData 可擴充（例如：中獎線路、symbol 組合等）
            result.PresentationData = null;

            return result;
        }
    }
}

