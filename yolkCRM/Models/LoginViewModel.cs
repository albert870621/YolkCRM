using System.ComponentModel.DataAnnotations;

namespace yolkCRM.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "請輸入用戶名稱")]
        [Display(Name = "用戶名稱")]
        public string Username { get; set; }

        [Required(ErrorMessage = "請輸入您的密碼")]
        [DataType(DataType.Password)]
        [Display(Name = "密碼")]
        public string Pwd { get; set; }
    }
}
