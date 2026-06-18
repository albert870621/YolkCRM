namespace yolkCRM.Models
{
    public class DynamicTableViewModel
    {
        public List<TableColumn> Columns { get; set; } = new();
        public List<Dictionary<string, string>> Rows { get; set; } = new();
        
        // 分頁
        public int CurrentPage { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalCount { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
        
        // 排序
        public string? SortField { get; set; }
        public string SortDirection { get; set; } = "asc";
        
        // 權限
        public string UserRole { get; set; } = "Viewer";
    }

    public class TableColumn
    {
        public string Header { get; set; }      // 顯示名稱
        public string Field { get; set; }       // 資料欄位 Key
        public bool Sortable { get; set; } = true;
    }

    // 權限定義
    public static class UserRoles
    {
        public const string Admin = "Admin";
        public const string User = "User";
        public const string Viewer = "Viewer";

        public static bool CanCreate(string role) => role is Admin or User;
        public static bool CanEdit(string role) => role is Admin or User;
        public static bool CanDelete(string role) => role == Admin;
        public static bool CanView(string role) => true;
    }
}
