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

        }

    }
}
