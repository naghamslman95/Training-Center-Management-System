using System.Text.RegularExpressions;

namespace Training_Center_Management_System
{
    public class clsValidation
    {
        public static bool ValidateEmail(string EmailAddress)
        {
            string Email = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            if (Regex.IsMatch(EmailAddress, Email))
                return true;
            else
                return false;
        }
    }
}
