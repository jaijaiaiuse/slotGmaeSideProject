## SlotGame Feature Spec (v1)

### 文件目的

- **目標**：定義本專案 Demo 的「玩法規則層」：Base Game（5x3 Ways）+ Free Game（FG）+ Collector（蒐集進度）。
- **定位**：本文件只描述玩法與規則；共用框架/事件/狀態機/責任邊界請參考 `Spec/SlotGame_Framework_Spec.md`。
- **互斥原則**：若本文件與 `Spec/SlotGame_Framework_Spec.md` 衝突，**以 Framework Spec 的責任邊界與流程語意為準**；玩法規則需調整以符合框架。

---

### 1) 範圍 / 非範圍

- **範圍**
  - Base Game：5x3、Ways 評分、Spin 結果資料語意
  - FG：觸發、進入/退出、FG 內結算與（可選）retrigger
  - Collector：進度加值、達標獎勵、（可選）跨局保存
  - 與 Flow 的接點：使用 Framework Spec 的插入點（不新增流程狀態）
- **非範圍**
  - 美術演出細節（VFX/SFX、逐條 ways 展示策略、UI 動畫）
  - Addressables/資產載入/存檔實作細節

---

### 2) 名詞與共識

- **盤面（Grid）**：5 reels × 3 rows。
- **Ways**：Left-to-right，從第 1 輪開始連續計算。每個 reel 上同一 symbol 的出現都可形成 ways 組合。
- **Wild**：可代替指定 symbol（定義於本文件），但不可代替 Scatter（除非另有規則）。
- **Scatter**：不走 ways，達到條件時觸發 FG 或獎勵。
- **本地 RNG**：Demo 使用本地決定結果；結果需在 Idle 收到 SpinPressed 時決定（Framework Spec 規定）。

---

### 3) Symbol 規格（v1：可調整）

> v1 建議先以「常見配置」作為占位，若你已有美術/配表再替換。

- **一般牌（Low）**：`A, K, Q, J, 10`
- **高牌（High）**：`H1, H2, H3, H4`（命名可改）
- **Wild**：`W`
- **Scatter（觸發 FG）**：`S`

約束：
- `S` **不參與 ways**（僅計數觸發/獎勵）
- `W` **可代替 Low/High**（不代替 `S`）

---

### 4) Base Game 規則

#### 4.1 開局與結果資料

- 每次 Idle 收到 `SpinPressed`：
  - 由 SpinService 立即決定本局結果（Framework Spec）
  - 產出至少包含：
    - **盤面**：`symbols[reel, row]`（或可由 stop positions 推導）
    - **是否中獎**：`HasWin`
    - **總贏分**：`WinAmount`
    - **播獎所需資料**：ways 明細、scatter 計數、觸發事件（FG/Collector）

#### 4.2 Ways 評分（Left-to-right）

- 對每一個「可支付 symbol」（Low/High，含 Wild 替代）計算：
  - 從 reel 1 開始，連續 reel 中「該 symbol 或 Wild」的命中數，直到斷掉為止。
  - 命中長度 >= 最小連線長度（通常 3）才視為有效 wins（最小長度可配置）。
  - ways 數量 = 每個連續 reel 上的命中格數相乘。
- `S` 不計入 ways。

> 配表（Paytable）數值可先用 TBD 占位；但結構需固定，方便之後替換。

Paytable（概念）：
- `Pay[symbol][matchLength] = multiplier`
- `win = bet * multiplier * waysCount`

#### 4.3 Scatter（FG 觸發用）

- 計數整個盤面的 `S` 數量：`scatterCount`
- 達到門檻時觸發 FG（具體門檻/發放見 5.1）

---

### 5) Free Game（FG）規則

> 原則：FG 是玩法模式，**不新增流程狀態**；仍使用 Framework Spec 的 FlowState（Idle/Spinning/Celebrating/ReturnToIdleDelay）。
> FG 的差異體現在：GameState 的 Mode、Spin 結果解讀、以及結算/續局條件。

#### 5.1 觸發條件與發放

v1 建議（可改）：
- Base Game 中：
  - `scatterCount >= 3` → 觸發 FG
  - 初始發放 FG 次數：
    - 3 scatters：+10
    - 4 scatters：+15
    - 5 scatters：+20

