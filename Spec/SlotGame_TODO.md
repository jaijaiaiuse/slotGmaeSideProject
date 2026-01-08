# SlotGame TODO 清單

> 用途：此檔用於追蹤待辦事項與進度。跨電腦以 Git 同步，避免只靠 Chat 對話脈絡。
> 使用方式：每次完成/變更決策，優先更新本檔（必要時再回寫 `Spec/Context.md` / `Spec/Decisions.md`）。

## TODO（待做）
- [ ] 定義 FG（Free Game）觸發條件與發放規則
- [ ] 定義 Collector 蒐集進度：加值規則、上限、觸發/獎勵
- [ ] 定義 Ways 評分細節：wild 規則、支付表資料格式
- [ ] 定義 Turbo/SkipWin 行為：哪些演出可跳過、加速倍率、最小停輪時間
- [ ] 整理框架模組切分與檔案結構（Domain/Application/Presentation/Infrastructure）

## In Progress（進行中）
- [ ] TBD

## Done（已完成）
- [x] 建立 `Spec/Context.md`（單一真相脈絡）

## Questions（待確認）
- [ ] Spin 結果資料格式要偏「盤面 symbols」還是「stop positions」為主？
- [ ] FG 是否需要 FG 內再次觸發（retrigger）？
- [ ] Collector 是否需要跨局持久化（存檔）？

## Notes（備註）
- 若此 TODO 與 `Spec/SlotGame_Framework_Spec.md` 或 `Spec/Context.md` 有衝突：以 `Spec/Context.md` 為準，並同步修正 TODO 的敘述。


