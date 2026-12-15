using System;
using System.Collections.Generic;
using System.Text;
using System.Security.Cryptography;
using Org.BouncyCastle.Security;
using TeamPerformance.Core.Interfaces;

namespace TeamPerformance.Infrastructure.Security
{
    public class PasswordHasher : IPasswordHasher
    {
        private static int iterations = 600000;
        private static int HashSize = 32;
        private static byte[] RandomDataSalt = DataSalt.GetRandomDataSalt;
        public string HashPassword(string Password)
        {
            
            
            byte[] Hash = Rfc2898DeriveBytes.Pbkdf2(Password, RandomDataSalt, iterations, HashAlgorithmName.SHA256, HashSize);
            return $"{Convert.ToBase64String(Hash)}";
        }
        public bool VerifyPasswordHash(string Password,string PasswordHash)
        {
            var Hash = PasswordHash;
            if (iterations < 1 || iterations > 2000000)
            {
                return false;
            }
            try
            {
                var ExpectedHash = Convert.FromBase64String(Hash);
                byte[] ActualHash = Rfc2898DeriveBytes.Pbkdf2(Password, RandomDataSalt, iterations, HashAlgorithmName.SHA256, HashSize);
                return CryptographicOperations.FixedTimeEquals(ActualHash, ExpectedHash);
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
