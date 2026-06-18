# Yolk.docx 文件審查與補強建議

審查日期：2026-06-11  
審查範圍：最新版文件文字、11 個 API 表格、7 張主要畫面、目前專案 Controller/DTO/Service/View/JavaScript。

## 結論

目前文件已具備登入、三種角色清單頁、客戶 Popup 與部分 API 欄位，可作為初步溝通稿；但尚不足以直接作為開發契約、測試依據或驗收文件。最需要先處理的是「文件 API 與實際程式不一致」、「缺少共同回應與錯誤規格」、「畫面狀態及欄位規則未定義」。

## P0：必須先修正

### 1. 統一 API 路由與 Method

文件每支 API 都應明列：

- HTTP Method
- 完整 Route
- Authentication
- 允許角色
- Content-Type
- Path、Query、Header、Body
- 成功及失敗 Status Code

最新版 Customer Controller 已改為下列 Route，但前端 JavaScript 尚未同步：

| 功能 | 目前程式 |
|---|---|
| 客戶清單 | `GET /api/CustomerApi/GetAllCustomers` |
| 客戶明細 | `GET /api/CustomerApi/GetCustomer/{id}` |
| 新增表單 | `GET /api/CustomerApi/NewForm` |
| 新增/更新 | `POST /api/CustomerApi/SaveCustomer` |
| 刪除 | `DELETE /api/CustomerApi/DeleteCustomer/{id}` |

前端目前仍呼叫 `/List`、`/Detail/{id}`、`/Save`、`/Delete/{id}`，必須同步修正。

### 1.1 新增的權限管理畫面缺口

- 畫面有姓名/Email 搜尋與角色篩選，但 `GetAllAccount` 不接受 Query 參數。
- 畫面有分頁與總筆數，但 API 回傳完整 `List<AccountDTO>`。
- 畫面顯示上次登入時間，但 `AccountDTO` 沒有此欄位。
- 畫面有刪除按鈕，但沒有 `DeleteAccount` API；需決定採停用或實體刪除。
- 新增使用者 Popup 沒有密碼欄位，但 `AddAccountDTO.Pwd` 新增時需要。
- 畫面角色為中文，API 使用 `Admin/User/Viewer`，需建立顯示值與傳輸值映射。

### 2. 修正登入契約

- 文件與 Controller：`POST /api/AccountApi/SignIn`，Body 為 `UserName`、`Pwd`。
- 現有登入頁：呼叫 `/api/AccountApi/Login`，送出 `UserName`、`Password`。
- 必須統一 Route 與欄位名稱。
- 補上成功回應 `token`、`refreshToken`、有效期限、角色與顯示名稱。
- 補上 400、401、423、429 等錯誤情境及前端顯示方式。

### 3. 修正欄位型別與名稱

| 欄位 | 文件現況 | 程式現況 | 建議 |
|---|---|---|---|
| CustomerId | String/縣市代碼 | Guid | 改為 Guid/客戶識別碼 |
| BusinessType | String | int | 明定送 ID、顯示 Name |
| PaymentType | String/可複選畫面 | int | 明定單選或多選及儲存格式 |
| Township | `TownShip` | `Township` | 統一大小寫 |
| TransactionDate | DateTime 含時間 | DateOnly | 統一為 `yyyy-MM-dd` 或修改程式 |
| PkCustomerId | 文件未列 | Nullable Guid | 新增/更新規則需說明 |
| Id | 前端 hidden 名稱 | DTO 為 PkCustomerId | 統一表單送出欄位 |

### 4. 定義一致回應格式

目前有純字串、DTO、匿名物件及動態表單等多種格式。文件應定義共同外框，例如：

```json
{
  "success": true,
  "data": {},
  "message": "操作成功",
  "errorCode": null,
  "traceId": "..."
}
```

失敗時不得回傳資料庫例外內容。應列出錯誤碼、HTTP Status、使用者訊息及處理方式。

### 5. 補上權限矩陣

| 功能 | Admin | User | Viewer |
|---|---:|---:|---:|
| 查詢客戶 | 是 | 是 | 是 |
| 查看明細 | 是 | 是 | 是 |
| 新增客戶 | 是 | 是 | 否 |
| 編輯客戶 | 是 | 是 | 否 |
| 刪除客戶 | 是 | 否 | 否 |
| 匯入資料 | 待定 | 待定 | 否 |
| 帳號管理 | 是 | 否 | 否 |

必須同時說明後端授權規則，不能只以畫面按鈕顯示與否代表權限。

## P1：API 文件應補充

### 客戶清單

文件新增的 `StartTime`、`EndTime`、`SearchData` 與程式不一致。實際 Query 為：

- `page`：最小值 1。
- `pageSize`：預設值、最大值。
- `sortField`：允許欄位白名單。
- `sortDirection`：`asc` 或 `desc`。
- `keyword`：搜尋欄位、最大長度、是否模糊搜尋。
- `startDate`、`endDate`：格式、時區、起日不得晚於迄日。

補上實際回傳：

- `columns`
- `rows`
- `currentPage`
- `pageSize`
- `totalCount`
- `totalPages`
- `sortField`
- `sortDirection`
- `userRole`

並定義無資料、超過最後一頁、非法排序欄位及資料庫錯誤。

### 客戶新增/更新

每個欄位補上：

- 必填與否
- 型別
- 最小/最大長度
- 格式或允許值
- 範例
- 空字串與 null 規則
- 新增時是否可省略
- 更新時是否可修改

建議至少定義：

