using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using yolkCRM.Helper;
using yolkCRM.IService;
using yolkCRM.Models.Context;
using yolkCRM.Models.DTO;
using yolkCRM.Models.POCO;
using yolkCRM.Service.Methods;

namespace yolkCRM.Service
{
    public class AccountService : IAccountService
    {
        private readonly YolkTPEContext _db;
        public AccountService(YolkTPEContext db)
        {
            _db = db;
        }
        public List<AccountDTO> GetAllAccounts()
        {
            var data = from a in _db.Accounts
                       join r in _db.Roles on a.FkRole equals r.PkRole
                       select new AccountDTO
                       {
                           Name = a.UserName,
                           Email = a.Email,
                           Role = r.Name,
                           IsActive = a.IsActive
                       };
            return data.ToList();
        }

        public List<AccountDTO> GetAccounts(string email)
        {
            var data = from a in _db.Accounts
                       join r in _db.Roles on a.FkRole equals r.PkRole
                       where a.Email == email
                       select new AccountDTO
                       {
                           Name = a.UserName,
                           Email = a.Email,
                           Role = r.Name,
                           IsActive = a.IsActive
                       };
            return data.ToList();
        }
        public string UpdateAccount(AddAccountDTO AccountList)
        {
            try
            {
                var EmailValid = Email.IsValidEmail(AccountList.Email);
                if (!EmailValid)
                {
                    return "Email格式錯誤!";
                }
                else
                {
                    var AccountData = _db.Accounts.Where(acc => acc.Email == AccountList.Email).FirstOrDefault();
                    if (AccountData == null) return "儲存成功!";
                    var role = _db.Roles.Where(a => a.Name == AccountList.Role).Select(a => a.PkRole).FirstOrDefault();
                    AccountData.Email = AccountList.Email;
                    AccountData.UserName = AccountList.Name;
                    AccountData.FkRole = role;
                    AccountData.IsActive = AccountList.IsActive;

                    if (AccountList.Pwd != "")
                    {
                        var key = "YKoelyk";
                        var Iv = "YIolvk";
                        var pwd = Encrypt.AESEncrypt(AccountList.Pwd, key, Iv);
                        AccountData.PW = pwd;
                    }

                    _db.Accounts.Update(AccountData);
                    _db.SaveChanges();
                    return "儲存成功!";
                }




            }
            catch (Exception ex)
            {
                return ex.Message;
            }

        }
        public string AddAccount(AddAccountDTO AccountList)
        {
            //try
            //{
            var EmailValid = Email.IsValidEmail(AccountList.Email);
            if (!EmailValid)
            {
                return "Email格式錯誤!";
            }
            else
            {
                var role = _db.Roles.Where(a => a.Name == AccountList.Role).Select(a => a.PkRole).FirstOrDefault();
                var key = "YKoelyk";
                var Iv = "YIolvk";
                var pw = Encrypt.AESEncrypt(AccountList.Pwd, key, Iv);
                var AccountCheck = _db.Accounts.Where(a => a.Email == AccountList.Email).FirstOrDefault();
                if (AccountCheck != null)
                {
                    return "此帳號已存在!";
                }
                else
                {
                    Account account = new Account
                    {
                        PkUserId = new Guid(),
                        Email = AccountList.Email,
                        UserName = AccountList.Name,
                        PW = pw,
                        FkRole = role,
                        IsActive = AccountList.IsActive
                    };
                    _db.Accounts.Add(account);
                    _db.SaveChanges();
                    return "新增成功!";
                }
            }

            //}
            //catch(Exception ex)
            //{
            //    return ex.Message;
            //}
        }
        public bool Login(LoginDTO login)
        {
            var key = "YKoelyk";
            var Iv = "YIolvk";
            var pwd = Encrypt.AESEncrypt(login.Pwd, key, Iv);
            var role = _db.Roles.Where(a => a.Name == "Admin").Select(a => a.PkRole).FirstOrDefault();
            var loginData = _db.Accounts.Where(o => o.Email.Equals(login.UserName) && o.PW.Equals(pwd) && o.FkRole.Equals(role)).FirstOrDefault();
            if (loginData != null)
                return true;
            return false;
        }
        public Task<bool> ValidateUser(LoginDTO loggin)
        {
            var key = "YKoelyk";
            var Iv = "YIolvk";
            try
            {
                var pwd = Encrypt.AESEncrypt(loggin.Pwd, key, Iv);
                var user = _db.Accounts.FirstOrDefault(o =>
                    o.Email == loggin.UserName &&
                    o.PW == pwd &&
                    o.IsActive);
                if (user != null)
                    return Task.FromResult(true);
            }
            catch (Exception)
            {
            }
            return Task.FromResult(false);
        }

        public UserDTO CheckUserRole(LoginDTO loggin)
        {
            var key = "YKoelyk";
            var Iv = "YIolvk";
            var pwd = Encrypt.AESEncrypt(loggin.Pwd, key, Iv);
            var user = (from acc in _db.Accounts
                        join r in _db.Roles on acc.FkRole equals r.PkRole
                        where acc.Email == loggin.UserName && acc.PW == pwd && acc.IsActive
                        select new UserDTO
                        {
                            Role = r.Name == "SysAdmin" ? "Admin" : r.Name,
                            UserId = acc.PkUserId,
                            Password = acc.PW,
                            Username = acc.Email,
                            Name = acc.UserName,
                        }).FirstOrDefault();
            return user;
        }



    }
}
