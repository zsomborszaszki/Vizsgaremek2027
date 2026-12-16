using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Text;
using TeamPerformance.Core.Models;

namespace TeamPerformance.Core.Interfaces
{
    public interface IUserRepository
    {
        User? GetUserByEmail(MySqlConnection connection, string email);
        void CreateUser(MySqlConnection connection, User user);
        bool EmailExists(MySqlConnection connection, string email);
        void UpdatePassword(MySqlConnection connection, string password, string UserEmail);
        void SendToken(MySqlConnection connection, string email, string token, DateTime expiration);
        string GetTokenByEmail(MySqlConnection connection, string email);
        DateOnly? GetExpirationByEmail(MySqlConnection connection, string email);
        void VerifyEmail(MySqlConnection connection, string email);
    }
}
