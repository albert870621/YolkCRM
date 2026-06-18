using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
//using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http;
using System.Security.Claims;
using yolkCRM.Filter;
using yolkCRM.Helper;
using yolkCRM.IService;
using yolkCRM.Models.DTO;
using yolkCRM.Models.POCO;

namespace yolkCRM.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    //[TypeFilter(typeof(JwtAuthorizationFilter))]
    public class AccountApiController :  ControllerBase
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IAccountService _accountService;
        private readonly JwtHelper _jwt;

        public AccountApiController(ILogger<HomeController> logger, IAccountService accountService, JwtHelper jwt)
        {
            _logger = logger;
            _accountService = accountService;
            _jwt = jwt;
        }

        [HttpGet, Route("GetAllAccount")]
        [Authorize(Roles = "Admin")]
        public List<AccountDTO> GetAllAccount()
        {
            return _accountService.GetAllAccounts();
        }

        [HttpGet, Route("GetAccount/{email}")]
        [Authorize(Roles = "Admin")]
        public List<AccountDTO> GetAccount(string email)
        {
            return _accountService.GetAccounts(email);
        }

        [HttpPost, Route("UpdateAccount")]
        [Authorize(Roles = "Admin")]
        public string UpdateAccount(AddAccountDTO AccountList)
        {
            return _accountService.UpdateAccount(AccountList);
        }
        [HttpPost, Route("AddAccount")]
        [Authorize(Roles = "Admin")]
        public string AddAccount(AddAccountDTO AccountList)
        {
            return _accountService.AddAccount(AccountList);
        }
        [HttpPost, Route("SignIn")]
        [AllowAnonymous]
        public IActionResult SignIn([FromBody]LoginDTO login)
        {
                var result = new JwtTokenDTO();
                if (ValidateUser(login))
                {
                    var user = _accountService.CheckUserRole(login);
                    if (user == null)
                        return Unauthorized(new { status = "帳號狀態無效，請聯絡管理員" });

                    result.Token = _jwt.GenerateJwtToken(user);
                    //result.RefreshToken = _jwt.GenerateRefreshToken(user);
                        return Ok(result);
                }
                else
                {
                    result.Status = "帳號或密碼錯誤!";
                return BadRequest(result);
                }
        }
        private bool ValidateUser(LoginDTO login)
        {
            if (_accountService.ValidateUser(login).Result)
                return true;
            return false;
        }

        [HttpPost("Refresh")]
        [AllowAnonymous]
        public IActionResult Refresh([FromBody] JwtTokenDTO model)
        {
            var principal = _jwt.ValidateToken(model.Token);
            var refresh_principal = _jwt.ValidateRefreshToken(model.RefreshToken);

            if (principal != null)
                return BadRequest(model);

            if (principal == null && refresh_principal != null)
            {
                var userId = refresh_principal.FindFirst(ClaimTypes.NameIdentifier).Value;
                var email = refresh_principal.FindFirst(ClaimTypes.Email).Value;
                var role = refresh_principal.FindFirst(ClaimTypes.Role).Value;
                var name = refresh_principal.FindFirst(ClaimTypes.Name).Value;
                var user = new UserDTO()
                {
                    Username = email,
                    UserId = Guid.Parse(userId),
                    Role = role,
                    Name = name
                };
                var result = new JwtTokenDTO
                {
                    Token = _jwt.GenerateJwtToken(user),
                    RefreshToken = _jwt.GenerateRefreshToken(user)
                };
                return Ok(result);
            }
            else
                return Unauthorized();
        }
    }
}

