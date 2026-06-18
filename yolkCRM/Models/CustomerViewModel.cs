using System.ComponentModel.DataAnnotations;

namespace yolkCRM.Models
{
    public class CustomerViewModel
    {
        [Display(Name = "客戶編號")]
        public string Id { get; set; } = "";

        [Display(Name = "客戶姓名")]
        public string Name { get; set; } = "";

        [Display(Name = "聯絡電話")]
        public string Phone { get; set; } = "";

        [Display(Name = "電子郵件")]
        public string Email { get; set; } = "";

        // 可以擴充到 10 個以上...
        [Display(Name = "公司名稱")]
        public string Company { get; set; } = "";
    }
}
