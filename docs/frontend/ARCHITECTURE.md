# 前端架構

前端位於 `frontend/`，由 Vite 提供 HTML、CSS 與原生 JavaScript。開發環境的 `/api` 請求經 Vite 代理送到 ASP.NET Core，瀏覽器在同一入口使用登入 Cookie。

| 路由 | 模組與責任 |
|---|---|
| `/` | [main.js](../../frontend/src/main.js) 顯示健康檢查及清單入口。 |
| `/work-items` | [work-items.js](../../frontend/src/work-items.js) 管理排序、分頁、勾選、確認和撤銷。 |
| `/work-items/{id}` | [detail.js](../../frontend/src/detail.js) 取得詳情並提供返回清單入口。 |
| `/admin/work-items` | [admin.js](../../frontend/src/admin.js) 顯示管理列表及刪除操作。 |
| `/admin/work-items/new`、`/admin/work-items/{id}/edit` | 管理模組處理新增、預填、欄位驗證及儲存結果。 |

[index.html](../../frontend/index.html) 提供共用版面與各畫面區塊，[style.css](../../frontend/src/style.css) 處理版面與狀態樣式。`main.js` 負責登入、登出、查詢登入身分及載入畫面。[ui.js](../../frontend/src/ui.js) 提供 API 請求、訊息和清單 URL 狀態的共用處理。

## 狀態與後端邊界

- `GET /api/auth/session` 回傳 `loginName` 和 `canManage`。後者控制後台入口與畫面，管理 API 的最終授權由後端執行。
- 瀏覽器取得清單後依 `createdAt`、`id` 排序，每頁顯示 10 筆。切換排序直接重排已載入的資料。排序與頁碼用 URL 的 `oldestFirst`、`page` 表示，詳情連結和返回操作沿用這兩個值。
- 勾選維護在頁面記憶體中。成功寫入後才修改已確認狀態，失敗時保留勾選及目前資料。
- 詳情直接顯示 API 提供的台北時間。改動頁面後依 [驗收指南](../VERIFICATION.md) 用 Chrome 驗證。
