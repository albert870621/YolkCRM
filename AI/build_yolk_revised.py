from copy import deepcopy
from datetime import date
from pathlib import Path

from docx import Document
from docx.enum.section import WD_SECTION
from docx.enum.style import WD_STYLE_TYPE
from docx.enum.table import WD_ALIGN_VERTICAL, WD_TABLE_ALIGNMENT
from docx.enum.text import WD_ALIGN_PARAGRAPH, WD_BREAK
from docx.oxml import OxmlElement
from docx.oxml.ns import qn
from docx.shared import Inches, Pt, RGBColor


ROOT = Path(__file__).resolve().parents[1]
SOURCE = ROOT / "Yolk.docx"
OUTPUT = ROOT / "Yolk_補充修訂版.docx"

BLUE = "2E74B5"
DARK = "1F2937"
MUTED = "6B7280"
HEADER_FILL = "E8EEF5"
LIGHT_FILL = "F4F6F9"
CAUTION_FILL = "FFF4CE"
RISK_FILL = "FDECEC"
WHITE = "FFFFFF"
TABLE_WIDTH_DXA = 9360
TABLE_INDENT_DXA = 120


def set_run_font(run, name="Microsoft JhengHei", size=11, bold=None, color=None):
    run.font.name = name
    run.font.size = Pt(size)
    if bold is not None:
        run.bold = bold
    if color:
        run.font.color.rgb = RGBColor.from_string(color)
    rpr = run._element.get_or_add_rPr()
    rfonts = rpr.rFonts
    if rfonts is None:
        rfonts = OxmlElement("w:rFonts")
        rpr.insert(0, rfonts)
    for attr in ("ascii", "hAnsi", "eastAsia", "cs"):
        rfonts.set(qn(f"w:{attr}"), name)


def set_cell_shading(cell, fill):
    tc_pr = cell._tc.get_or_add_tcPr()
    shd = tc_pr.find(qn("w:shd"))
    if shd is None:
        shd = OxmlElement("w:shd")
        tc_pr.append(shd)
    shd.set(qn("w:fill"), fill)


def set_cell_margins(cell, top=80, start=120, bottom=80, end=120):
    tc = cell._tc
    tc_pr = tc.get_or_add_tcPr()
    tc_mar = tc_pr.first_child_found_in("w:tcMar")
    if tc_mar is None:
        tc_mar = OxmlElement("w:tcMar")
        tc_pr.append(tc_mar)
    for margin, value in (("top", top), ("start", start), ("bottom", bottom), ("end", end)):
        node = tc_mar.find(qn(f"w:{margin}"))
        if node is None:
            node = OxmlElement(f"w:{margin}")
            tc_mar.append(node)
        node.set(qn("w:w"), str(value))
        node.set(qn("w:type"), "dxa")


def set_table_geometry(table, widths_dxa):
    table.alignment = WD_TABLE_ALIGNMENT.CENTER
    table.autofit = False
    tbl_pr = table._tbl.tblPr
    tbl_w = tbl_pr.find(qn("w:tblW"))
    if tbl_w is None:
        tbl_w = OxmlElement("w:tblW")
        tbl_pr.append(tbl_w)
    tbl_w.set(qn("w:w"), str(sum(widths_dxa)))
    tbl_w.set(qn("w:type"), "dxa")

    tbl_ind = tbl_pr.find(qn("w:tblInd"))
    if tbl_ind is None:
        tbl_ind = OxmlElement("w:tblInd")
        tbl_pr.append(tbl_ind)
    tbl_ind.set(qn("w:w"), str(TABLE_INDENT_DXA))
    tbl_ind.set(qn("w:type"), "dxa")

    grid = table._tbl.tblGrid
    for child in list(grid):
        grid.remove(child)
    for width in widths_dxa:
        col = OxmlElement("w:gridCol")
        col.set(qn("w:w"), str(width))
        grid.append(col)

    for row in table.rows:
        for index, cell in enumerate(row.cells):
            width = widths_dxa[index]
            tc_pr = cell._tc.get_or_add_tcPr()
            tc_w = tc_pr.find(qn("w:tcW"))
            if tc_w is None:
                tc_w = OxmlElement("w:tcW")
                tc_pr.append(tc_w)
            tc_w.set(qn("w:w"), str(width))
            tc_w.set(qn("w:type"), "dxa")
            cell.width = Inches(width / 1440)
            cell.vertical_alignment = WD_ALIGN_VERTICAL.CENTER
            set_cell_margins(cell)


def set_table_borders(table, color="B8C2CC", size="4"):
    tbl_pr = table._tbl.tblPr
    borders = tbl_pr.find(qn("w:tblBorders"))
    if borders is None:
        borders = OxmlElement("w:tblBorders")
        tbl_pr.append(borders)
    for edge in ("top", "left", "bottom", "right", "insideH", "insideV"):
        tag = qn(f"w:{edge}")
        node = borders.find(tag)
        if node is None:
            node = OxmlElement(f"w:{edge}")
            borders.append(node)
        node.set(qn("w:val"), "single")
        node.set(qn("w:sz"), size)
        node.set(qn("w:space"), "0")
        node.set(qn("w:color"), color)


def set_repeat_table_header(row):
    tr_pr = row._tr.get_or_add_trPr()
    tbl_header = tr_pr.find(qn("w:tblHeader"))
    if tbl_header is None:
        tbl_header = OxmlElement("w:tblHeader")
        tr_pr.append(tbl_header)
    tbl_header.set(qn("w:val"), "true")


def set_keep_with_next(paragraph):
    p_pr = paragraph._p.get_or_add_pPr()
    keep_next = p_pr.find(qn("w:keepNext"))
    if keep_next is None:
        keep_next = OxmlElement("w:keepNext")
        p_pr.append(keep_next)


