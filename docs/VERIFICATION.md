# 驗收指南

先依 [README](../README.md) 啟動本機 Compose。UI 使用 Chrome。準備兩組獨立的瀏覽器工作階段，例如不同 Chrome 使用者設定檔，分別登入 `demo-a` 和 `demo-b`。測試項目應用容易辨識的標題，驗證後從後台刪除自己建立的項目。

## 啟動與 API

- `docker compose ps -a` 顯示 `db` 健康，`api` 與 `web` 正在執行。首次建置後，API log 可查到 migration 套用結果。
- 本機首頁顯示連線成功。[API 健康檢查](http://localhost:5178/api/health) 與 [經 Vite 代理的健康檢查](http://localhost:5173/api/health) 都回 HTTP 200，JSON 為 `{"database":"connected"}`。
- [Swagger UI](http://localhost:5178/swagger) 列出登入、工作項目和管理端點。未登入呼叫 `GET /api/work-items` 回 `401`，一般使用者呼叫管理寫入端點回 `403`。

## 瀏覽器驗收

| 對應 | 操作 | 預期結果 |
|---|---|---|
| US1 | 開啟清單、切換排序。若環境沒有項目，直接看空清單。 | 有資料時依建立時間排序。無資料時顯示提示。 |
| US2 | 勾選一列、全選、批次確認，再單筆撤銷。分別操作取消與確定。 | 有選取才可送出。確認成功後顯示已確認並清空選取。取消撤銷會保留狀態，確定則恢復待確認。 |
| US3 | A 確認後重整或重新登入。B 在獨立瀏覽器工作階段查同一筆。 | A 的確認保留、勾選重置，B 的狀態未受影響。 |
| US4 | 有至少 11 筆項目時，切換為最舊在前，進入第 2 頁查看一筆詳情，再按返回。 | 詳情顯示狀態和日期。返回仍是原排序及第 2 頁。 |
| US5 | 管理員新增時先送空白標題，再以有效標題送出。 | 空白顯示欄位錯誤。有效送出後回管理列表，最新項目在第一筆。 |
| US6 | 開啟編輯，檢查欄位預填，再修改並儲存。 | 回管理列表，顯示成功和最新標題。 |
| US7 | 管理員從列表刪除自己建立的項目。先取消一次，再確定。 | 取消時保留項目，成功時移除該列。若測試中模擬 API 失敗，畫面保留原列並顯示錯誤。 |

驗證 US2 批次失敗時，可用 Swagger 登入為可測試的帳號，對 `POST /api/work-items/confirmations` 送出一個待確認測試項目 ID 和一個不存在的 ID。預期回 `404`，再次查詢仍為待確認。要驗證 UI 保留勾選，另從瀏覽器重現寫入失敗，並記錄是實際 API 失敗或模擬回應。

## 設計新測試

實作前和開發者逐條確認前置條件、操作與預期結果。可獨立執行的業務判斷適合單元測試。SQL 交易和 API 授權需整合驗證，畫面狀態和返回行為需瀏覽器驗證。

## API 單元測試

[MyWorkItemApi.Tests](../MyWorkItemApi/MyWorkItemApi.Tests/MyWorkItemApi.Tests.csproj) 用 MSTest 驗證登入、批次確認、撤銷與項目維護的 Service。測試以替身取代 Repository，可獨立於 SQL Server 與 API 執行。

在 repo 根目錄使用 .NET 10 SDK 執行。

~~~powershell
dotnet test MyWorkItemApi/MyWorkItemApi.slnx
~~~

回報時寫下本輪實際跑過的命令或瀏覽器操作、各案例的結果、模擬方式及未驗證的部分。驗收需要清空資料庫、改帳號權限或做其他高風險操作時，依 [AGENTS.md](../AGENTS.md) 確認範圍與授權。
