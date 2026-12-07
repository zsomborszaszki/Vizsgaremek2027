using System;
using System.Collections.Generic;
using System.Text;
using System.Security.Cryptography;
using Org.BouncyCastle.Security;

namespace TeamPerformance.Infrastructure.Security
{
    public class PasswordHasher
    {
        private static int iterations = 600000;
        private static int RndDataSize = 16;
        private static int HashSize = 32;
        public static string HashPassword(string Password)
        {
            
            byte[] RandomDataSalt = RandomNumberGenerator.GetBytes(RndDataSize);
            byte[] Hash = Rfc2898DeriveBytes.Pbkdf2(Password, RandomDataSalt, iterations, HashAlgorithmName.SHA256, HashSize);
            return $"{iterations}.{Convert.ToBase64String(RandomDataSalt)}.{Convert.ToBase64String(Hash)}";
        }
        public static bool VerifyPasswordHash(string Password,string PasswordHash)
        {
            var SplitHash = PasswordHash.Split('.');
            if (SplitHash.Length != 3 || !int.TryParse(SplitHash[0],out int Iterations) || Iterations < 1 || Iterations > 2000000)
            {
                return false;
            }
            try
            {
                var RndDataSalt = Convert.FromBase64String(SplitHash[1]);
                var ExpectedHash = Convert.FromBase64String(SplitHash[2]);
                if (RndDataSalt.Length != RndDataSize)
                {
                    return false;
                }
                byte[] ActualHash = Rfc2898DeriveBytes.Pbkdf2(Password, RndDataSalt, Iterations, HashAlgorithmName.SHA256, HashSize);
                return CryptographicOperations.FixedTimeEquals(ActualHash, ExpectedHash);

            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
