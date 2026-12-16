using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using TeamPerformance.Core.Interfaces;
using TeamPerformance.Core.Models;
using TeamPerformance.Infrastructure.Security;


namespace TeamPerformance.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        public void CreateUser(MySqlConnection DataBaseConnection, User user)
        {
            
            
            try
            {
                using (DataBaseConnection)
                {
                    DataBaseConnection.Open();
                    using (var cmd = new MySqlCommand())
                    {
                        cmd.Connection = DataBaseConnection;
                        cmd.CommandText = @"INSERT INTO user(firstname,lastname,email,
                                                        is_email_verified,password_hash,
                                                        telephone_number,created_at) 

                                                    VALUES(@firstname,@lastname,@email,
                                                                    @is_email_verified,@password_hash,
                                                                    @telephone_number,@created_at)";
                        cmd.Parameters.AddWithValue("firstname", user.Firstname);
                        cmd.Parameters.AddWithValue("lastname", user.Lastname);
                        cmd.Parameters.AddWithValue("email", user.Email);
                        cmd.Parameters.AddWithValue("is_email_verified", false);
                        cmd.Parameters.AddWithValue("password_hash", user.PasswordHash);
                        cmd.Parameters.AddWithValue("telephone_number", user.PhoneNumber);
                        cmd.Parameters.AddWithValue("created_at", user.CreatedAt.ToString("yyyy-MM-dd"));
                        int RowsAffected = cmd.ExecuteNonQuery();
                        if (RowsAffected == 0)
                        {
                            Console.WriteLine("A user létrehozása nem ment végbe!");
                        }
                        cmd.Parameters.Clear();
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }

        }
        public User GetUserByEmail(MySqlConnection DataBaseConnection, string Email)
        {
            using (DataBaseConnection)
            {
                DataBaseConnection.Open();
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
                            DateTime.TryParse(reader.GetMySqlDateTime("created_at").ToString(),CultureInfo.InvariantCulture, out DateTime dateTime);
                            DateOnly CreatedAt = DateOnly.FromDateTime(dateTime);
                            User user = new User(FirstName, LastName, EmailAddress, PasswordHash, PhoneNumber, CreatedAt);
                            if (IsEmailVerified)
                            {
                                user.IsEmailVerified = true;
                            }
                            return user;
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
            }
        }
        public bool EmailExists(MySqlConnection DataBaseConnection, string Email)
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
        public void VerifyEmail(MySqlConnection DataBaseConnection, string email)
        {
            try
            {
                using (var cmd = new MySqlCommand())
                {
                    cmd.Connection = DataBaseConnection;
                    cmd.CommandText = @"UPDATE user SET is_email_verified=@is_email_verified WHERE email=@email";
                    cmd.Parameters.AddWithValue("is_email_verified", true);
                    cmd.Parameters.AddWithValue("email", email);
                    int RowsAffected = cmd.ExecuteNonQuery();
                    if (RowsAffected == 0)
                    {
                        Console.WriteLine("A felhasználó e-mail címének ellenőrzése nem frissült!");
                    }
                    Console.WriteLine("A felhasználó e-mail címének ellenőrzése sikerült!");
                    cmd.Parameters.Clear();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void UpdatePassword(MySqlConnection DataBaseConnection, string NewPassword,string UserEmail)
        {
            PasswordHasher passwordHasher = new PasswordHasher();
            string NewPasswordHash = passwordHasher.HashPassword(NewPassword);
            try
            {
                using (MySqlCommand cmd = new MySqlCommand())
                {
                    cmd.Connection = DataBaseConnection;
                    cmd.CommandText = "UPDATE user SET password_hash=@password_hash WHERE email=@email";
                    cmd.Parameters.AddWithValue("password_hash", NewPasswordHash);
                    cmd.Parameters.AddWithValue("email", UserEmail);
                    int RowsAffected = cmd.ExecuteNonQuery();
                    if (RowsAffected == 0)
                    {
                        Console.WriteLine("A felhasználó jelszava nem frissült!");
                    }
                    cmd.Parameters.Clear();

                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        public void SendToken(MySqlConnection connection, string email, string token, DateTime expiration)
        {
            try
            {
                using (var cmd = new MySqlCommand())
                {
                    cmd.Connection = connection;
                    connection.Open();
                    cmd.CommandText =
                        "UPDATE user SET email_verification_token=@token, email_verification_expires_at=@expiration  WHERE email=@email";
                    cmd.Parameters.AddWithValue("@token", token);
                    cmd.Parameters.AddWithValue("@expiration", expiration);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.ExecuteNonQuery();
                }
                Console.WriteLine("Sikeres token frissítés.");
            }
            catch
            {
                Console.WriteLine("Adatbázis hiba.");
            }
        }

        public string GetTokenByEmail(MySqlConnection connection, string email)
        {
            if (connection.State != System.Data.ConnectionState.Open)
            {
                connection.Open();
                using (var cmd = new MySqlCommand())
                {
                    cmd.Connection = connection;
                    cmd.CommandText = @"SELECT email_verification_token FROM user WHERE email=@email";
                    cmd.Parameters.AddWithValue("email", email);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string token = reader.GetString("email_verification_token");
                            
                            return token;
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
            }
            return null;
        }
        
        public DateOnly? GetExpirationByEmail(MySqlConnection connection, string email)
        {
            if (connection.State != System.Data.ConnectionState.Open)
                
                connection.Open(); 
            using (var cmd = new MySqlCommand())
            {
                    cmd.Connection = connection;
                    cmd.CommandText = @"SELECT email_verification_expires_at FROM user WHERE email=@email";
                    cmd.Parameters.AddWithValue("@email", email);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            DateOnly expiration = DateOnly.FromDateTime(reader.GetDateTime(0));
                            
                            return expiration;
                        }
                        else
                        {
                            return null;
                        }
                    } }
            
            return null;
        }
    }
}