def set_outline_level(style, level):
    p_pr = style.element.get_or_add_pPr()
    outline = p_pr.find(qn("w:outlineLvl"))
    if outline is None:
        outline = OxmlElement("w:outlineLvl")
        p_pr.append(outline)
    outline.set(qn("w:val"), str(level))


def ensure_style(doc, name, size, color=DARK, bold=False, before=0, after=6, outline=None):
    try:
        style = doc.styles[name]
    except KeyError:
        style = doc.styles.add_style(name, WD_STYLE_TYPE.PARAGRAPH)
    style.font.name = "Microsoft JhengHei"
    style.font.size = Pt(size)
    style.font.bold = bold
    style.font.color.rgb = RGBColor.from_string(color)
    rpr = style.element.get_or_add_rPr()
    rfonts = rpr.rFonts
    if rfonts is None:
        rfonts = OxmlElement("w:rFonts")
        rpr.insert(0, rfonts)
    for attr in ("ascii", "hAnsi", "eastAsia", "cs"):
        rfonts.set(qn(f"w:{attr}"), "Microsoft JhengHei")
    style.paragraph_format.space_before = Pt(before)
    style.paragraph_format.space_after = Pt(after)
    style.paragraph_format.line_spacing = 1.25
    if outline is not None:
        set_outline_level(style, outline)
    return style


def add_heading(doc, text, level=1):
    style_name = {1: "補充標題 1", 2: "補充標題 2", 3: "補充標題 3"}[level]
    p = doc.add_paragraph(style=style_name)
    run = p.add_run(text)
    set_run_font(run, size={1: 16, 2: 13, 3: 11}[level], bold=True, color=BLUE if level < 3 else DARK)
    set_keep_with_next(p)
    return p


def add_body(doc, text, bold_prefix=None):
    p = doc.add_paragraph(style="補充本文")
    if bold_prefix and text.startswith(bold_prefix):
        r1 = p.add_run(bold_prefix)
        set_run_font(r1, bold=True)
        r2 = p.add_run(text[len(bold_prefix):])
        set_run_font(r2)
    else:
        r = p.add_run(text)
        set_run_font(r)
    return p


def add_bullets(doc, items):
    for item in items:
        p = doc.add_paragraph(style="補充項目")
        p.paragraph_format.left_indent = Inches(0.25)
        p.paragraph_format.first_line_indent = Inches(-0.18)
        marker = p.add_run("• ")
        set_run_font(marker, bold=True, color=BLUE)
        run = p.add_run(item)
        set_run_font(run)


def add_callout(doc, title, text, fill=LIGHT_FILL):
    table = doc.add_table(rows=1, cols=1)
    set_table_geometry(table, [TABLE_WIDTH_DXA])
    cell = table.cell(0, 0)
    set_cell_shading(cell, fill)
    p = cell.paragraphs[0]
    p.paragraph_format.space_after = Pt(0)
    r1 = p.add_run(f"{title}：")
    set_run_font(r1, bold=True, color=DARK)
    r2 = p.add_run(text)
    set_run_font(r2, color=DARK)
    doc.add_paragraph(style="補充表格間距")


def add_table(doc, headers, rows, widths_dxa=None, font_size=9):
    if widths_dxa is None:
        count = len(headers)
        base = TABLE_WIDTH_DXA // count
        widths_dxa = [base] * count
        widths_dxa[-1] += TABLE_WIDTH_DXA - sum(widths_dxa)
    table = doc.add_table(rows=1, cols=len(headers))
    set_table_geometry(table, widths_dxa)
    set_table_borders(table)
    header = table.rows[0]
    set_repeat_table_header(header)
    for index, text in enumerate(headers):
        cell = header.cells[index]
        set_cell_shading(cell, HEADER_FILL)
        p = cell.paragraphs[0]
        p.alignment = WD_ALIGN_PARAGRAPH.CENTER
        p.paragraph_format.space_after = Pt(0)
        r = p.add_run(str(text))
        set_run_font(r, size=font_size, bold=True, color=DARK)
    for row_data in rows:
        cells = table.add_row().cells
        for index, value in enumerate(row_data):
            p = cells[index].paragraphs[0]
            p.paragraph_format.space_after = Pt(0)
            r = p.add_run(str(value))
            set_run_font(r, size=font_size, color=DARK)
    set_table_geometry(table, widths_dxa)
    doc.add_paragraph(style="補充表格間距")
    return table


def add_code_block(doc, text):
    table = doc.add_table(rows=1, cols=1)
    set_table_geometry(table, [TABLE_WIDTH_DXA])
    cell = table.cell(0, 0)
    set_cell_shading(cell, "F7F7F7")
    p = cell.paragraphs[0]
    p.paragraph_format.space_after = Pt(0)
    for index, line in enumerate(text.strip().splitlines()):
        if index:
            p.add_run().add_break()
        run = p.add_run(line)
        set_run_font(run, name="Consolas", size=8.5, color=DARK)
    doc.add_paragraph(style="補充表格間距")


def add_page_number(paragraph):
    paragraph.alignment = WD_ALIGN_PARAGRAPH.RIGHT
    run = paragraph.add_run("Yolk CRM 補充版｜")
    set_run_font(run, size=8, color=MUTED)
    fld_char1 = OxmlElement("w:fldChar")
    fld_char1.set(qn("w:fldCharType"), "begin")
    instr_text = OxmlElement("w:instrText")
    instr_text.set(qn("xml:space"), "preserve")
    instr_text.text = " PAGE "
    fld_char2 = OxmlElement("w:fldChar")
    fld_char2.set(qn("w:fldCharType"), "end")
    run._r.append(fld_char1)
    run._r.append(instr_text)
    run._r.append(fld_char2)


