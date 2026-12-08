using System;
using System.Collections.Generic;
using System.Text;

namespace TeamPerformance.Core.Models
{
    public class User
    {
        private int id;
        private string firstName;
        private string lastName;
        private string email;
        private bool isEmailVerified = false;
        private string passwordHash;
        private string phoneNumber;
        private DateOnly createdAt;

        public int Id {  get { return id; } set { id = value; } }
        public string FirstName { get { return firstName; } set { firstName = value; } }
        public string LastName { get { return lastName; } set { lastName = value; } }
        public string Email { get { return email; } set { email = value; } }
        public bool IsEmailVerified { get { return isEmailVerified; } set { isEmailVerified = value; } }
        public string PasswordHash { get { return passwordHash; } set { passwordHash = value; } }
        public string PhoneNumber { get { return phoneNumber; } set { phoneNumber = value; } }
        public DateOnly CreatedAt { get { return createdAt; } set { createdAt = value; } }
            
        public User(int id, string firstName, string lastName, string email, bool isEmailVerified, string passwordHash, string phoneNumber, DateOnly createdAt) 
        {
            this.id = id;
            this.firstName = firstName;
            this.lastName = lastName;
            this.email = email;
            this.isEmailVerified = isEmailVerified;
            this.passwordHash = passwordHash;
            this.phoneNumber = phoneNumber;
            this.createdAt = createdAt;
        }

    }
}
