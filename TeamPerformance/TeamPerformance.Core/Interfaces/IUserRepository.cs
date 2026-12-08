using System;
using System.Collections.Generic;
using System.Text;
using TeamPerformance.Core.Models;

namespace TeamPerformance.Core.Interfaces
{
    internal interface IUserRepository
    {
        User GetUserByEmail(string email);
        void CreateUser(User user);
        bool EmailExists(string email);
        void UpdatePassword(string password, User user);
    }
}
