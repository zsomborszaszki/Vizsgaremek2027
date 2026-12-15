using System;
using System.Collections.Generic;
using System.Text;
using MySql.Data.MySqlClient;
using TeamPerformance.Core.Interfaces;

namespace TeamPerformance.Core.Services
{
    public class EmailVerificationService
    {

        private readonly IUserRepository _userRepository;
        private readonly IEmailSender _emailSender;
        
        public EmailVerificationService(IUserRepository userRepository, IEmailSender emailSender)
        {
            _userRepository = userRepository;
            _emailSender = emailSender;
        }
        
        public string GenerateVerificationToken()
        {
            var nums = new List<int>();
            var rnd = new Random();

            while (nums.Count != 6)
            {
                nums.Add(rnd.Next(0,10));
            }
            
            return string.Join("", nums);
        }

        public bool SendVerificationEmail(MySqlConnection connection, string email)
        {
            try
            {
                var subject = "Megerősítő email";
                var token = GenerateVerificationToken();
                var expirationTime = DateTime.Now.AddMinutes(15);

                _userRepository.SendToken(connection, email, token, expirationTime);
            
                _emailSender.SendEmail(email, subject, token);
                
                return true; 
            }
            catch
            {
                return false;
            }
            
        }

        public enum VerificationResults
        {
            Success,
            Failed
        }

        public VerificationResults VerifyEmail(MySqlConnection connection, string email, string token)
        {
            var dbToken = _userRepository.GetTokenByEmail(connection, email);

            if (dbToken == token)
            {
                return   VerificationResults.Success;
            }
            else
            {
                return VerificationResults.Failed;
            }
        }
    }
}
