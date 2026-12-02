# My Work Item

前後端分離的面試開發骨架。HTML／CSS／JavaScript、ASP.NET Core Web API 與 SQL Server Developer 都由 Docker Compose 啟動。專案目前提供連線驗證，功能和資料模型會在設計討論後加入。

換電腦後先按本頁啟動。完整題意與驗收見 [SPEC.md](SPEC.md)，面談流程、換機檢查與可貼給 Codex 的提示詞見 [Pair Programming 準備指南](docs/PAIR-PROGRAMMING.md)。

~~~mermaid
flowchart LR
    Browser["瀏覽器"] --> Web["HTML／CSS／JavaScript · Vite"]
    Web -->|"GET /api/health"| API["ASP.NET Core Web API"]
    API -->|"SELECT 1"| DB["SQL Server · WorkItems"]
~~~

## 啟動

需要 Docker Compose、Linux 容器引擎及 x86-64 主機。首次啟動會下載映像並安裝套件。

1. 將 `.env.example` 複製成 `.env`，填入自己的 `MSSQL_SA_PASSWORD`。密碼至少八字元，須包含大寫、小寫、數字、符號中的三類。Windows PowerShell 可用下列指令建立一組本機密碼（只在 `.env` 尚未存在時執行）：

   ~~~powershell
   if (-not (Test-Path .env)) {
       ('MSSQL_SA_PASSWORD=Dev!9' + [Guid]::NewGuid().ToString('N')) | Set-Content -Encoding ASCII .env
   }
   ~~~

2. 執行 `docker compose up -d`，再用 `docker compose ps -a` 確認服務。SQL Server 通過健康檢查後，`db-init` 會建立空的 `WorkItems` 資料庫並正常退出，API 隨後啟動。
3. 打開 [http://localhost:5173](http://localhost:5173)，首頁應顯示前端、API 與資料庫連線正常。首次還原套件時可稍等並重試。

| 用途 | 位置 |
|---|---|
| 首頁 | `http://localhost:5173` |
| API 及 OpenAPI | `http://localhost:5178/api/health`、`http://localhost:5178/openapi/v1.json` |
| SSMS 或其他 SQL 工具 | `127.0.0.1,14333`，資料庫 `WorkItems`，SQL 驗證使用 `sa` 和本機 `.env` 的密碼，開發環境勾選信任伺服器憑證。 |

前端與後端都掛載本機原始碼。在 IDE 修改後，Vite 和 `dotnet watch` 會更新容器裡的程式。用 `docker compose logs -f db db-init api web` 查看啟動或連線問題。若改了前端套件，執行 `docker compose restart web` 重新安裝。

結束時用 `docker compose down`，SQL Server 的資料保留在 named volume。既有資料卷仍使用第一次初始化時的 SQL Server 密碼。

## 走讀與驗證

- `frontend/src/main.js` 呼叫 `/api/health`，由 `frontend/vite.config.js` 轉給容器內的 API。
- `backend/Program.cs` 連到 `WorkItems` 執行 `SELECT 1`。成功回傳 HTTP 200 和 `{"database":"connected"}`，SQL Server 連線失敗回傳 HTTP 503。
- 本機 `.env` 由 Git 忽略。Compose 僅將服務連接埠綁定到本機。Developer edition、`sa` 與信任本機憑證是這個開發骨架的設定。
- [SPEC.md](SPEC.md) 列出七條 User Stories 的驗收，以及下一輪共同設計的資料表、API 與架構議題。

## Codex 協作

Codex 協助環境建置、實作連線檢查與撰寫協作文件。專案規則在 [AGENTS.md](AGENTS.md)，Skills 放在 `.agents/skills/` 並隨 repo 分享：

- [implement-work-item-story](.agents/skills/implement-work-item-story/SKILL.md) — 定義驗收，並按一條使用者流程修改。
- [verify-work-item-flow](.agents/skills/verify-work-item-flow/SKILL.md) — 走讀並驗證現有流程，尤其是兩個使用者的狀態隔離。

在專案根目錄開啟 Codex，依當輪任務選用 `$implement-work-item-story` 或 `$verify-work-item-flow`。先由開發者定下行為，再檢查 AI 的 diff 與驗證結果。