def configure_styles(doc):
    ensure_style(doc, "補充標題 1", 16, BLUE, True, 18, 10, 0)
    ensure_style(doc, "補充標題 2", 13, BLUE, True, 14, 7, 1)
    ensure_style(doc, "補充標題 3", 11, DARK, True, 10, 5, 2)
    ensure_style(doc, "補充本文", 11, DARK, False, 0, 6)
    ensure_style(doc, "補充項目", 11, DARK, False, 0, 4)
    ensure_style(doc, "補充表格間距", 4, WHITE, False, 0, 4)


def improve_existing_heading_structure(doc):
    h1_text = {"登入畫面", "主頁面", "客戶資料Popup", "權限管理", "使用者資料popup", "API"}
    h2_text = {"Admin", "User", "Viewer"}
    for p in doc.paragraphs:
        text = p.text.strip().replace("\xa0", "")
        if text in h1_text:
            p.style = "補充標題 1"
        elif text in h2_text:
            p.style = "補充標題 2"
        elif p.style.name == "List Paragraph" and text:
            p.style = "補充標題 2"


def add_revision_content(doc):
    section = doc.add_section(WD_SECTION.NEW_PAGE)
    section.page_width = Inches(8.27)
    section.page_height = Inches(11.69)
    section.top_margin = Inches(0.75)
    section.bottom_margin = Inches(0.75)
    section.left_margin = Inches(0.885)
    section.right_margin = Inches(0.885)
    section.header_distance = Inches(0.35)
    section.footer_distance = Inches(0.35)
    section.footer.is_linked_to_previous = False
    footer_p = section.footer.paragraphs[0]
    add_page_number(footer_p)

    title = doc.add_paragraph()
    title.alignment = WD_ALIGN_PARAGRAPH.CENTER
    title.paragraph_format.space_after = Pt(4)
    r = title.add_run("Yolk CRM 系統文件")
    set_run_font(r, size=22, bold=True, color=DARK)
    subtitle = doc.add_paragraph()
    subtitle.alignment = WD_ALIGN_PARAGRAPH.CENTER
    subtitle.paragraph_format.space_after = Pt(14)
    r = subtitle.add_run("規格補充與勘誤｜版本 1.1")
    set_run_font(r, size=13, bold=True, color=BLUE)

    add_callout(
        doc,
        "適用原則",
        "本章節是原文件的補充與勘誤。發生衝突時，以本章節列出的目前程式路由、欄位型別與待決議標記為準；待前後端完成修正後，應再更新為最終契約。",
        CAUTION_FILL,
    )

    add_heading(doc, "1. 文件資訊與範圍", 1)
    add_table(
        doc,
        ["項目", "內容"],
        [
            ["文件版本", "1.1"],
            ["修訂日期", date.today().isoformat()],
            ["系統", "Yolk CRM 客戶管理系統"],
            ["涵蓋範圍", "登入、帳號管理、客戶清單、客戶新增/編輯/檢視/刪除、角色權限、基礎資料"],
            ["現況技術", "ASP.NET Core MVC/API、.NET 9、EF Core、SQL Server、Razor、jQuery、Bootstrap"],
            ["契約基準", "目前 Controller、DTO、Service 與前端呼叫；不一致項目另列為待修正"],
        ],
        [2700, 6660],
    )

    add_heading(doc, "1.1 版本異動紀錄", 2)
    add_table(
        doc,
        ["版本", "日期", "異動摘要"],
        [
            ["1.0", "2026-06-10 前", "原始畫面與部分 API 欄位說明"],
            ["1.1", date.today().isoformat(), "補上文件治理、權限、API 現況契約、錯誤碼、驗證、畫面狀態、資安與驗收條件"],
        ],
        [1200, 1800, 6360],
    )

    add_heading(doc, "2. 角色與權限矩陣", 1)
    add_table(
        doc,
        ["功能", "Admin", "User", "Viewer", "後端要求"],
        [
            ["查詢客戶", "允許", "允許", "允許", "需有效 JWT"],
            ["查看客戶明細", "允許", "允許", "允許", "需有效 JWT"],
            ["新增客戶", "允許", "允許", "禁止", "Controller 必須驗證角色"],
            ["編輯客戶", "允許", "允許", "禁止", "Controller 必須驗證角色"],
            ["刪除客戶", "允許", "禁止", "禁止", "僅 Admin"],
            ["匯入資料", "允許", "允許", "禁止", "需有效 JWT；覆蓋既有資料僅 Admin"],
            ["帳號管理", "允許", "禁止", "禁止", "應限制 Admin；目前 Account API 尚未逐支限制"],
        ],
        [2400, 1050, 1050, 1050, 3810],
    )
    add_callout(doc, "重要", "權限必須由 API 後端執行。前端隱藏按鈕只屬於使用者介面控制，不能作為授權機制。", RISK_FILL)

    add_heading(doc, "3. 共通 API 規格", 1)
    add_heading(doc, "3.1 Request Headers", 2)
    add_table(
        doc,
        ["Header", "必要性", "格式/說明"],
        [
            ["Content-Type", "有 Body 時必填", "application/json; charset=utf-8"],
            ["Authorization", "除 SignIn/Refresh 外必填", "Bearer {accessToken}"],
            ["X-Correlation-Id", "建議", "由前端或 API Gateway 產生；用於追蹤，不得包含個資"],
        ],
        [2500, 1800, 5060],
    )

    add_heading(doc, "3.2 建議的共通回應格式", 2)
    add_body(doc, "目前程式回應包含純字串、DTO 與匿名物件。下列格式是後續統一目標；在程式尚未完成前，測試仍須依各 API 的「目前回應」驗證。")
    add_code_block(
        doc,
        """
{
  "success": true,
  "data": {},
  "message": "操作成功",
  "errorCode": null,
  "traceId": "00-..."
}
""",
    )

    add_heading(doc, "3.3 HTTP Status 與錯誤碼", 2)
    add_table(
        doc,
        ["HTTP", "錯誤碼", "使用時機", "前端處理"],
        [
            ["400", "VALIDATION_ERROR", "欄位格式、範圍或業務規則錯誤", "顯示欄位錯誤，不清除使用者輸入"],
            ["401", "TOKEN_INVALID", "未登入、Token 無效或已過期", "嘗試刷新；失敗則導向登入"],
            ["403", "FORBIDDEN", "角色沒有操作權限", "顯示權限不足，不重試"],
            ["404", "RESOURCE_NOT_FOUND", "客戶或帳號不存在", "關閉失效畫面並重新載入清單"],
            ["409", "CONFLICT", "Email 重複或資料已被變更", "提示重新確認或重新載入"],
            ["423", "ACCOUNT_LOCKED", "帳號鎖定", "顯示鎖定訊息與聯絡方式"],
            ["429", "RATE_LIMITED", "登入或 API 呼叫過於頻繁", "依 Retry-After 延後重試"],
            ["500", "INTERNAL_ERROR", "未預期錯誤", "顯示一般錯誤與 traceId，不顯示例外細節"],
        ],
        [900, 2100, 3100, 3260],
        8.5,
    )

    add_heading(doc, "4. API 路由總覽與勘誤", 1)
    add_table(
        doc,
        ["功能", "Method", "目前程式 Route", "狀態/勘誤"],
        [
            ["登入", "POST", "/api/AccountApi/SignIn", "文件正確；登入頁目前誤用 /Login"],
            ["刷新 Token", "POST", "/api/AccountApi/Refresh", "原文件缺漏"],
            ["取得全部帳號", "GET", "/api/AccountApi/GetAllAccount", "需補 Admin 限制"],
            ["取得帳號", "GET", "/api/AccountApi/GetAccount/{email}", "Email 應 URL encode"],
            ["新增帳號", "POST", "/api/AccountApi/AddAccount", "需補 Admin 限制"],
            ["更新帳號", "POST", "/api/AccountApi/UpdateAccount", "需補 Admin 限制"],
            ["客戶清單", "GET", "/api/CustomerApi/GetAllCustomers", "文件 Route 正確；前端仍呼叫 /List"],
            ["客戶明細", "GET", "/api/CustomerApi/GetCustomer/{id}", "文件需補 {id}；前端仍呼叫 /Detail/{id}"],
            ["新增表單", "GET", "/api/CustomerApi/NewForm", "原文件缺漏"],
            ["新增/更新客戶", "POST", "/api/CustomerApi/SaveCustomer", "文件名稱正確；前端仍呼叫 /Save"],
            ["刪除客戶", "DELETE", "/api/CustomerApi/DeleteCustomer/{id}", "文件需補 {id}；前端仍呼叫 /Delete/{id}"],
            ["驗證匯入檔", "POST", "/api/CustomerApi/ImportCustomers/Validate", "建議契約，尚未實作"],
            ["確認匯入", "POST", "/api/CustomerApi/ImportCustomers/Commit", "建議契約，尚未實作"],
            ["縣市/鄉鎮/產業/付款", "-", "尚無公開 Controller Route", "Service 已存在，API 待實作"],
        ],
        [1900, 900, 3700, 2860],
        8.5,
    )

    add_heading(doc, "5. 帳號與認證 API", 1)
    add_heading(doc, "5.1 登入 SignIn", 2)
    add_table(
        doc,
        ["項目", "內容"],
        [
            ["Method / Route", "POST /api/AccountApi/SignIn"],
            ["Authentication", "AllowAnonymous"],
            ["Request Body", "UserName: string（Email 帳號）；Pwd: string（密碼）"],
            ["成功", "200；目前回傳 JwtTokenDTO，至少包含 token"],
            ["失敗", "目前為 400 並回傳 status；目標應依情境使用 401/423/429"],
            ["待修正", "登入頁目前送出 Password 且呼叫 /Login，與 DTO/Controller 不一致"],
        ],
        [2700, 6660],
    )
    add_code_block(
        doc,
        """
{
  "UserName": "account@example.com",
  "Pwd": "password"
}
""",
    )

    add_heading(doc, "5.2 Refresh", 2)
    add_table(
        doc,
        ["項目", "內容"],
        [
            ["Method / Route", "POST /api/AccountApi/Refresh"],
            ["Authentication", "AllowAnonymous；但必須驗證 refreshToken"],
            ["Request Body", "Token: string；RefreshToken: string"],
            ["成功", "200，回傳新的 Token 與 RefreshToken"],
            ["失敗", "401：RefreshToken 無效/過期；400：Request 不完整"],
            ["待修正", "目前 principal 判斷流程與 Token 回傳邏輯需再驗證；文件先列為現況介面"],
        ],
        [2700, 6660],
    )

    add_heading(doc, "5.3 帳號管理欄位", 2)
    add_table(
        doc,
        ["欄位", "型別", "新增", "更新", "規則"],
        [
            ["Name", "string", "必填", "必填", "顯示名稱；建議 1-100 字"],
            ["Email", "string", "必填", "識別欄位", "合法 Email；不得重複；是否允許變更待決議"],
            ["Pwd", "string", "必填", "可空白", "更新空白代表不變更；不得在回應或 Log 中輸出"],
            ["Role", "string", "必填", "必填", "Admin、User、Viewer"],
            ["IsActive", "boolean", "必填", "必填", "false 後既有 Token 是否立即失效待定"],
        ],
        [1650, 1200, 1100, 1100, 4310],
    )
    add_heading(doc, "5.4 權限管理畫面與 API 缺口", 2)
    add_table(
        doc,
        ["畫面功能", "目前文件/畫面", "目前 API", "需要補充或修正"],
        [
            ["姓名/Email 搜尋", "SearchData", "GetAllAccount 無 Query 參數", "新增 keyword Query 或由前端本地篩選，須明定"],
            ["角色篩選", "所有角色下拉", "無 role Query 參數", "新增 role Query 與允許值"],
            ["分頁", "畫面有頁碼與總筆數", "GetAllAccount 回傳完整 List", "新增 page/pageSize 與分頁回應"],
            ["上次登入時間", "清單顯示", "AccountDTO 無欄位", "新增 LastLoginAt 或從畫面移除"],
            ["刪除帳號", "清單有刪除按鈕", "沒有 DeleteAccount API", "決定停用或刪除；建議優先停用並保留稽核"],
            ["新增使用者", "Popup 無密碼欄位", "AddAccountDTO.Pwd 必填", "新增密碼/邀請設定流程"],
            ["編輯使用者", "Popup 可改 Email", "Update 以 Email 查找", "Email 若可改，需另有不可變 UserId"],
            ["角色名稱", "畫面顯示中文", "API 使用 Admin/User/Viewer", "定義顯示名稱與傳輸值映射"],
        ],
        [1800, 2250, 2250, 3060],
        8.0,
    )

    add_heading(doc, "6. 客戶 API", 1)
    add_heading(doc, "6.1 客戶清單 GetAllCustomers", 2)
    add_body(doc, "Method / Route：GET /api/CustomerApi/GetAllCustomers。原文件新增的 StartTime、EndTime、SearchData 與程式 Query 名稱不一致，應依下表統一。")
    add_table(
        doc,
        ["Query", "型別", "預設", "規則"],
        [
            ["page", "int", "1", "最小 1；超過最後一頁回空 rows 或調整頁碼需統一"],
            ["pageSize", "int", "10", "建議限制 1-100"],
            ["sortField", "string?", "TransactionDate", "允許 Name、BusinessType、TransactionDate、Contactor"],
            ["sortDirection", "string", "asc", "僅 asc/desc；其他值回 400"],
            ["keyword", "string?", "空", "搜尋 Name、Contactor、Phone、Address；建議最多 100 字"],
            ["startDate", "string?", "空", "yyyy-MM-dd，篩選 TransactionDate"],
            ["endDate", "string?", "空", "yyyy-MM-dd；不得早於 startDate"],
        ],
        [1700, 1100, 1500, 5060],
        8.5,
    )
    add_body(doc, "目前成功回應為 CustomerListResponse，包含 columns、rows、currentPage、pageSize、totalCount、totalPages、sortField、sortDirection、userRole。rows 的 Id 是 Guid 字串，TransactionDate 格式為 yyyy-MM-dd。")

    add_heading(doc, "6.2 客戶明細 GetCustomer", 2)
    add_table(
        doc,
        ["項目", "內容"],
        [
            ["Method / Route", "GET /api/CustomerApi/GetCustomer/{id}"],
            ["Path", "id: Guid，客戶識別碼"],
            ["成功", "200；PopupFormResponse：success、fields、isReadOnly"],
            ["找不到", "404；不得回傳內部例外"],
            ["權限", "Admin/User 可編輯；Viewer 回傳 isReadOnly=true"],
            ["注意", "回傳是動態欄位陣列，不是原文件所列的單一 Customer JSON"],
        ],
        [2700, 6660],
    )

    add_heading(doc, "6.3 NewForm", 2)
    add_table(
        doc,
        ["項目", "內容"],
        [
            ["Method / Route", "GET /api/CustomerApi/NewForm"],
            ["權限", "Admin、User"],
            ["成功", "200；回傳新增用 fields 與 isReadOnly=false"],
            ["禁止", "403；Viewer 不可取得新增表單"],
            ["待改善", "產業、縣市、鄉鎮、付款方式目前部分為程式內固定選項，應改由基礎資料 API 提供"],
        ],
        [2700, 6660],
    )

    add_heading(doc, "6.4 SaveCustomer", 2)
    add_table(
        doc,
        ["項目", "內容"],
        [
            ["Method / Route", "POST /api/CustomerApi/SaveCustomer"],
            ["新增判斷", "PkCustomerId 未提供或為 Guid.Empty"],
            ["更新判斷", "PkCustomerId 提供有效 Guid"],
            ["權限", "Admin、User"],
            ["目前成功", "200；{ success: true, message: string }"],
            ["待修正", "前端 hidden 欄位目前命名 Id，DTO 使用 PkCustomerId，必須統一"],
        ],
        [2700, 6660],
    )

    add_heading(doc, "6.5 DeleteCustomer", 2)
    add_table(
        doc,
        ["項目", "內容"],
        [
            ["Method / Route", "DELETE /api/CustomerApi/DeleteCustomer/{id}"],
            ["Path", "id: Guid"],
            ["權限", "僅 Admin"],
            ["成功", "200；{ success: true, message: string }"],
            ["找不到", "目標應為 404"],
            ["重大勘誤", "目前 Service 未實際刪除或設定刪除旗標，卻回傳成功；完成程式修正前不得視為已刪除"],
        ],
        [2700, 6660],
    )

    add_heading(doc, "6.6 客戶資料匯入 ImportCustomers", 2)
    add_callout(
        doc,
        "狀態",
        "下列為建議 API 契約，目前專案尚未實作。匯入採「驗證」與「確認寫入」兩階段，禁止上傳後直接寫入正式資料。",
        CAUTION_FILL,
    )
    add_heading(doc, "6.6.1 驗證匯入檔", 3)
    add_table(
        doc,
        ["項目", "內容"],
        [
            ["Method / Route", "POST /api/CustomerApi/ImportCustomers/Validate"],
            ["Content-Type", "multipart/form-data"],
            ["權限", "Admin、User"],
            ["檔案格式", ".xlsx 或 UTF-8 .csv；不得接受含巨集的 .xlsm"],
            ["限制", "單檔最大 5 MB；最多 5,000 筆資料；第一列為欄位名稱"],
            ["行為", "只解析與驗證，不寫入資料庫；回傳 importToken、摘要與逐列錯誤"],
            ["Token 效期", "建議 30 分鐘，單次使用；Token 必須綁定上傳者與檔案雜湊"],
        ],
        [2700, 6660],
    )
    add_heading(doc, "multipart/form-data 欄位", 3)
    add_table(
        doc,
        ["欄位", "型別", "必要性", "說明"],
        [
            ["file", "binary", "必填", "客戶匯入檔；副檔名與 MIME type 必須同時驗證"],
            ["duplicatePolicy", "string", "選填", "Reject（預設）、Skip、Update；Update 僅 Admin 可用"],
            ["dateFormat", "string", "選填", "預設 yyyy-MM-dd；目前只允許文件列出的格式"],
        ],
        [1800, 1400, 1400, 4760],
    )
    add_code_block(
        doc,
        """
curl -X POST "/api/CustomerApi/ImportCustomers/Validate" \
  -H "Authorization: Bearer {token}" \
  -F "file=@customers.xlsx" \
  -F "duplicatePolicy=Reject" \
  -F "dateFormat=yyyy-MM-dd"
""",
    )

    add_heading(doc, "6.6.2 匯入檔欄位", 3)
    add_table(
        doc,
        ["欄位名稱", "必要性", "格式/範例", "驗證規則"],
        [
            ["Name", "必填", "ABC Club", "1-200 字"],
            ["BusinessType", "必填", "餐飲服務業或有效 ID", "必須對應既有產業類型"],
            ["County", "必填", "A 或臺北市", "必須對應有效縣市"],
            ["Township", "必填", "A01 或中正區", "必須屬於 County"],
            ["Address", "必填", "忠孝東路一段 1 號", "最多 300 字"],
            ["Contactor", "必填", "王小明", "最多 100 字"],
            ["Phone", "必填", "02-2345-6789", "最多 30 字"],
            ["TransactionDate", "必填", "2026-06-13", "yyyy-MM-dd"],
            ["PaymentType", "必填", "現金或有效 ID", "必須對應既有付款方式"],
            ["Price", "必填", "22800", "0 以上整數，不含逗號與貨幣符號"],
            ["Sales", "選填", "陳小明", "最多 100 字；後續建議改用帳號 ID"],
            ["Memo", "選填", "備註內容", "最多 500 字"],
        ],
        [1900, 1100, 2500, 3860],
        8.0,
    )
    add_body(doc, "欄位名稱大小寫應固定。若允許中文欄名，必須在範本中定義唯一映射，不接受模糊比對。空白列忽略；公式儲存格只讀取計算後的值，不執行外部連結或巨集。")

    add_heading(doc, "6.6.3 驗證成功回應", 3)
    add_code_block(
        doc,
        """
{
  "success": true,
  "data": {
    "importToken": "8d66a11b-2d9c-4a0e-9fa1-3ebf314d93aa",
    "fileName": "customers.xlsx",
    "totalRows": 120,
    "validRows": 116,
    "invalidRows": 4,
    "duplicateRows": 2,
    "canCommit": false,
    "expiresAt": "2026-06-13T15:30:00+08:00",
    "errors": [
      {
        "row": 8,
        "field": "Phone",
        "code": "INVALID_PHONE",
        "message": "電話格式不正確",
        "value": "abc"
      }
    ]
  },
  "message": "檔案驗證完成",
  "errorCode": null,
  "traceId": "00-..."
}
""",
    )
    add_body(doc, "`errors` 建議最多回傳前 200 筆，另提供可下載的完整錯誤報告；若存在 invalidRows，`canCommit` 必須為 false。")

    add_heading(doc, "6.6.4 確認寫入", 3)
    add_table(
        doc,
        ["項目", "內容"],
        [
            ["Method / Route", "POST /api/CustomerApi/ImportCustomers/Commit"],
            ["Content-Type", "application/json"],
            ["權限", "Admin、User；duplicatePolicy=Update 僅 Admin"],
            ["必要條件", "importToken 有效、屬於目前使用者、尚未使用、驗證結果無錯誤"],
            ["交易", "整批使用單一資料庫交易；任一筆失敗則全部回復，不得部分成功"],
            ["重複鍵", "建議以明確 CustomerId 或經確認的業務唯一鍵判斷，不得只以名稱判斷"],
        ],
        [2700, 6660],
    )
    add_code_block(
        doc,
        """
{
  "importToken": "8d66a11b-2d9c-4a0e-9fa1-3ebf314d93aa",
  "duplicatePolicy": "Reject"
}
""",
    )
    add_heading(doc, "確認寫入成功回應", 3)
    add_code_block(
        doc,
        """
{
  "success": true,
  "data": {
    "importId": "2c17dbaf-bcca-473e-992d-49e046dd7e31",
    "insertedRows": 116,
    "updatedRows": 0,
    "skippedRows": 0,
    "completedAt": "2026-06-13T15:08:20+08:00"
  },
  "message": "客戶資料匯入成功",
  "errorCode": null,
  "traceId": "00-..."
}
""",
    )

    add_heading(doc, "6.6.5 匯入錯誤與安全規則", 3)
    add_table(
        doc,
        ["HTTP", "錯誤碼", "情境"],
        [
            ["400", "IMPORT_FILE_REQUIRED", "未上傳檔案"],
            ["400", "IMPORT_FORMAT_INVALID", "副檔名、MIME、欄位或日期格式不合法"],
            ["400", "IMPORT_ROW_INVALID", "一筆以上資料驗證失敗"],
            ["400", "IMPORT_TOO_MANY_ROWS", "超過 5,000 筆"],
            ["403", "IMPORT_UPDATE_FORBIDDEN", "User 使用 Update 覆蓋模式"],
            ["409", "IMPORT_DUPLICATE_FOUND", "Reject 模式發現重複資料"],
            ["409", "IMPORT_TOKEN_USED", "Token 已使用"],
            ["410", "IMPORT_TOKEN_EXPIRED", "Token 已過期"],
            ["413", "IMPORT_FILE_TOO_LARGE", "檔案超過 5 MB"],
            ["500", "IMPORT_FAILED", "交易失敗；不得回傳資料庫例外內容"],
        ],
        [900, 3100, 5360],
        8.3,
    )
    add_bullets(
        doc,
        [
            "上傳檔案應存放於不可直接公開存取的位置，完成或逾期後刪除。",
            "必須檢查副檔名、MIME type、檔案簽章與壓縮炸彈風險，拒絕巨集、外部連結與可執行內容。",
            "匯入過程不得以試算表公式作為可信值；CSV 下載錯誤報告時需防範公式注入。",
            "稽核 Log 記錄 importId、操作者、檔名、檔案雜湊、筆數、策略與結果，不記錄完整客戶資料。",
            "正式寫入前再次確認基礎資料與重複狀態，避免驗證後資料已變動。",
        ],
    )

    add_heading(doc, "7. 客戶資料字典與驗證", 1)
    add_table(
        doc,
        ["欄位", "API 型別", "必要性", "格式/規則", "勘誤"],
        [
            ["PkCustomerId", "Guid?", "更新必填", "新增省略；更新為有效 Guid", "前端不得只送 Id"],
            ["Name", "string", "必填", "建議 1-200 字", ""],
            ["BusinessType", "int", "必填", "有效產業類型 ID", "原文件寫 String"],
            ["County", "string", "必填", "縣市代碼", "不是縣市顯示名稱"],
            ["Township", "string", "必填", "鄉鎮代碼，且屬於 County", "統一拼字，不用 TownShip"],
            ["Address", "string", "必填", "建議最多 300 字", ""],
            ["Contactor", "string", "必填", "建議最多 100 字", ""],
            ["Phone", "string", "必填", "允許市話/手機/分機；建議最多 30 字", ""],
            ["TransactionDate", "DateOnly", "必填", "yyyy-MM-dd，Asia/Taipei", "原文件 DateTime 範例需修正"],
            ["PaymentType", "int", "必填", "有效付款方式 ID", "畫面可複選但後端單一 int，待決議"],
            ["Price", "int", "必填", "非負整數；幣別 TWD", "顯示可有千分位，API 不含逗號"],
            ["Sales", "string", "待定", "建議改為業務帳號 ID 或限制長度", ""],
            ["Memo", "string", "選填", "最多 500 字", "畫面已標示 500 字"],
        ],
        [1500, 1100, 1100, 3350, 2310],
        7.8,
    )

    add_heading(doc, "8. 基礎資料", 1)
    add_body(doc, "CommonService 已提供縣市、鄉鎮、產業類型與付款方式查詢，但目前專案沒有公開 Controller Route。以下 Route 是建議契約，狀態為「待實作」，不得當作目前可呼叫 API。")
    add_table(
        doc,
        ["狀態", "建議 Method / Route", "回傳"],
        [
            ["待實作", "GET /api/CommonApi/Counties", "countyId、name"],
            ["待實作", "GET /api/CommonApi/Townships?countyId={id}", "townshipId、name"],
            ["待實作", "GET /api/CommonApi/BusinessTypes", "businessTypeId、name"],
            ["待實作", "GET /api/CommonApi/PaymentTypes", "paymentTypeId、name"],
        ],
        [1500, 4600, 3260],
    )

    add_heading(doc, "9. 畫面狀態與互動規格", 1)
    add_table(
        doc,
        ["畫面/狀態", "必要行為", "驗收重點"],
        [
            ["共通 Loading", "顯示載入指示；避免重複送出", "按鈕 disabled，完成後恢復"],
            ["清單 Empty", "顯示查無資料，不顯示錯誤", "totalCount=0 時版面正常"],
            ["API Error", "顯示一般訊息與可重試操作", "不得顯示 SQL/stack trace"],
            ["401", "先嘗試刷新 Token，失敗導向登入", "清除失效 Token"],
            ["403", "顯示權限不足", "不得只依賴隱藏按鈕"],
            ["登入失敗", "欄位附近或表單上方顯示訊息", "不揭露帳號是否存在"],
            ["刪除確認", "顯示客戶名稱並要求確認", "成功後刷新當前頁；空頁時回上一頁"],
            ["Popup 驗證", "欄位下顯示錯誤並聚焦第一個錯誤", "保留已輸入內容"],
            ["未儲存關閉", "資料變更後關閉需確認", "唯讀模式不提示"],
            ["窄螢幕", "表格可水平捲動；Popup 改單欄", "至少支援 375px 寬度或明定只支援桌面"],
        ],
        [1900, 4020, 3440],
        8.3,
    )

    add_heading(doc, "10. 資安與非功能需求", 1)
    add_bullets(
        doc,
        [
            "密碼不得以固定 key/IV 的可逆加密作為最終保存方式；應使用適合密碼的不可逆雜湊及唯一 salt。",
            "JWT key、連線字串及其他秘密不得寫入原始碼或一般文件，應由安全設定來源注入。",
            "API 必須驗證輸入型別、長度、範圍、列舉值及角色；錯誤回應不得包含 ex.Message。",
            "前端將 API 資料寫入 HTML 前必須編碼，避免儲存型 XSS；不得把未信任資料直接拼入 innerHTML。",
            "Token 的有效期限、Refresh Token 旋轉、登出撤銷、停用帳號與同時登入政策必須明定。",
            "所有新增、更新、刪除及帳號管理操作應留下稽核紀錄：操作者、時間、目標、結果，不記錄密碼或完整 Token。",
            "日期以 Asia/Taipei 業務時區解讀，API 日期格式固定；資料庫時間策略需另行統一。",
            "清單 API 必須限制 pageSize、搜尋長度與排序白名單，避免過度查詢。",
        ],
    )

    add_heading(doc, "11. 驗收條件", 1)
    add_table(
        doc,
        ["編號", "情境", "預期結果"],
        [
            ["AC-01", "正確帳密登入", "取得有效 Token 並導向客戶清單"],
            ["AC-02", "錯誤帳密登入", "回傳安全錯誤；不揭露帳號是否存在"],
            ["AC-03", "Viewer 開啟客戶明細", "欄位唯讀，無儲存與刪除操作"],
            ["AC-04", "User 新增/更新客戶", "驗證通過後成功，清單顯示最新資料"],
            ["AC-05", "User 呼叫刪除 API", "回 403，資料不變"],
            ["AC-06", "Admin 刪除客戶", "資料確實刪除或標記刪除，後續清單不可見"],
            ["AC-07", "非法 Township/County 組合", "回 400 VALIDATION_ERROR"],
            ["AC-08", "pageSize 超過上限", "回 400 或套用上限，行為固定且有文件"],
            ["AC-09", "Token 過期且 Refresh 有效", "取得新 Token，原操作可安全重試一次"],
            ["AC-10", "Token 與 Refresh 均無效", "導向登入並清除 Token"],
            ["AC-11", "輸入含 HTML/Script", "畫面以文字顯示，不執行 Script"],
            ["AC-12", "伺服器發生例外", "回一般錯誤與 traceId，不洩漏內部細節"],
            ["AC-13", "上傳合法匯入檔驗證", "回傳 importToken、筆數摘要，且資料庫不變"],
            ["AC-14", "匯入檔有錯誤資料", "回傳列號、欄位、錯誤碼；不得確認寫入"],
            ["AC-15", "使用有效 Token 確認匯入", "整批交易成功並回傳 importId 與寫入筆數"],
            ["AC-16", "User 嘗試 Update 覆蓋模式", "回 403，資料不變"],
            ["AC-17", "重複使用或使用過期 importToken", "回 409 或 410，資料不變"],
        ],
        [1100, 3500, 4760],
        8.5,
    )

    add_heading(doc, "12. 待修正與待決議清單", 1)
    add_table(
        doc,
        ["優先級", "項目", "狀態"],
        [
            ["P0", "登入頁 /Login + Password 與 Controller /SignIn + Pwd 不一致", "待修正"],
            ["P0", "客戶前端 /List、/Detail、/Save、/Delete 與 Controller 新 Route 不一致", "待修正"],
            ["P0", "Customer Save 前端送 Id、DTO 接 PkCustomerId", "待修正"],
            ["P0", "DeleteCustomer 未實際刪除", "待修正"],
            ["P0", "Program.cs 缺少完整 MVC/Auth/DI/middleware 設定", "待確認/修正"],
            ["P0", "密碼以固定 key/IV 可逆加密保存", "待資安修正"],
            ["P1", "PaymentType 畫面多選、DTO 為單一 int", "待產品決議"],
            ["P1", "基礎資料 API 尚無公開 Route", "待實作"],
            ["P1", "Account API 後端角色限制不足", "待修正"],
            ["P1", "權限管理畫面的搜尋、角色篩選、分頁、上次登入、刪除沒有完整 API", "待規格/實作"],
            ["P1", "新增使用者 Popup 無密碼或邀請設定流程", "待產品決議"],
            ["P1", "客戶 Township 關聯查詢可能使用錯誤 join", "待修正"],
            ["P1", "客戶匯入 Validate/Commit API 與錯誤報告", "契約已補，待實作"],
            ["P2", "手機/平板支援範圍", "待產品決議"],
        ],
        [1200, 5700, 2460],
        8.5,
    )
    add_callout(
        doc,
        "文件完成條件",
        "待 P0 項目完成後，應以實際 OpenAPI/Swagger 輸出重新核對 Route、Schema、Status Code 與範例，並將本章的「待修正」更新為已完成版本。",
        CAUTION_FILL,
    )


def main():
    doc = Document(SOURCE)
    configure_styles(doc)
    improve_existing_heading_structure(doc)
    add_revision_content(doc)

    doc.core_properties.title = "Yolk CRM 系統文件－補充修訂版"
    doc.core_properties.subject = "前端畫面、API 契約、權限、驗證與驗收補充"
    doc.core_properties.comments = "保留原始文件內容，新增規格補充與勘誤章節。"
    doc.core_properties.last_modified_by = "OpenAI Codex"
    doc.save(OUTPUT)
    print(OUTPUT)


if __name__ == "__main__":
    main()
