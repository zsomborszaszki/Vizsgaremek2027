using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Text;
using TeamPerformance.Core.Models;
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
        public static User GetUserByEmail(MySqlConnection DataBaseConnection, string Email)
        {
            using (var cmd = new MySqlCommand())
            {
                cmd.Connection = DataBaseConnection;
                cmd.CommandText = @"SELECT * FROM user WHERE email=@email";
                cmd.Parameters.AddWithValue("email", Email);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int Id = reader.GetInt32("id");
                        string FirstName = reader.GetString("firstname");
                        string LastName = reader.GetString("lastname");
                        string EmailAddress = reader.GetString("email");
                        bool IsEmailVerified = reader.GetBoolean("is_email_verified");
                        string PasswordHash = reader.GetString("password_hash");
                        string PhoneNumber = reader.GetString("telephone_number");
                        DateOnly CreatedAt = DateOnly.FromDateTime(reader.GetDateTime("created_at"));
                        User user = new User(Id, FirstName, LastName, EmailAddress, IsEmailVerified, PasswordHash, PhoneNumber, CreatedAt);
                        return user;
                    }
                    else
                    {
                        return null;
                    }
                }
            }
        }
        public static bool EmailExists(MySqlConnection DataBaseConnection, string Email)
        {
            using (var cmd = new MySqlCommand())
            {
                cmd.Connection = DataBaseConnection;
                cmd.CommandText = @"SELECT COUNT(*) FROM user WHERE email=@email";
                cmd.Parameters.AddWithValue("email", Email);
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
        }
        public static void VerifyEmail(MySqlConnection DataBaseConnection, User user)
        {
            using (MySqlConnection conn = )
            {

            }
            if ()
            {

            }
            try
            {
                using (var cmd = new MySqlCommand())
                {
                    cmd.Connection = DataBaseConnection;
                    cmd.CommandText = @"UPDATE user SET is_email_verified=@is_email_verified WHERE email=@email";
                    cmd.Parameters.AddWithValue("is_email_verified", user.IsEmailVerified);
                    cmd.Parameters.AddWithValue("email", user.Email);
                    int RowsAffected = cmd.ExecuteNonQuery();
                    if (RowsAffected == 0)
                    {
                        Console.WriteLine("A felhasználó e-mail címének ellenőrzése nem frissült!");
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
