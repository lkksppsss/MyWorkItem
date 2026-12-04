# My Work Item 資料表與系統架構

本文件記錄共用資料結構及 C4 等價架構圖。各端的程式分層和入口見 [前端索引](frontend/README.md) 與 [後端索引](backend/README.md)。跨端行為見 [商業規則](BUSINESS-RULES.md)。

## 資料表

| 資料表 | 欄位 | 約束與用途 |
|---|---|---|
| `Users` | `Id`、`LoginName`、`PasswordHash`、`Role` | `Id` 為主鍵，登入名稱唯一。`Role` 為 `nvarchar(16)`，約束允許 `User`、`Admin`、`SuperAdmin`。 |
| `WorkItems` | `Id`、`Title`、`Description`、`CreatedAt`、`UpdatedAt` | `Id` 為主鍵。標題必填，描述選填。建立時兩個時間相同，管理員修改共用項目時更新 `UpdatedAt`。清單以 `CreatedAt`、`Id` 排序並建立對應索引。 |
| `UserConfirmWorkItems` | `Id`、`UserId`、`WorkItemId`、`ConfirmedAt` | `Id` 是 SQL Server `IDENTITY` 流水號與主鍵。使用者及項目欄位各設外鍵。`(UserId, WorkItemId)` 是一般非唯一索引，另以 `WorkItemId` 建索引支援項目刪除。 |

~~~mermaid
erDiagram
    Users ||--o{ UserConfirmWorkItems : confirms
    WorkItems ||--o{ UserConfirmWorkItems : receives
~~~

資料表以 [EF Core migrations](../MyWorkItemApi/MyWorkItemApi/Data/Migrations) 為建立依據。確認紀錄索引的取捨見 [ADR 0002](decisions/0002-confirmation-record-identity.md)。

## 時間

所有業務日期使用台北時間，欄位命名為 `CreatedAt`、`UpdatedAt`、`ConfirmedAt`。API 的 Dockerfile 將 `TZ` 設為 `Asia/Taipei`。

## C4 等價架構圖

### 系統情境

~~~mermaid
flowchart LR
    User["一般使用者"] -->|"登入、查看項目、確認或撤銷"| System["My Work Item"]
    Admin["管理者"] -->|"維護共用項目"| System
    SuperAdmin["超級管理者"] -->|"維護共用項目"| System
~~~

### 容器

~~~mermaid
flowchart LR
    Browser["使用者瀏覽器"]
    subgraph System["My Work Item"]
        Web["Web 前端<br/>Vite、JavaScript"]
        API["MyWorkItemApi<br/>ASP.NET Core、EF Core"]
        DB[("WorkItems<br/>SQL Server")]
    end
    Browser -->|"前台與後台操作"| Web
    Web -->|"HTTP / JSON · 登入、項目及確認操作"| API
    API -->|"SQL · 使用者、項目及確認紀錄"| DB
~~~
