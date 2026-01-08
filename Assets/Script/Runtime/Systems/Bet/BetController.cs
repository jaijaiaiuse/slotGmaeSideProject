using UnityEngine;

namespace SlotGameFramework
{
    /// <summary>
    /// BetController：管理投注調整規則（上下限、步進表等）
    /// 必須遵守 InputLock：只有 Idle 允許調整（由 GameFlow 控制）
    /// </summary>
    public class BetController : MonoBehaviour
    {
        [Header("Config")]
        [SerializeField] private int minBet = 1;
        [SerializeField] private int maxBet = 100;
        [SerializeField] private int[] betSteps = { 1, 5, 10, 25, 50, 100 }; // 投注步進表

        private int currentBet;

        public int CurrentBet => currentBet;

        private void Awake()
        {
            // 初始化為最小投注
            currentBet = minBet;
        }

        /// <summary>
        /// 增加投注
        /// </summary>
        public void IncreaseBet()
        {
            int nextBet = GetNextBet(currentBet);
            if (nextBet <= maxBet)
            {
                currentBet = nextBet;
            }
        }

        /// <summary>
        /// 減少投注
        /// </summary>
        public void DecreaseBet()
        {
            int prevBet = GetPreviousBet(currentBet);
            if (prevBet >= minBet)
            {
                currentBet = prevBet;
            }
        }

        /// <summary>
        /// 設定投注
        /// </summary>
        public void SetBet(int bet)
        {
            currentBet = Mathf.Clamp(bet, minBet, maxBet);
        }

        /// <summary>
        /// 取得下一個投注值（根據步進表）
        /// </summary>
        private int GetNextBet(int current)
        {
            for (int i = 0; i < betSteps.Length; i++)
            {
                if (betSteps[i] > current)
                {
                    return betSteps[i];
                }
            }
            return maxBet;
        }

        /// <summary>
        /// 取得上一個投注值（根據步進表）
        /// </summary>
        private int GetPreviousBet(int current)
        {
            for (int i = betSteps.Length - 1; i >= 0; i--)
            {
                if (betSteps[i] < current)
                {
                    return betSteps[i];
                }
            }
            return minBet;
        }
    }
}

