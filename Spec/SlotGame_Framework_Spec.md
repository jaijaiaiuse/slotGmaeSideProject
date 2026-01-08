## SlotGame Framework Spec (v1)

### 文件目的

-   **目標**：定義老虎機 Demo 專案的「共用遊戲框架」規格，使後續新增玩法（如連消、Respin、特殊模式）時能擴充而不推翻既有架構。
-   **輸出位置**：本 repo 現有 `Spec/` 目錄，因此本文件存放於 `Spec/SlotGame_Framework_Spec.md`。

### 範圍 / 非範圍

-   **範圍**
    -   共用流程：Spin → 轉輪 → 停輪 → 播獎(若有) → 結算 → 回 Idle
    -   共用功能：轉輪、投注調整、AutoSpin、Turbo、SkipWin、Menu、InputLock
    -   統一事件機制：以 **UnityEvent** 作為事件中心（EventHub）
    -   可擴充點：提供日後玩法插入點（不定義玩法細節）
-   **非範圍**
    -   數學機率、RTP、ReelStrips 內容、Paytable 設計
    -   Symbol 規格、FG/蒐集/特殊模式的具體規則
    -   Log/回放/分析事件（若需要再另立 spec）
    -   任何實作細節（此文件只描述規格與責任邊界）

---

### 名詞表

-   **Flow**：遊戲流程狀態機（唯一權威）
-   **FlowState**：流程狀態（Idle/Spinning/Celebrating/ReturnToIdleDelay）
-   **Intent**：玩家意圖（由 UI 送往 Flow，例如按下 Spin）
-   **Command**：Flow 對系統的指令（對 Reel/Presentation/HUD）
-   **LifecycleEvent**：系統回報給 Flow 的生命週期事件（例如最後一輪停完）
-   **InputLock**：由 Flow 決定的 UI 可用性（哪些按鈕開/關）
-   **Turbo**：速度模式切換（本局開始前鎖定）
-   **SkipWin**：跳過播獎（本局播獎中可觸發）
-   **AutoSpin**：自動連續開局（可隨時切換，影響「本局結束後是否下一局」）

---

### 高層架構（模組與責任邊界）

-   **GameFlow**
    -   **必須**是流程的唯一權威：狀態切換、InputLock 決策、何時結算、何時觸發下一局（AutoSpin）。
    -   **必須**只透過 EventHub 收/發事件，不直接被 UI 或 Reel 互相硬耦合。
-   **EventHub (UnityEvent)**
    -   **必須**承接 UI→Flow 的 Intent、Flow→Systems 的 Command、Systems→Flow 的 LifecycleEvent。
    -   **應**維持語意清晰的事件命名與最小必要 payload。
-   **SpinService**
    -   **必須**在「按下 Spin 開局」時就決定本局結果（Demo 用本地 RNG）。
    -   **應**把結果資料封裝成 Flow 可用的 Result（不要求固定資料結構，但需支援：停輪資訊、是否中獎、播獎所需資料）。
-   **ReelSystem (ReelController)**
    -   **只負責表現**：開始轉、依序停輪、加速停輪（非瞬停）。
    -   **不得**知道流程狀態、Auto、Bet、Menu 等規則。
    -   **必須**在「最後一輪停完」後回報 `ReelsFullyStopped`。
-   **PresentationSequencer**
    -   負責播獎（中獎的視覺/音效/計數等），並支援 **SkipWin**。
    -   **不得**自行驅動流程跳轉；只能回報播獎完成事件。
-   **BetController**
    -   管理投注調整規則（上下限、步進表等）。
    -   **必須**遵守 InputLock：只有 Idle 允許調整。
-   **AutoSpinController**
    -   僅管理 `enabled: bool`（可隨時切換）。
    -   **不得**直接開局；由 Flow 在回 Idle 時決定是否觸發下一局。
-   **MenuController**
    -   Menu **任何時候可開**，且 **不影響流程**（不暫停、不改狀態、不鎖 Input）。

---

