using System.Collections.Generic;
using System.Threading.Tasks;
using yolkCRM.Models.DTO;
using yolkCRM.Models.POCO;

namespace yolkCRM.IService
{
    public interface IAccountService
    {
        List<AccountDTO> GetAllAccounts();
        List<AccountDTO> GetAccounts(string email);
        bool Login(LoginDTO login);
        string UpdateAccount(AddAccountDTO AccountList);
        string AddAccount(AddAccountDTO AccountList);
        UserDTO CheckUserRole(LoginDTO loggin);
         Task<bool> ValidateUser(LoginDTO loggin);
    }
}
