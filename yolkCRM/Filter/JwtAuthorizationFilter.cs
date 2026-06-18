using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System;
using yolkCRM.Helper;
using yolkCRM.Models.DTO;
using System.Linq;

namespace yolkCRM.Filter
{
    public class JwtAuthorizationFilter : IAuthorizationFilter
    {

        private readonly JwtHelper jwtService;

        public JwtAuthorizationFilter(JwtHelper jwtService)
        {
            this.jwtService = jwtService;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();

            if (token != null)
            {
                var principal = jwtService.ValidateToken(token);

                if (principal == null)
                {
                    //驗證 Access Token 失敗，使用 Refresh Token 刷新 Token
                    var refreshToken = context.HttpContext.Request.Headers["RefreshToken"].FirstOrDefault();
                    if (!string.IsNullOrEmpty(refreshToken))
                    {
                        var refreshPrincipal = jwtService.ValidateRefreshToken(refreshToken);
                        if (refreshPrincipal != null)
                        {
                            var userId = refreshPrincipal.FindFirst(ClaimTypes.NameIdentifier).Value;
                            var username = refreshPrincipal.FindFirst(ClaimTypes.Name).Value;
                            var role = refreshPrincipal.FindFirst(ClaimTypes.Role).Value;
                            var user = new UserDTO()
                            {
                                Username = username,
                                UserId = Guid.Parse(userId),
                                Role = role
                            };
                            var newAccessToken = jwtService.GenerateJwtToken(user);
                            var newRefresh = jwtService.GenerateRefreshToken(user);
                            context.HttpContext.Response.Headers.Add("NewAccessToken", newAccessToken);
                            context.HttpContext.Response.Headers.Add("RefreshToken", newRefresh);
                            // 把 Claims 設置到 HttpContext 中，以便其他地方可以
                            context.HttpContext.User = principal;
                            return;
                        }
                    }


                }
                else
                {
                    context.HttpContext.User = principal;
                    return;
                }

                // 把 Claims 設置到 HttpContext 中，以便其他地方可以
                //context.HttpContext.User = principal;
            }
            else
            {
                context.Result = new UnauthorizedResult();
                return;
            }
        }
    }


}
