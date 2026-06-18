namespace yolkCRM.Models.DTO
{
    public class CustomerDTO
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;           // 店家名稱
        public string BusinessType { get; set; } = string.Empty;   // 產業類型
        public string Address { get; set; } = string.Empty;        // 地址
        public string Contactor { get; set; } = string.Empty;      // 聯絡人
        public string Phone { get; set; } = string.Empty;          // 電話
        public DateOnly TransactionDate { get; set; }              // 建檔時間
    }
    public class CustomerDetail
    {
        public Guid? PkCustomerId { get; set; }
        public string Name { get; set; } = string.Empty;           // 1. 店家名稱
        public int BusinessType { get; set; }                      // 2. 產業類型
        public string County { get; set; } = string.Empty;         // 3. 縣市
        public string Township { get; set; } = string.Empty;       // 4. 鄉鎮市區
        public string Address { get; set; } = string.Empty;        // 5. 地址
        public string Contactor { get; set; } = string.Empty;      // 6. 聯絡人
        public string Phone { get; set; } = string.Empty;          // 7. 電話
        public DateOnly TransactionDate { get; set; }              // 8. 進件日期
        public int PaymentType { get; set; }                       // 9. 付款方式
        public int Price { get; set; }                             // 10. 價格
        public string Sales { get; set; } = string.Empty;          // 11. 業務
        public string Memo { get; set; } = string.Empty;           // 12. 備註
    }
}
