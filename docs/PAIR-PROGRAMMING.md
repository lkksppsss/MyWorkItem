# Pair Programming 準備與操作

## 面談方式

事前可把專案準備到 User Story 的程度。主管會請候選人開 IDE，走讀已準備的程式碼，接著現場挑一段流程一起完成並驗證。實際挑哪段由主管決定，事前要完成哪些 Stories 未另列清單。可使用熟悉的 AI 工具；對 Codex CLI、事前提示詞、AGENTS.md 與 Skills 的提問，招募方回覆可以。請以最新的個別面談通知為準。

評估會觀察需求拆解、架構與技術選擇、實作品質、問題診斷、協作溝通，以及你如何審查與驗證 AI 產出的程式碼。

## 換電腦後確認

1. 下載或複製整個 repo，包含隱藏的 `.agents/`。在 VS Code 開啟 repo 根目錄。
2. 啟動 Docker Desktop 或另一個 Linux Docker Engine，依 [README](../README.md) 建立新的本機 `.env`，啟動 Compose。
3. 開首頁確認連線成功。也可從前端代理網址查 `/api/health`，應回傳 `{"database":"connected"}`。可在 IDE 指出瀏覽器、Vite 代理、API 與 SQL Server 的程式位置。
4. 在面試電腦確認 Codex CLI 已安裝、可登入，並在 repo 根目錄開一次會話。應用程式啟動只需 Docker，Codex CLI 用在開發協作。
5. 開始功能實作前，讀 [SPEC](../SPEC.md)，挑一條 Story 與同伴確認範圍和驗收。這份骨架目前可拿來展示連線，後續 Demo 依實際完成的流程更新。

## 可直接貼給 Codex

### 換機後先驗收環境

~~~text
請讀 README.md、AGENTS.md、SPEC.md。這一輪只驗證已有的開發環境。用 Docker Compose 啟動服務，核對 db-init、API、前端與 SQL Server。確認瀏覽器首頁與 /api/health 的實際結果。若有失敗，指出哪一層、使用何種證據定位，先處理啟動問題。資料表、登入與 User Story 等我指定後再開始。
~~~

### 主管選好流程後

~~~text
使用 $implement-work-item-story。現在只處理我和主管剛確認的這一段。先重述預期行為、影響檔案、一個成功和一個失敗的驗收，再等待我確認需要釐清的條件。改完後列出 diff 重點、實際跑過的檢查及結果。
~~~

~~~text
使用 $verify-work-item-flow。根據這輪確認的規格驗證我們剛完成的流程。若涉及確認狀態，用兩個獨立使用者的 session 驗證隔離，並說明有沒有實際從瀏覽器操作。把已驗證的結果和仍待驗證的部分記下來。
~~~

走讀時用自己的話交代你定了哪條規則、AI 動了哪段程式、你用什麼證據確認結果，並說明一次你如何修正或接受 AI 的建議。
