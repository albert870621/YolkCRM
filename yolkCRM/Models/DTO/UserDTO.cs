using System;

namespace yolkCRM.Models.DTO
{
    public class UserDTO
    {
        public string Username { get; set; }
        public string Name { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
        public Guid UserId { get; set; }
    }
}
