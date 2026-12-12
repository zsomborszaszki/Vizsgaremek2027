using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Text;
using TeamPerformance.Core.Interfaces;
using TeamPerformance.Core.Models;
using TeamPerformance.Core.Validators;

namespace TeamPerformance.Core.Services
{
    public class LoginService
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
        private readonly UserValidator _userValidator;

        public LoginService(IUserRepository userRepository, IPasswordHasher passwordHasher, UserValidator userValidator)
        { 
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _userValidator = userValidator;
        }
        
        public LoginResult Login(MySqlConnection connection , string email, string password)
        {
            if(!_userValidator.IsValidEmail(email) || !_userValidator.IsValidPassword(password))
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
