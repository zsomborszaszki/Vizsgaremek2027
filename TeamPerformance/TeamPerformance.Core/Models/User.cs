using System;
using System.Collections.Generic;
using System.Text;

namespace TeamPerformance.Core.Models
{
    public class User
    {
        private int id;
        private string firstname;
        private string lastname;
        private string email;
        private bool isEmailVerified = false;
        private string passwordHash;
        private string phoneNumber;
        private DateOnly createdAt;
        private string emailVerificationToken;
        private DateOnly emailVerificationExpiresAt;

        public int Id {  get { return id; } set { id = value; } }
        public string Firstname { get { return firstname; } set { firstname = value; } }
        public string Lastname { get { return lastname; } set { lastname = value; } }
        public string Email { get { return email; } set { email = value; } }
        public bool IsEmailVerified { get { return isEmailVerified; } set { isEmailVerified = value; } }
        public string PasswordHash { get { return passwordHash; } set { passwordHash = value; } }
        public string PhoneNumber { get { return phoneNumber; } set { phoneNumber = value; } }
        public DateOnly CreatedAt { get { return createdAt; } set { createdAt = value; } }
        public string EmailVerificationToken { get { return emailVerificationToken; } set { emailVerificationToken = value; } }
        public DateOnly EmailVerificationExpiresAt { get { return emailVerificationExpiresAt; } set { emailVerificationExpiresAt = value; } }
        
        public User(string firstname, string lastname, string email, string passwordHash, string phoneNumber, DateOnly createdAt) 
        {   
            this.firstname = firstname;
            this.lastname = lastname;
            this.email = email;
            this.passwordHash = passwordHash;
            this.phoneNumber = phoneNumber;
            this.createdAt = createdAt;
        }

    }
}
