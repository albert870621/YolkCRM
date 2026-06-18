namespace yolkCRM.Models.DTO
{
    public class JwtTokenDTO
    {
        public string Token { get; set; }
        public string RefreshToken { get; set; }

        public string Status { get; set; }
    }
}
