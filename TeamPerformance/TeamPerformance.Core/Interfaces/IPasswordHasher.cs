using System;
using System.Collections.Generic;
using System.Text;

namespace TeamPerformance.Core.Interfaces
{
    internal interface IPasswordHasher
    {
        string HashPassword(string password);
        bool VerifyPasswordHash(string password, string passwordHash);
    }
}
