# 登入後跳轉問題分析

日期：2026-06-14

## 問題原因

- 登入表單依賴瀏覽器全域 `event`，部分瀏覽器或執行環境會無法正確阻止表單送出。
- 登入 API 與成功頁面使用相對路徑或手動組合網站路徑，部署於虛擬目錄時可能跳轉至錯誤位置。
- 登出、Token 遺失與 API 401 使用固定 `/Home/Login`，部署路徑改變時會失效。
- 帳號驗證僅允許 `SysAdmin`，但現有權限判斷使用 `Admin`、`User`、`Viewer`，登入與授權角色定義不一致。
- `wwwroot/js/api.js` 有損壞的字串，會造成 JavaScript 語法錯誤並干擾登入頁執行。

## 修正內容

- 表單明確傳入 `event`，並由 `Login(event)` 阻止預設送出。
- 使用 Razor URL Helper 產生登入 API、首頁與登入頁路徑。
- 登入驗證改為允許所有啟用中的合法帳號。
- 舊有 `SysAdmin` 角色在登入 Token 中相容映射為 `Admin`。
- 無有效帳號資料時回傳 401，避免產生無效 Token。
- 修復 `api.js` 的錯誤訊息字串。

## 驗證結果

- `dotnet build`：成功，0 errors。
- `node --check wwwroot/js/api.js`：成功。
- 瀏覽器載入 `http://localhost:5298/Home/Login`：HTTP 200。
- 渲染後登入 API：`/api/AccountApi/SignIn`。
- 渲染後成功跳轉頁：`/Home/Index`。
- 瀏覽器重新載入後：測試埠無 JavaScript error。

備註：未使用正式帳號密碼執行實際登入，以避免操作現有資料；登入成功分支的路由產生與前端執行已完成驗證。
