# 後端架構

後端維持單一 [MyWorkItemApi 方案](../../MyWorkItemApi/MyWorkItemApi.slnx)。請求從 Controller 進入 Service，再由 Repository 使用 EF Core 存取 SQL Server。

| 目錄 | 責任 |
|---|---|
| [Controllers](../../MyWorkItemApi/MyWorkItemApi/Controllers) | 路由、登入身分、管理授權、HTTP 回應。 |
| [Services](../../MyWorkItemApi/MyWorkItemApi/Services) | 登入驗證、項目及確認流程、批次操作的交易範圍。 |
| [Repositories](../../MyWorkItemApi/MyWorkItemApi/Repositories) | SQL Server 查詢與持久化，含依登入者投影確認狀態。 |
| [Models/Dtos](../../MyWorkItemApi/MyWorkItemApi/Models/Dtos) | API 請求、欄位驗證及 Repository 的查詢 DTO。 |
| [Models/ViewModels](../../MyWorkItemApi/MyWorkItemApi/Models/ViewModels) | API 回應模型，包含清單、詳情及登入狀態。 |
| [Entities](../../MyWorkItemApi/MyWorkItemApi/Entities)、[Enums](../../MyWorkItemApi/MyWorkItemApi/Enums) | 持久化模型和角色列舉。 |
| [Data](../../MyWorkItemApi/MyWorkItemApi/Data) | DbContext、映射、migration 和 Development 帳號初始化。 |

## API 與授權

- `/api/auth` 提供登入、登出和登入狀態。`SignInAsync` 簽發 Cookie，票證自登入起 60 分鐘到期。票證包含使用者身分及登入時的角色。
- `/api/work-items` 提供清單、詳情、批次確認與單筆撤銷。個人查詢或寫入使用已驗證的使用者 ID。
- `/api/admin/work-items` 提供新增、編輯與刪除。與登入狀態的 `canManage` 共用 `ManageWorkItems` 授權政策，允許 `Admin` 和 `SuperAdmin`。
- [Program.cs](../../MyWorkItemApi/MyWorkItemApi/Program.cs) 設定驗證中介軟體、健康檢查和 Development 啟動。健康檢查透過 EF Core 回報 HTTP 200 或 503。

## 資料庫與 Development

Compose 等 SQL Server 通過健康檢查後啟動 API。API 在 Development 套用 migration，再查詢並補建缺少的展示帳號。既有帳號保留原本的密碼和角色。Migration 只建結構。

`UserConfiguration` 用 `HasConversion<string>()` 在 `UserRole` 列舉和資料庫角色文字間轉換。日期由 API 以台北時間產生，詳見 [Schema 與系統架構](../SCHEMA-AND-ARCHITECTURE.md)。HTTP 方法、路徑與模型以 [Swagger UI](http://localhost:5178/swagger) 顯示的 OpenAPI 為準。

## C# 程式風格

- Repository 需要完整實體時回傳 Entity。部分欄位或跨表查詢的結果用 `*DTO`，只投影所需資料。Service 將 Entity 或查詢 DTO 轉成對外的 `*ViewModel`。
- API 的 `*Request`、查詢 `*DTO` 和 `*ViewModel` 使用一般 `class` 宣告。這項專案規則在 code review 檢查。
- [EditorConfig](../../.editorconfig) 定義 C# 格式與分析規則。單元測試指令見 [驗收指南](../VERIFICATION.md)。

從 repo 根目錄檢查格式。要在本機套用修正時，省略 `--verify-no-changes` 再檢視 diff。

~~~powershell
dotnet format MyWorkItemApi/MyWorkItemApi.slnx --verify-no-changes
~~~