觸發時機（與 Flow 插入點對應）：
- 在 `ReelsFullyStopped` 之後、回到 Idle 之前（Framework 插入點 A）：
  - 計算是否觸發 FG
  - 若觸發：更新 GameState（Mode=FG，FGRemaining += awarded）
  - 再由 Presentation 播放「進入 FG」演出（演出內容非本 spec）

#### 5.2 FG 內規則

- FG 每局消耗 1 次：每次開局（收到 SpinPressed 並確定進入 Spinning）視為消耗 1。
- FG 內押注：
  - v1 建議：FG 使用「觸發當下的 bet」鎖定（可在 Context/Decisions 決定）
  - UI 在 FG 內 Bet 調整預設鎖定（Framework 的 InputLock 已限制非 Idle 不能調；是否 FG Idle 允許由 Flow 政策決定）
- FG 結束條件：
  - `FGRemaining` 歸零後，於本局結束時退出 FG，回到 Base Game。

#### 5.3 Retrigger（可選，預設關閉）

v1 預設：**FG 內不 retrigger**。若要開啟：
- FG 內 `scatterCount >= 3` → `FGRemaining += retriggerAward`
- retriggerAward 可固定值（例如 +5）或沿用 5.1 表格（需決策）

---

### 6) Collector（蒐集進度）規則

> Collector 用於「長期進度」，可跨 Base/FG 累積（是否跨模式累積需決策）。

#### 6.1 進度模型

CollectorProgress（概念）：
- `current`：當前進度
- `target`：達標門檻
- `level`（可選）：若有多階段達標

v1 建議：
- `target = 100`（占位）
- 達標後：
  - 給予一個「CollectorReward」（見 6.3）
  - `current` 重置或進入下一階段（需決策，預設重置）

#### 6.2 加值規則（v1 建議：以事件型加值）

v1 建議先做「容易理解且不依賴配表」的加值：
- 每次 Spin 結束（ReelsFullyStopped）：
  - `current += baseIncrement`
  - 若有中獎：`current += winBonusIncrement`
  - 若出現特定 symbol：`current += symbolBonusIncrement * count`

參數（占位，可配置）：
- `baseIncrement = 1`
- `winBonusIncrement = 1`
- `symbolBonusIncrement = 1`
- `collectorSymbol = H4`（或指定一個獨立 Collector symbol，若美術允許）

#### 6.3 達標獎勵（v1 建議）

達標時給予其一（需決策，v1 建議先擇一）：
- **獎勵 A：直接進入 FG**（例如 +10 FG）
- **獎勵 B：一次性額外贏分**（固定倍數或固定額）
- **獎勵 C：進入一個簡化 Bonus**（若你未來要加 Bonus，可先占位）

v1 建議預設：
- 達標 → `FGRemaining += 10`（若已在 FG 則加在 FGRemaining 上；若不在 FG 則進入 FG）

#### 6.4 是否跨局保存（可選，預設關閉）

v1 預設：CollectorProgress **不跨啟動保存**（Demo 簡化）。若要保存：
- 需要增加 Save/Load spec（不在本文件範圍）

---

### 7) 與 Framework Spec 的整合（關鍵）

#### 7.1 不新增 FlowState

- FG/Collector 都是「規則與資料」差異，FlowState 仍維持：
  - `Idle / Spinning / Celebrating / ReturnToIdleDelay`

#### 7.2 插入點建議（對應 `Spec/SlotGame_Framework_Spec.md`）

- **插入點 A（ReelsFullyStopped 之後、ReturnToIdleDelay 之前）**
  - 計算 ways wins / scatter / FG 觸發 / collector 加值與達標
  - 決定是否需要「額外段落」（例如進入 FG 的演出、Collector 達標演出）
- **插入點 B（Celebrating 期間）**
  - 決定播獎段落（逐條/總結），並支援 SkipWin
- **插入點 C（Idle → Spinning 開局前）**
  - 決定本局是否 Turbo（開局鎖定）
  - 決定本局模式（Base 或 FG）與本局押注鎖定策略（若有）

---

### 8) 開放問題（待你拍板）

- FG 內是否允許 retrigger？若允許，採固定 +N 還是依 scatterCount？
- FG 押注是「鎖定觸發時 bet」還是「每局可改」？
- Collector 加值：是依「中獎/特定 symbol/每局固定」哪一種為主？
- Collector 達標獎勵：採 A/B/C 哪一個？
- Paytable/最低連線長度/ways 評分細節是否要在 v1 就定值，還是先保留 TBD？


