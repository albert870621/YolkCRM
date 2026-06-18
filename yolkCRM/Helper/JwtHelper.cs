using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System;
using yolkCRM.Models.DTO;

namespace yolkCRM.Helper
{
    public class JwtHelper
    {
        private readonly IConfiguration Configuration;

        public JwtHelper(IConfiguration configuration)
        {
            this.Configuration = configuration;
        }
        public string GenerateJwtToken(UserDTO loggin)
        {
            //var key = Configuration.GetValue<string>("JWT:Key");
            //string base64Key = Convert.ToBase64String(Encoding.UTF8.GetBytes(key));
            //byte[] keyBytes = Convert.FromBase64String(base64Key);
            //var signingKey = new SymmetricSecurityKey(keyBytes);
            var key = Configuration.GetValue<string>("JWT:Key");
            var secretKey = Encoding.UTF8.GetBytes(key); // 密鑰，與驗證時使用的相同
            var signingKey = new SymmetricSecurityKey(secretKey);
            var expire = Configuration.GetValue<int>("JWT:Expire");

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, loggin.Name), // 添加需要的聲明，例如使用者名稱
                new Claim(ClaimTypes.Role, string.Join(",", loggin.Role)),
                new Claim(ClaimTypes.NameIdentifier, loggin.UserId.ToString()),
                new Claim(ClaimTypes.Email, loggin.Username)

            };
            var issue = Configuration.GetValue<string>("JWT:Issure");
            var tokenOptions = new JwtSecurityToken
                (
                    issuer: issue, // 發行者
                                   //audience: "your_audience", // 接收方
                    claims: claims,
                    expires: DateTime.Now.AddMinutes(expire), // Token 有效期限
                    signingCredentials: new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha512) // 使用 HmacSha512 
                );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(tokenOptions);

            return tokenString;
        }

        public ClaimsPrincipal ValidateToken(string token)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            //var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecretKey));

            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = false,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = Configuration.GetValue<string>("JWT:Issure"),
                //RequireExpirationTime = true,
                ClockSkew = TimeSpan.Zero,
                //ValidAudience = "your_audience",
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Configuration.GetValue<string>("JWT:Key")))
            };

            try
            {
                var principal = tokenHandler.ValidateToken(token, validationParameters, out var validatedToken);
                var aa = validatedToken;
                return principal;
            }
            catch (Exception)
            {
                // 驗證失败
                return null;
            }
        }

        public string GenerateRefreshToken(UserDTO loggin)
        {
            var key = Configuration.GetValue<string>("JWT:Key");
            var secretKey = Encoding.UTF8.GetBytes(key); // 密鑰，與驗證時使用的相同
            var signingKey = new SymmetricSecurityKey(secretKey);
            var expire = Configuration.GetValue<int>("JWT:Expire");
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, loggin.Name), // 添加需要的聲明，例如使用者名稱
                new Claim(ClaimTypes.Role, string.Join(",", loggin.Role)),
                new Claim(ClaimTypes.NameIdentifier, loggin.UserId.ToString()),
                new Claim(ClaimTypes.Email, loggin.Username)
            };
            var issue = Configuration.GetValue<string>("JWT:Issure");
            var tokenOptions = new JwtSecurityToken(
                issuer: issue, // 發行者
                               //audience: "your_audience", // 接收方
                claims: claims,
                expires: DateTime.Now.AddMinutes(expire + 10), // Refresh Token 有效期限，比Token多十分鐘緩衝
                signingCredentials: new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha512) // 使用 HmacSha512 
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(tokenOptions);

            return tokenString;
        }

        public ClaimsPrincipal ValidateRefreshToken(string refreshToken)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Configuration.GetValue<string>("JWT:Key")));

            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = false,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = Configuration.GetValue<string>("JWT:Issure"),
                //ValidAudience = "your_audience",
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Configuration.GetValue<string>("JWT:Key")))
            };

            try
            {
                var principal = tokenHandler.ValidateToken(refreshToken, validationParameters, out var validatedToken);
                return principal;
            }
            catch (Exception ex)
            {
                var ss = ex;
                // 驗證失败
                return null;
            }
        }
    }
}
