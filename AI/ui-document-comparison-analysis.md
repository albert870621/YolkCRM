# Yolk 畫面與文件比對修正

日期：2026-06-14

## 比對依據

- `Yolk_補充修訂版.docx` 內嵌的 7 張畫面稿。
- 文件第 2 章角色權限矩陣與第 9 章畫面狀態規格。
- 實際 Razor View、CSS 與瀏覽器輸出。

## 發現的主要差異

- 側欄顯示文件未定義的儀表板、訂單、數據分析與日誌選單。
- 品牌顯示為「管理員儀表板」，與稿件的「客戶管理系統」不符。
- 角色名稱、側欄功能與說明文字未依 Admin、User、Viewer 切換。
- 客戶頁搜尋列、操作按鈕、表格、分頁與留白比例與稿件差異明顯。
- Popup 尺寸、標題區、欄位高度與 Footer 不符合資料編輯稿。
- 登入頁仍載入舊黑綠動畫 CSS，可能污染字型與全域樣式。
- 權限管理 Action 指向不存在的預設 View 路徑，且 MVC Authorize 無法接收
  存在 sessionStorage 的 JWT。

## 已完成修正

- 側欄只保留客戶管理與 Admin 專屬權限管理。
- 品牌、角色名稱與頁面說明依角色切換。
- 建立 `crm.css`，統一黃白色系、搜尋列、表格、分頁、按鈕與 Popup。
- 客戶清單保留額外需求的勾選與批次刪除按鈕。
- 登入頁移除舊 `login.css`，調整卡片、盾牌圖示、欄位與按鈕比例。
- 權限管理頁套用相同版型，新增角色篩選。
- 權限管理 Action 明確指向 `Views/Private/AccountManage.cshtml`。
- 頁面框架允許載入，帳號資料 API 仍以 Admin 授權保護。

## 驗證結果

- `dotnet build`：成功，0 errors。
- `/Home/Login`：HTTP 200。
- `/Home/Index`：HTTP 200。
- `/Home/AccountManagement`：HTTP 200。
- `/css/crm.css`：HTTP 200。
- 瀏覽器確認登入頁未載入舊 `login.css`，且無 JavaScript error。

## 驗證限制

本機缺少 LibreOffice，無法將整份 DOCX 轉成逐頁 PNG；已改為直接抽取並檢視
文件內嵌的 7 張原始畫面稿。未使用正式帳密，因此含真實資料列的登入後截圖
未執行。
