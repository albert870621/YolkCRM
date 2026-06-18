# Popup Partial View 問題分析

日期：2026-06-14

## 問題原因

`Views/Shared/_PopupPartial.cshtml` 在 `Fields` 不為 null 時載入 `_PopupFields`。
`PopupFormViewModel.Fields` 預設為空集合，因此條件成立，但專案中缺少
`Views/Shared/_PopupFields.cshtml`，造成登入後首頁 Render 時拋出
`InvalidOperationException`。

## 修正內容

- 僅在 `Fields.Count > 0` 時載入欄位 Partial。
- 補上 `_PopupFields.cshtml`，支援 text、readonly、number、date、select、
  checkbox 與 textarea 欄位，保留未來由伺服器端傳入欄位的能力。
- 未變更現有 Popup、API 或前端動態欄位架構。

## 驗證結果

- `dotnet build`：成功，0 errors。
- `GET /Home/Index`：HTTP 200。
- 首頁 HTML 包含 `dynamicModal` 與 `formFieldsContainer`。
- 回應中不再出現 `_PopupFields` 找不到的例外。
- 無 Token 時正常返回登入頁，瀏覽器無新增 JavaScript error。