### 專案資料夾分層（Project Layout）

> 目的：讓「共用框架」與「玩法內容」分離，後續新增連消/Respin/特殊模式時只新增模組，不改既有結構。

#### Repo Root

-   `Spec/`
    -   放所有規格文件（包含本文件 `SlotGame_Framework_Spec.md`）
    -   規則：Spec 與 Unity `Assets/` 分離，避免文件散落或被打包流程影響

#### Unity（Assets）推薦分層

> 建議所有老虎機框架統一收斂到單一根目錄，避免散落在 `Assets/Script/` 等泛用資料夾。

```
Assets/
  Script/
    Runtime/
      Core/
        Types/                 # 共用 enum/struct/DTO（FlowState、InputLockMask...）
        Model/                 # GameState/Snapshot 等純資料
        Config/                # 可配置參數/概念（returnToIdleDelaySeconds、StopProfile）
      Events/
        EventHub/              # UnityEvent 事件中心（Intent/Command/Lifecycle）
        Payloads/              # UnityEvent payload 類型（若需要）
      Flow/
        GameFlow/              # 流程狀態機（唯一權威）
        Policies/              # InputLock Policy、狀態轉移/時序規則
      Spin/
        SpinService/           # 本地 RNG / 結果產生（按下 Spin 決定結果）
        Result/                # SpinResult（概念性資料結構）
      Reels/
        ReelSystem/            # 轉輪表現（Start/StopSequence/Accelerate）
        Views/                 # ReelView/SymbolView（純表現）
        Profiles/              # StopProfile（Normal/Accelerated 與參數概念）
      Presentation/
        Sequencer/             # 播獎序列器（SkipWin、完成回報）
        Steps/                 # （預留）播獎步驟抽象/段落
      UI/
        HUD/                   # 顯示：credit/bet/win/state
        Input/                 # UI 將操作轉為 Intent（綁 EventHub）
        Binding/               # InputLockBinder（套用 interactable）
      Systems/
        Bet/                   # BetController（Idle 可調）
        AutoSpin/              # AutoSpinController（bool 狀態）
        Menu/                  # MenuController（任何時候可開，不影響 Flow）
        Turbo/                 # Turbo 狀態/設定（本局鎖定規則由 Flow 實施）
      Features/                # （預留）玩法擴充：Cascade/Respin/SpecialMode...
      Infrastructure/          # （預留）外部依賴抽象（存檔、音效服務等）
    Editor/
      Tools/                   # 自訂 inspector/工具（僅 Editor）
    Tests/
      EditMode/
      PlayMode/
```

#### 分層規則（必須）

-   `Runtime/Flow` **不得**直接引用 `Runtime/UI`（UI 只能送 Intent、被動接收 Command/InputLock）
-   `Runtime/Reels`、`Runtime/Presentation` **不得**決定流程（只能依 Command 播放，並回報 LifecycleEvent）
-   `Runtime/Events` 是跨模組溝通入口（UnityEvent）
-   `Runtime/Features` 只能透過 Flow 提供的插入點接入，不可繞過 Flow 直接操控 Reel/Presentation

#### 整理策略（僅規劃，不含本次實作）

-   若現有程式碼散落在 `Assets/Script/`：優先把「共用框架」相關內容收斂到 `Assets/SlotGame/Runtime/**`。
-   玩法或暫時無法歸類的內容，可先放 `Runtime/Features/` 或 `Runtime/Infrastructure/`，待規格更完整再拆細。

---

### 流程狀態機（一般玩法 v1）

#### 狀態定義

-   **Idle**
    -   等待玩家操作：Spin / Bet / Auto / Turbo / Menu
-   **Spinning**
    -   轉輪轉動中，並將依序停輪至「最後一輪停完」
    -   允許再次按 Spin 以「加速停輪流程」
-   **Celebrating**
    -   播獎中
    -   允許按 Spin 以 SkipWin（立即終止播獎段落，進入 ReturnToIdleDelay）
