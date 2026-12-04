# ADR 0003 Migration 與 Development 展示帳號

**狀態** 採用

## 背景

專案原先由 Compose 的 `db-init` 執行 SQL 建表。改用 EF Core migrations 時，曾把展示帳號寫進初始 migration。開發者指出 migration 套用時不會因目標環境略過該組帳號。

## 決定

EF Core migration 只建立結構。Development 啟動時，API 以帳號名稱查詢展示帳號，只有缺少時新增。工作項目與確認紀錄由使用者操作產生。

## 影響

開發環境重建後可直接用展示帳號登入，既有帳號的角色與密碼也不會在啟動時被覆寫。重建本機資料庫時曾確認 migration 歷史只有一筆、兩個帳號可登入，工作項目與確認紀錄皆為零筆。重現步驟見 [驗收指南](../VERIFICATION.md)。
