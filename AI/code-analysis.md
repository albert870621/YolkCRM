# yolkCRM 程式碼分析

分析日期：2026-06-10

## 專案概況

- 技術：ASP.NET Core Web SDK、.NET 9、Entity Framework Core 9、SQL Server、Razor、jQuery、Bootstrap。
- 主要模組：帳號登入與管理、客戶資料查詢與維護、角色權限、縣市/鄉鎮/產業/付款方式基礎資料。
- 角色：Admin、User、Viewer。
- 主要 API Controller：
  - `api/AccountApi`
  - `api/CustomerApi`

## 實際 API

### AccountApi

| Method | Route | 用途 |
|---|---|---|
| GET | `/api/AccountApi/GetAllAccount` | 取得全部帳號 |
| GET | `/api/AccountApi/GetAccount/{email}` | 依 Email 取得帳號 |
| POST | `/api/AccountApi/AddAccount` | 新增帳號 |
| POST | `/api/AccountApi/UpdateAccount` | 更新帳號 |
| POST | `/api/AccountApi/SignIn` | 登入並取得 Token |
| POST | `/api/AccountApi/Refresh` | 更新 Token |

### CustomerApi

| Method | Route | 用途 |
|---|---|---|
| GET | `/api/CustomerApi/List` | 分頁、排序、搜尋客戶 |
| GET | `/api/CustomerApi/Detail/{id}` | 取得客戶及動態表單欄位 |
| GET | `/api/CustomerApi/NewForm` | 取得新增客戶表單欄位 |
| POST | `/api/CustomerApi/Save` | 新增或更新客戶 |
| DELETE | `/api/CustomerApi/Delete/{id}` | 刪除客戶 |

## 文件與程式不一致

- `Yolk.docx` 的客戶 API 名稱仍是 `GetAllCustomers`、`GetCustomer`、`UpdateCustomer`、`DeleteCustomer`，與實際路由不符。
- 文件沒有記載 `CustomerApi/List` 的分頁、排序、關鍵字及日期區間參數。
- 文件沒有記載 `NewForm`、動態欄位格式、角色欄位及 `Refresh`。
- 文件將 `CustomerId` 描述為 `String` 或「縣市代碼」，實作是 `Guid` 客戶識別碼。
- 文件將 `BusinessType`、`PaymentType` 描述為字串，`CustomerDetail` 實作為 `int`。
- 文件使用 `TownShip`，程式屬性為 `Township`。
- 文件日期範例是含時間的 `DateTime`，程式使用 `DateOnly`，格式為 `yyyy-MM-dd`。
- 文件客戶清單回傳是單純陣列，實作回傳 `columns`、`rows`、分頁資訊、排序資訊與 `userRole`。
- 登入畫面 JavaScript 呼叫 `/api/AccountApi/Login` 並送出 `Password`，Controller 實際路由是 `/SignIn`，DTO 欄位是 `Pwd`。

## 高風險程式問題

1. `Program.cs` 目前只註冊 DbContext，未看到 MVC、Controller、Authentication、Authorization、Service DI 與 middleware 設定，執行時可能無法正確解析 Controller 或授權。
2. `AccountService.AddAccount` 使用 `new Guid()`，會產生全零 Guid，應由需求確認是否改為唯一識別碼。
3. 密碼以固定 key/IV 的 AES 可逆加密保存，不符合一般密碼儲存安全原則；文件應明定使用不可逆密碼雜湊與密碼政策。
4. `CustomerService` 的 Township join 使用 County 外鍵，可能產生錯誤或重複資料，應以客戶的 Township 外鍵關聯。
5. `DeleteCustomer` 沒有真正刪除或設定刪除旗標，卻回傳刪除成功。
6. Service 捕捉例外後直接將 `ex.Message` 回傳前端，可能洩漏資料庫或內部資訊。
7. Account API 只有 Controller 層級 `[Authorize]`，沒有針對帳號管理操作限制 Admin。
8. 前端以 `innerHTML` 組合 API 資料，未編碼輸出，存在儲存型 XSS 風險。
9. JWT 存放於 `sessionStorage`，文件未定義 Token 到期、刷新、登出與 XSS 防護策略。
10. `List` 未限制 `page`、`pageSize`、排序方向及查詢長度，文件也未定義邊界。

## 建置結果

執行 `dotnet build yolkCRM.sln` 時，因沙箱無權讀取使用者目錄下的 `NuGet.Config` 而中止，未能取得有效的編譯結果。這是環境權限問題，不代表專案已通過或未通過編譯。

## 後續修改原則

所有程式修改必須遵守 `AI/skill.md`。在文件與程式契約未統一前，不應新增另一套平行 API 或資料模型。
