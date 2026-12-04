# My Work Item

前後端分離的面試專案。HTML／CSS／JavaScript、ASP.NET Core Web API 與 SQL Server Developer 都由 Docker Compose 啟動。前端提供 Cookie 登入、待辦清單、項目詳情與管理後台。

換電腦後先按本頁啟動。完整題意與驗收見 [SPEC.md](SPEC.md)，面談流程、換機檢查與可貼給 Codex 的提示詞見 [Pair Programming 準備指南](docs/PAIR-PROGRAMMING.md)。

需要走讀時，從 [前端索引](docs/frontend/README.md) 或 [後端索引](docs/backend/README.md) 進入。跨端資料表與架構圖見 [Schema 與系統架構](docs/SCHEMA-AND-ARCHITECTURE.md)，完整操作步驟見 [驗收指南](docs/VERIFICATION.md)。

## 啟動

需要 Docker Compose、Linux 容器引擎及 x86-64 主機。首次啟動會下載映像並安裝套件。

1. 將 `.env.example` 複製成 `.env`，填入自己的 `MSSQL_SA_PASSWORD`。密碼至少八字元，須包含大寫、小寫、數字、符號中的三類。Windows PowerShell 可用下列指令建立一組本機密碼（只在 `.env` 尚未存在時執行）：

   ~~~powershell
   if (-not (Test-Path .env)) {
       ('MSSQL_SA_PASSWORD=Dev!9' + [Guid]::NewGuid().ToString('N')) | Set-Content -Encoding ASCII .env
   }
   ~~~

2. 執行 `docker compose up -d --build`，再用 `docker compose ps -a` 確認服務。SQL Server 通過健康檢查後，API 在 Development 啟動時套用 EF Core migrations，建立 `WorkItems` 資料庫及資料表。
3. 打開 [http://localhost:5173](http://localhost:5173)，首頁應顯示前端、API 與資料庫連線正常。首次還原套件時可稍等並重試。

| 用途 | 位置 |
|---|---|
| 首頁 | `http://localhost:5173` |
| 登入及工作項目清單 | `http://localhost:5173/work-items` |
| 管理後台 | `http://localhost:5173/admin/work-items` |
| API 及 OpenAPI | `http://localhost:5178/api/health`、`http://localhost:5178/openapi/v1.json` |
| Swagger UI（Development） | [http://localhost:5178/swagger](http://localhost:5178/swagger) |
| SSMS 或其他 SQL 工具 | `127.0.0.1,14333`，資料庫 `WorkItems`，SQL 驗證使用 `sa` 和本機 `.env` 的密碼，開發環境勾選信任伺服器憑證。 |

前端與後端都掛載本機原始碼。在 IDE 修改後，Vite 和 `dotnet watch` 會更新容器裡的程式。用 `docker compose logs -f db api web` 查看啟動或連線問題。若改了前端套件，執行 `docker compose restart web` 重新安裝。

結束時用 `docker compose down`，SQL Server 的資料保留在 named volume。既有資料卷仍使用第一次初始化時的 SQL Server 密碼。

## Visual Studio 偵錯 API

1. 在 repo 根目錄執行 `docker compose up -d db`，等 SQL Server 健康。
2. 開啟 `MyWorkItemApi/MyWorkItemApi.slnx`，將 `MyWorkItemApi` 設為啟始專案。在該專案選「管理使用者祕密」，新增 `WorkItemsDbPassword`，值使用本機 `.env` 中的 `MSSQL_SA_PASSWORD`。
3. 選 `http` 設定檔並按 F5。API 在 Development 使用 `127.0.0.1,14333` 連 Docker SQL Server，Swagger 會開在 [http://localhost:5292/swagger](http://localhost:5292/swagger)。`https` 設定檔則用 [https://localhost:7012/swagger](https://localhost:7012/swagger)。

啟動失敗時，先看 Visual Studio 輸出的 `Hosting environment` 或啟動例外。Development 會在開始監聽前連資料庫套用 migration。SQL 登入失敗時，先核對使用者祕密和目前資料卷的 SQL Server 密碼。

## Demo 與展示帳號

Development 啟動時會逐一查詢兩個本機展示帳號，只建立缺少的帳號。請在 [工作項目清單](http://localhost:5173/work-items) 登入。

| 展示帳號 | 密碼 | 權限 |
|---|---|---|
| `demo-a` | `123456789` | 管理員 |
| `demo-b` | `123456789` | 一般使用者 |

Migration 只建立資料表。Development 建立展示帳號時只寫入密碼雜湊。新資料庫的工作項目及確認紀錄為空。

以 `demo-a` 登入後可從管理後台新增、編輯和刪除項目。以 `demo-b` 登入可查看、確認及撤銷自己的項目狀態。角色若在資料庫變更，請重新登入以取得新的登入票證。

Demo 可先由管理員新增一筆，再切換兩個獨立 Chrome 工作階段，展示共用項目與個人確認狀態。

本機 `.env` 由 Git 忽略。Compose 僅將服務連接埠綁定到本機。Developer edition、`sa` 與信任本機憑證都是本機開發設定。

## Codex 協作

專案規則及按任務查閱的入口在 [AGENTS.md](AGENTS.md)。Skills 隨 repo 分享。

- [implement-work-item-story](.agents/skills/implement-work-item-story/SKILL.md) — 定義驗收，並按一條使用者流程修改。
- [verify-work-item-flow](.agents/skills/verify-work-item-flow/SKILL.md) — 走讀並驗證現有流程，尤其是兩個使用者的狀態隔離。

在專案根目錄開啟 Codex，依當輪任務選用 `$implement-work-item-story` 或 `$verify-work-item-flow`。先由開發者定下行為，再檢查 AI 的 diff 與驗證結果。

