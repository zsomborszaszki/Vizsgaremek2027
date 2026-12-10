using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Text;
using TeamPerformance.Core.Interfaces;
using TeamPerformance.Core.Models;

namespace TeamPerformance.Core.Services
{
    internal class LoginService
    {
        public enum LoginResult
        {
            Success,
            InvalidInput,
            InvalidCredentials,
            EmailNotVerified
        }

        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;

        public LoginService(IUserRepository userRepository, IPasswordHasher passwordHasher)
        { 
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
        }
        
        public LoginResult Login(MySqlConnection connection , string email, string password)
        {
            if(string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                return LoginResult.InvalidInput;
            }

            User? user = _userRepository.GetUserByEmail(connection,email);

            if(user == null || !_passwordHasher.VerifyPasswordHash(password, user.PasswordHash))
            {
                return LoginResult.InvalidCredentials;
            }

            if(!user.IsEmailVerified)
            {
                return LoginResult.EmailNotVerified;
            }

            return LoginResult.Success;
        }

    }
}
