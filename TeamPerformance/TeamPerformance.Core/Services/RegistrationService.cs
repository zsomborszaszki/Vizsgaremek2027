using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.JavaScript;
using System.Text;
using MySql.Data.MySqlClient;
using TeamPerformance.Core.Interfaces;
using TeamPerformance.Core.Models;
using TeamPerformance.Core.Validators;

namespace TeamPerformance.Core.Services
{
    internal class RegistrationService
    {
        public enum RegistrationResult
        {
            Success,
            InvalidInput,
            EmailAlreadyExists,
            DatabaseError
        }
        
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly UserValidator _userValidator;

        public RegistrationService(IUserRepository userRepository, IPasswordHasher passwordHasher, UserValidator userValidator)
        { 
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _userValidator = userValidator;
        }


        public RegistrationResult Register(MySqlConnection connection, string firstname, string lastname, string email, string password, string phonenumber)
        {
            if(!_userValidator.IsValidEmail(email) || !_userValidator.IsValidPassword(password) || !_userValidator.IsValidName(firstname,lastname) || !_userValidator.IsValidPhoneNumber(phonenumber))
            {
                return RegistrationResult.InvalidInput;
            }

            if(_userRepository.EmailExists(connection,email))
            {
                return RegistrationResult.EmailAlreadyExists;
            }
            
            User newUser = new User(firstname, lastname, email, password, phonenumber, DateOnly.FromDateTime(DateTime.Now));

            _userRepository.CreateUser(connection,newUser);
            
            return RegistrationResult.Success;
        }
    }
}
