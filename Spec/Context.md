# SlotGame 專案 Context（單一真相）

> 用途：此文件是「跨電腦 / 跨 Chat」的最小脈絡來源。任何重要變更先更新這份，再去改其他規格或程式。

## 1) 專案目標

-   建立一個 Unity 老虎機 Demo 的**可擴充框架**（可換演出/可加功能，避免硬耦合）。
-   優先確保：流程清晰、模組職責明確、未來能擴充（FG/蒐集進度等）。

## 2) 產品範圍（Scope）

-   **結果來源**：本地 RNG（Demo，不接 server）。
-   **盤面**：經典 **5x3**。
-   **得獎規則**：**Ways**。
-   **功能**：
    -   Free Game（FG）
    -   Collector / 蒐集進度（可影響觸發或獎勵）
    -   Auto Spin
    -   Turbo
    -   Skip Win（跳過播獎）

> 說明：FG/Collector **屬於本專案要做的功能**，但其「玩法規則」由 `Spec/SlotGame_Feature_Spec.md` 定義；`Spec/SlotGame_Framework_Spec.md` 保持在「共用框架層級」。

## 3) 非目標（Non-goals）

-   不處理金流/真實營運後台/反作弊/伺服器驗證（Demo 階段不做）。
-   不追求完整的工具鏈與內容編輯器（除非後續明確提出需求）。

## 4) 架構原則（必遵守）

-   **Domain/Application 不依賴 Unity**（Presentation/Infrastructure 才能碰 Unity API）。
-   **數學/結果（Spin/RNG/派彩）與演出（Reel/VFX/UI）解耦**。
-   流程以「狀態機（Flow）」統一管理；UI 只送意圖（Intent），不直接操控轉輪細節。
-   演出以「可組合序列（Sequencer/Commands）」處理，需支援：
    -   Turbo 加速倍率
    -   SkipWin 跳過播獎
    -   Cancel（切場景/中斷時可安全停止）

## 5) 核心資料（概念層級）

-   `GameState`：Credit、Bet、Mode(Base/FG)、FGRemaining、CollectorProgress、RngState(可重播)…
-   `SpinRequest`：押注/模式/seed/必要參數
-   `SpinResult`：盤面 symbols、ways wins、winAmount、觸發事件（+FG、collector +n…）

## 6) 工作流程（跟 AI 協作方式）

-   每次開新 Chat：
    -   先提供本檔（`Spec/Context.md`）
    -   要求 AI 先用 10 行內摘要「它理解的現況與下一步」，不一致先提問再繼續
-   任何「決策」要同步到：
    -   本檔的 Scope / 架構原則（若影響脈絡） -（建議後續再補）`Spec/Decisions.md` 用來記錄決策原因與日期

## 7) 參考來源（可追溯，但非單一真相）

-   `Spec/Chat/cursor_SlotDev.md`、`Spec/Chat/cursor_SlotDesign.md`：為對話匯出紀錄，僅供追溯；若與本檔衝突，以本檔為準（並視需要更新本檔）。

## 8) 未決問題（填寫區）

-   [ ] FG 觸發條件與發放規則？
-   [ ] Collector 進度計算方式（每局加值/依 symbol/依 win）？
-   [ ] Ways 的 wild 規則與支付表資料格式？
-   [ ] Turbo / SkipWin 對演出序列的具體行為定義？
