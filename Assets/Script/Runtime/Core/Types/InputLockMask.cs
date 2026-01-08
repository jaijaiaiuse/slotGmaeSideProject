using System;

namespace SlotGameFramework
{
    /// <summary>
    /// InputLock 遮罩，定義哪些輸入被鎖定
    /// </summary>
    [Flags]
    public enum InputLockMask
    {
        None = 0,
        Spin = 1 << 0,
        Bet = 1 << 1,
        AutoSpin = 1 << 2,
        Turbo = 1 << 3,
        Menu = 1 << 4,
        SkipWin = 1 << 5
    }
}