-   **ReturnToIdleDelay**
    -   固定延遲（預設 0.5 秒），避免連點/流程過快
    -   延遲結束後回 Idle；若 AutoSpin 開啟，回 Idle 後立刻進入下一局

#### 狀態轉移（Mermaid）

```mermaid
stateDiagram-v2
  [*] --> Idle

  Idle --> Spinning: SpinPressed
  Spinning --> Celebrating: ReelsFullyStopped_and_HasWin
  Spinning --> ReturnToIdleDelay: ReelsFullyStopped_and_NoWin
  Celebrating --> ReturnToIdleDelay: WinPresentationCompleted
  Celebrating --> ReturnToIdleDelay: SpinPressed_as_SkipWin
  ReturnToIdleDelay --> Idle: DelayElapsed

  Idle --> Idle: MenuPressed
  Spinning --> Spinning: MenuPressed
  Celebrating --> Celebrating: MenuPressed
  ReturnToIdleDelay --> ReturnToIdleDelay: MenuPressed
```

#### 關鍵時序規則（必須/應）

-   **結果決定時機**
    -   **必須**：在 Idle 收到 `SpinPressed` 的當下決定本局結果（SpinService）。
-   **停輪完成門檻**
    -   **必須**：直到「最後一輪停完」才允許進入後續（判斷中獎/播獎/結算）。
-   **加速停輪（非瞬停）**
    -   **必須**：Spinning 期間再次 `SpinPressed` 代表「加速停輪流程」，仍要保持依序停輪。
-   **AutoSpin 生效時機**
    -   **必須**：AutoSpin 可隨時切換；但只在「本局結束回到 Idle」時判斷是否下一局。
-   **Turbo 生效時機**
    -   **必須**：Turbo 可隨時切換；但「本局 Turbo 模式」在 **開局前（進入 Spinning 前）鎖定**。
    -   **應**：中途切換 Turbo 不改變本局速度，只影響下一局。
-   **ReturnToIdleDelay 可配置**
    -   **必須**：`returnToIdleDelaySeconds` 可調整，允許 0（無延遲）。

---

### 玩家輸入語意（Intent Spec）

-   **SpinPressed**
    -   Idle：開始新局（決定結果、鎖定本局 Turbo）
    -   Spinning：請求加速停輪（StopProfile 切換為 Accelerated）
    -   Celebrating：SkipWin（終止播獎段落）
    -   ReturnToIdleDelay：**預設無效**（避免破壞延遲目的；可保留為可配置行為）
-   **BetUp / BetDown / BetSet**
    -   Idle：生效
    -   其他狀態：無效（由 InputLock 鎖定）
-   **AutoSpinToggled(true/false)**
    -   任何狀態：立即更新 AutoSpin 狀態
    -   不中斷當局；僅影響「本局結束後是否繼續」
-   **TurboToggled(true/false)**
    -   任何狀態：立即更新 Turbo toggle
    -   本局是否 Turbo：只在開局那刻鎖定
-   **MenuPressed**
    -   任何狀態：開啟 Menu（不影響流程）

---

### InputLock Policy（UI 可用性矩陣）

> 原則：InputLock 由 Flow 單點決策，UI 僅被動套用。

| FlowState         |               Spin | Bet |         AutoSpin |            Turbo | Menu | SkipWin(獨立鍵) |
| ----------------- | -----------------: | --: | ---------------: | ---------------: | ---: | --------------: |
| Idle              |                 開 |  開 |               開 |               開 |   開 |              關 |
| Spinning          |     開（加速停輪） |  關 | 開（僅影響下局） | 開（僅影響下局） |   開 |              關 |
| Celebrating       | 開（等同 SkipWin） |  關 | 開（僅影響下局） | 開（僅影響下局） |   開 |              開 |
| ReturnToIdleDelay |         關（預設） |  關 | 開（僅影響下局） | 開（僅影響下局） |   開 |              關 |

備註：

-   **Spin 在 ReturnToIdleDelay 預設關閉**：符合「避免連點/流程過快」目的；若日後需要可做成可配置。
-   SkipWin 可不做獨立按鈕：已由 Spin 在 Celebrating 覆蓋語意。

