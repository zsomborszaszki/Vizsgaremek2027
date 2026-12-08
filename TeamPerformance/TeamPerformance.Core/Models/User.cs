using System;
using System.Collections.Generic;
using System.Text;

namespace TeamPerformance.Core.Models
{
    internal class User
    {
        private int id;
        private string firstName;
        private string lastName;
        private string email;
        private bool isEmailVerified = false;
        private string passwordHash;
        private string phoneNumber;
        private DateOnly createdAt;

        internal int Id {  get { return id; } set { id = value; } }
        internal string FirstName { get { return firstName; } set { firstName = value; } }
        internal string LastName { get { return lastName; } set { lastName = value; } }
        internal string Email { get { return email; } set { email = value; } }
        internal bool IsEmailVerified { get { return isEmailVerified; } set { isEmailVerified = value; } }
        internal string PasswordHash { get { return passwordHash; } set { passwordHash = value; } }
        internal string PhoneNumber { get { return phoneNumber; } set { phoneNumber = value; } }
        internal DateOnly CreatedAt { get { return createdAt; } set { createdAt = value; } }
            
        internal User(int id, string firstName, string lastName, string email, bool isEmailVerified, string passwordHash, string phoneNumber, DateOnly createdAt) 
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