| 欄位 | 建議規則 |
|---|---|
| Name | 必填，長度上限 |
| BusinessType | 必填，有效 ID |
| County | 必填，有效縣市代碼 |
| Township | 必填，且屬於所選縣市 |
| Address | 必填或明確標為選填 |
| Contactor | 必填與長度 |
| Phone | 台灣市話/手機格式或寬鬆格式 |
| TransactionDate | `yyyy-MM-dd` |
| PaymentType | 單選 ID 或多選 ID 陣列 |
| Price | 非負整數、最大值、幣別 |
| Sales | 是否為帳號 ID 或自由文字 |
| Memo | 最多 500 字 |

### 帳號 API

- 新增/更新成功不應只以字串表示。
- Update 是否允許變更 Email、空密碼是否代表不變更，需要明定。
- Role 允許值需列舉。
- IsActive 停用後的 Token 行為需說明。
- GetAccount 查無資料的回應需定義。
- 帳號管理 API 應明定只允許 Admin。

### 基礎資料 API

文件列出縣市與鄉鎮，但目前沒有對應 Controller 路由。另應補：

- 產業類型列表
- 付款方式列表
- 鄉鎮依縣市連動
- ID 與顯示名稱格式
- 快取與排序規則

## P1：畫面文件應補充

### 共通狀態

每個主要畫面至少增加：

- Loading
- Empty
- API error
- 401 Token 過期
- 403 權限不足
- 404 資料不存在
- 欄位驗證錯誤
- 網路中斷/重試
- 操作成功提示
- 防止重複送出

### 登入畫面

- 帳號或密碼錯誤訊息位置。
- 顯示/隱藏密碼。
- Enter 送出與送出中按鈕狀態。
- 連續失敗、鎖定、逾時及限流規則。
- 登入成功後導向規則。
- 登出與 Token 清除規則。

### 客戶清單

- 搜尋涵蓋哪些欄位。
- 日期篩選使用哪個日期欄位。
- 預設排序與可排序欄位。
- 頁面大小與總筆數。
- 欄位過長、電話、日期與金額顯示格式。
- 刪除確認視窗與刪除後分頁行為。
- 匯入按鈕目前為開發中，應標記不在本期或補上完整流程。

### 客戶 Popup

- 新增、編輯、唯讀三種狀態各自的按鈕與欄位。
- 必填符號、錯誤文字、字數與格式限制。
- 縣市變更後重載鄉鎮的行為。
- 付款方式目前畫面可複選，但後端型別為單一 `int`，必須決策。
- 價格輸入、千分位、幣別與儲存值。
- 關閉未儲存資料時是否提醒。
- 儲存成功、失敗與重複點擊處理。

### 客戶資料匯入

修訂文件已補上建議契約，狀態為「待實作」：

- `POST /api/CustomerApi/ImportCustomers/Validate`：以 `multipart/form-data` 上傳 `.xlsx` 或 UTF-8 `.csv`，只驗證不寫入。
- `POST /api/CustomerApi/ImportCustomers/Commit`：使用一次性的 `importToken` 確認整批寫入。
- 檔案限制：最大 5 MB、最多 5,000 筆、禁止 `.xlsm` 巨集檔。
- 重複策略：`Reject`、`Skip`、`Update`；`Update` 僅 Admin。
- 回傳逐列錯誤：row、field、code、message、value。
- 正式寫入使用整批交易，任一筆失敗則全部回復。

### 響應式與無障礙

- 補手機與平板版畫面或明定僅支援桌面。
- 定義鍵盤操作、焦點順序、Modal 焦點鎖定。
- Icon 需有文字或 `aria-label`。
- 顏色對比、錯誤訊息不可只用顏色表達。

## P2：文件治理建議

- 增加文件版本、作者、審核者、更新日期與變更紀錄。
- 增加系統範圍、非範圍、名詞表及角色說明。
- 增加流程圖：登入、Token 刷新、客戶新增/更新/刪除。
- 增加資料字典及列舉值。
- 增加非功能需求：效能、併發、瀏覽器、時區、備份、稽核 Log、個資保存。
- 增加驗收條件與測試案例編號，讓畫面、API、測試可互相追蹤。
- 建議以 OpenAPI/Swagger 作為 API 契約來源，Word 保留業務說明、畫面與流程，避免兩邊長期不同步。

## 建議的 API 單頁模板

每支 API 使用相同結構：

1. 名稱與目的
2. Method 與 Route
3. Authentication 與角色
4. Request Headers
5. Path Parameters
6. Query Parameters
7. Request Body 欄位表
8. 成功回應欄位表與合法 JSON
9. 錯誤回應與 Status Code
10. 驗證規則
11. 業務規則
12. 範例與備註

## 文件品質問題

- 多數段落使用 Normal 或 List Paragraph，只有「API」使用 Heading 1，導覽層級不足。
- JSON 範例存在漏引號、錯誤括號、尾端逗號、Email 未加引號及欄位名不一致，不能直接複製測試。
- API 表格大量合併儲存格，閱讀與維護成本較高；Request、Response、Example 建議分開。
- 文件沒有目錄、頁碼、版本資訊及變更紀錄。
- 文件包含 7 張畫面，但無圖號、版本、狀態說明及對應 API。

## 視覺檢查限制

已檢視文件內嵌的 5 張畫面。因目前環境缺少 LibreOffice/soffice，無法將整份 DOCX 渲染成逐頁圖片，因此未完成頁面分頁、表格跨頁、文字裁切及頁首頁尾的完整視覺 QA。
