using System;
using System.Collections.Generic;
using System.Text;
using System.Security.Cryptography;

namespace TeamPerformance.Infrastructure.Security
{
    public class PasswordHasher
    {
        public static string HashPassword(string Password)
        {
            byte[] RandomDataSalt = RandomNumberGenerator.GetBytes(16);
            byte[] Hash = Rfc2898DeriveBytes.Pbkdf2(Password, RandomDataSalt, 60000, HashAlgorithmName.SHA256, 32);
            return Encoding.UTF8.GetString(Hash);
        }
    }
}
