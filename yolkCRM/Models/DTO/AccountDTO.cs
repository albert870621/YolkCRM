using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace yolkCRM.Models.DTO
{
    public class AccountDTO
    {
        [DisplayName("名稱")]
        public string Name { get; set; }
        [DisplayName("Email")]
        public string Email { get; set; }
        [DisplayName("角色")]
        public string Role { get; set; }
        [DisplayName("是否啟用")]
        public bool IsActive { get; set; }
    }
}
