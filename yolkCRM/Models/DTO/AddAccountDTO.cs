using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace yolkCRM.Models.DTO
{
    public class AddAccountDTO
    {
        
        public string Name { get; set; }
        public string Email { get; set; }
        public string Pwd { get; set; }
        public string Role { get; set; }
        public bool IsActive { get; set; }
    }
}
