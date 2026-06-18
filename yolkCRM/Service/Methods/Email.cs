using System.Text.RegularExpressions;

namespace yolkCRM.Service.Methods
{
    public class Email
    {
        public static bool IsValidEmail(string email)
        {
            string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";

            Match match = Regex.Match(email, pattern);

            return match.Success;
        }
    }
}
