using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace yolkCRM.Models.DTO
{
    public class AddExchangeAccountDTO
    {
        
        public string Name { get; set; }
        public string Email { get; set; }
        public string Pwd { get; set; }
        public string Unit { get; set; }
        public bool Isenable { get; set; }
    }
}
