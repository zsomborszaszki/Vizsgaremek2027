using System;
using System.Collections.Generic;
using System.Text;
using TeamPerformance.Core.Interfaces;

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
        
        public LoginResult Login(string email, string password)
        {
            if(string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                return LoginResult.InvalidInput;
            }
        }

    }
}