---

### UnityEvent 事件中心（EventHub）規格

#### 事件分層

-   **UI → Flow（Intent）**
    -   `OnSpinPressed`
    -   `OnBetUp/OnBetDown/OnBetSet`
    -   `OnAutoSpinToggled(bool)`
    -   `OnTurboToggled(bool)`
    -   `OnMenuPressed`
-   **Flow → Systems（Command）**
    -   `OnFlowStateChanged(FlowState)`
    -   `OnInputLockChanged(InputLockMask)`
    -   `OnReelSpinStart(SpinContext)`（含本局 Turbo 鎖定資訊）
    -   `OnReelStopSequenceStart(StopProfile, SpinResult)`（開始依序停輪）
    -   `OnReelStopAccelerationRequested()`（Spinning 再按 Spin）
    -   `OnWinPresentationStart(SpinResult)`
    -   `OnWinPresentationSkipRequested()`
    -   `OnHudRefreshRequested(GameStateSnapshot)`
-   **Systems → Flow（LifecycleEvent）**
    -   `OnReelsFullyStopped`
    -   `OnWinPresentationCompleted`

#### 命名規範（建議）

-   **Intent**：`On + 動作 + 動詞過去式/受詞`（例：OnSpinPressed）
-   **Command**：`On + 目標系統 + 行為`（例：OnReelStopSequenceStart）
-   **LifecycleEvent**：`On + 系統 + 狀態完成`（例：OnReelsFullyStopped）

#### Inspector 綁定原則（建議）

-   UI 元件 **只綁 EventHub 的 Intent Invoke**（不直接呼叫 Flow/Reel）。
-   Flow/Systems 以程式方式向 EventHub 訂閱（較容易版本控管與除錯）。

---

### Reel 停輪 Profile 抽象（為擴充而設）

-   **StopProfile.Normal**
    -   一般停輪節奏（逐輪停、固定間隔、固定減速時間）
-   **StopProfile.Accelerated**
    -   加速停輪節奏（仍逐輪停，但縮短間隔/減速時間）

約束：

-   **必須**保持依序停輪。
-   **必須**在最後一輪停止完成後才發 `OnReelsFullyStopped`。
-   **必須**支援在 Spinning 中動態切換到 Accelerated（由 `SpinPressed` 觸發）。

---

### 可配置參數（Config）

-   **`returnToIdleDelaySeconds`**
    -   預設 0.5
    -   允許 0（無延遲）
-   **StopProfile 參數（概念）**
    -   每輪停輪間隔、減速時間、轉速倍率等（由 ReelSystem 內部定義）
-   **Turbo 倍率（概念）**
    -   由 ReelSystem/PresentationSequencer 解讀（本 spec 不定義數值）

---

### 擴充性設計（不實作、只定插入點）

未來玩法（連消、Respin、特殊模式）建議以「**Flow 插入點**」擴充，而非改動 UI 或 Reel 的基礎 API：

-   **插入點 A：ReelsFullyStopped 之後、ReturnToIdleDelay 之前**
    -   可插入：額外盤面變化、再次停輪、再一次播獎段落等
-   **插入點 B：Celebrating 期間**
    -   可插入：分段播獎（小獎 → 大獎 → 總結）、可 Skip 的段落策略
-   **插入點 C：Idle → Spinning 開局前**
    -   可插入：前置檢查、模式切換（例如特殊模式開始）

建議抽象（概念）：

-   Feature/Step Pipeline：Flow 在每局結果產生後組合「步驟序列」，依序驅動 Reel/Presentation。

---

### 開放問題（後續另議）

-   連消/Respin 的具體規則與它們對流程狀態機的插入策略
-   播獎段落設計（例如：逐條 ways 展示 vs 只顯示總贏分）
-   特殊模式（蒐集滿條）的模式切換與結算規則
-   ReelStrips/Paytable 與數學相關規格（含機率計算）
