# My Work Item

## 按任務查文件

| 任務 | 先讀 |
|---|---|
| 啟動、展示或換機 | [README.md](README.md)、[面談操作](docs/PAIR-PROGRAMMING.md) |
| 釐清題目與業務行為 | [題目與驗收](SPEC.md)、[商業規則](docs/BUSINESS-RULES.md) |
| 前端路由、畫面狀態與 API 呼叫 | [前端索引](docs/frontend/README.md) |
| 後端分層、API、授權與 EF Core | [後端索引](docs/backend/README.md) |
| C# 命名、Model 規則與格式檢查 | [後端程式風格](docs/backend/ARCHITECTURE.md#c-程式風格) |
| 資料表、索引、ER 圖與 C4 | [Schema 與系統架構](docs/SCHEMA-AND-ARCHITECTURE.md) |
| 了解設計取捨 | [架構決策索引](docs/decisions/README.md) |
| 重現驗收條件 | [驗收指南](docs/VERIFICATION.md) |
| 開始、回覆或結束 Code Review | [Code Review 流程](docs/PAIR-PROGRAMMING.md#code-review-流程) |

## 協作與交付

- 設計討論時，先比對需求、現行行為與程式。提出取捨與反例，針對會改變業務行為、資料、API 契約或權限的疑點深入追問。記錄已確認的決策與待確認事項。
- 實作前和開發者對齊範圍、成功案例、關鍵失敗案例及驗證方式。新增或變更業務規則時，一起決定單元測試案例。資料庫交易、角色邊界和畫面行為用相應的整合或瀏覽器驗證。
- 實作可用 [implement-work-item-story](.agents/skills/implement-work-item-story/SKILL.md)，驗證或走讀可用 [verify-work-item-flow](.agents/skills/verify-work-item-flow/SKILL.md)。回報實際操作、結果、模擬情境及未驗證部分。
- 收到「開始 review」或「結束 review」時，依面談指南啟動或收尾。程式碼中以 `//read:` 開頭的獨立註解是 review 提問。先逐條回覆，修改程式及刪除註記要取得對應的確認。
- 個人確認以後端驗證的登入身分為準。勾選屬於畫面狀態，寫入失敗時顯示錯誤並保留原狀。

## 高風險操作與確認

- 未取得明確授權前，禁止執行破壞性資料變更、調整權限或憑證、操作正式環境、對外傳送專案資料，或修改限制 AI 的安全設定。
- 需要執行時，先列出需求與目的、環境及確切目標、要執行的指令或操作、影響範圍與復原方式。等開發者核准該具體操作後才執行。目標或影響範圍改變時重新確認。
- 遵守工具與環境權限。回報、文件和指令輸出避免暴露環境變數中的密碼、憑證或登入票證。工具權限不足時，使用正式核准流程。

