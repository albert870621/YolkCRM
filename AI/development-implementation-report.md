# Yolk 補充修訂版開發紀錄

日期：2026-06-13

## 本次完成

- 補齊 ASP.NET Core MVC、DI、JWT Authentication、Authorization 與 Middleware 設定。
- 修正登入頁 API，由 `/api/AccountApi/Login` 改為 `/api/AccountApi/SignIn`，欄位由 `Password` 改為 `Pwd`。
- 修正客戶頁 API 路由：
  - `GetAllCustomers`
  - `GetCustomer/{id}`
  - `SaveCustomer`
  - `DeleteCustomer/{id}`
- 新增 `POST /api/CustomerApi/DeleteCustomers` 批次刪除 API。
- Admin 客戶清單新增逐筆勾選、全選本頁、選取數量與多選刪除按鈕。
- 單筆與批次刪除改用既有 `Customer.IsDelete` 軟刪除欄位，清單與明細排除已刪除資料。
- 修正 Customer 與 Township 的 join 條件。
- 新增客戶清單 Query 驗證：頁碼、pageSize、排序白名單、排序方向、關鍵字長度與日期格式。
- 新增客戶儲存欄位驗證，並驗證 Township 必須隸屬所選 County。
- 修正前端 `Id` 與後端 `PkCustomerId` 不一致。
- 付款方式改為單選，以符合 DTO 的單一 `int` 型別。
- 新增基礎資料 API：
  - `GET /api/CommonApi/Counties`
  - `GET /api/CommonApi/Townships?countyId={id}`
  - `GET /api/CommonApi/BusinessTypes`
  - `GET /api/CommonApi/PaymentTypes`
- Account 管理 API 增加 Admin 角色限制。
- 前端表格與動態表單輸出加入 HTML 編碼，降低儲存型 XSS 風險。
- 修正登入頁共用 `api.js` 未宣告 `errorMessage` 所造成的 JavaScript 錯誤。

## 驗證

- `dotnet build yolkCRM.sln --no-restore`：成功，0 errors。
- 本機站台 `http://localhost:5297/Home/Login`：HTTP 200。
- 瀏覽器確認登入頁標題、帳號、密碼與登入按鈕正常顯示。
- 未帶 Token 呼叫 `GET /api/CustomerApi/GetAllCustomers`：HTTP 401。

## 尚未完成

- 客戶 Excel/CSV 匯入 Validate/Commit 流程。
- 帳號管理的完整搜尋、分頁、停用/刪除與稽核功能。
- 固定 key/IV 的可逆密碼加密仍需另案遷移為密碼雜湊；需同時規劃既有帳號轉換。
- `appsettings.json` 目前仍含既有連線與 JWT 設定，正式部署前應移至環境變數、User Secrets 或秘密管理服務。
- 未使用正式帳號或正式資料執行新增、更新與刪除整合測試，以避免影響現有資料。
