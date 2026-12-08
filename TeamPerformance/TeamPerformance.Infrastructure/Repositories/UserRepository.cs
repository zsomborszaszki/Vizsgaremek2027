using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Text;
using TeamPerformance.Infrastructure.Security;

namespace TeamPerformance.Infrastructure.Repositories
{
    public class UserRepository
    {
        public static void CreateUser(MySqlConnection DataBaseConnection, string FirstName, string LastName, string Email, string EmailVerificationToken,string Password, string TelephoneNumber, DateTime CreatedAt, string ProfilePicture)
        {
            CreatedAt = DateTime.Parse(DateTime.Now.ToString("yyyy-mm-dd:g"));
            string HashedPassword = PasswordHasher.HashPassword(Password);
            try
            {
                using (var cmd = new MySqlCommand())
                {
                    cmd.Connection = DataBaseConnection;
                    cmd.CommandText = @"INSERT INTO user(firstname,lastname,email,
                                                    is_email_verified,email_verification_token,password_hash,profile_pic,
                                                    telephone_number,created_at) 

                                                VALUES(@firstname,@lastname,@email,
                                                                @is_email_verified,@email_verification_token,@password_hash,@profile_pic,
                                                                @telephone_number,@created_at)";
                    cmd.Parameters.AddWithValue("firstname", FirstName);
                    cmd.Parameters.AddWithValue("lastname", LastName);
                    cmd.Parameters.AddWithValue("email", Email);
                    cmd.Parameters.AddWithValue("is_email_verified", false);
                    cmd.Parameters.AddWithValue("email_verification_token", EmailVerificationToken);
                    cmd.Parameters.AddWithValue("password_hash", HashedPassword);
                    cmd.Parameters.AddWithValue("profile_pic", ProfilePicture);
                    cmd.Parameters.AddWithValue("telephone_number", TelephoneNumber);
                    cmd.Parameters.AddWithValue("created_at", CreatedAt);
                    int RowsAffected = cmd.ExecuteNonQuery();
                    if (RowsAffected == 0)
                    {
                        Console.WriteLine("A user létrehozása nem ment végbe!");
                    }
                    cmd.Parameters.Clear();
                }
            }
            catch (Exception)
            {

                throw;
            }

        }
        
    }
}
