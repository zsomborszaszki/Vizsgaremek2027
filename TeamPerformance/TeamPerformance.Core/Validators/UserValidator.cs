using System;
using System.Collections.Generic;
using System.Text;

namespace TeamPerformance.Core.Validators
{
    public class UserValidator
    {
        public bool IsValidEmail(string email)
        {
            return !string.IsNullOrWhiteSpace(email) && email.Contains("@")
                && email.Contains('.');
        }

        public bool IsValidPassword(string password)
         {
            return !string.IsNullOrWhiteSpace(password) && password.Length >= 8 && password.Any(char.IsDigit);
         }

        public bool IsValidName(string firstname,  string lastname)
        {
            return !string.IsNullOrWhiteSpace(firstname) && !string.IsNullOrWhiteSpace(lastname);
        }

        public bool IsValidPhoneNumber(string phoneNumber)
        {
            return phoneNumber.All(char.IsDigit) && phoneNumber.Length == 11;
        }

        
    }
}
