using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using TeamPerformance.Core.Interfaces;
using TeamPerformance.Infrastructure.Database;
using TeamPerformance.Infrastructure.Repositories;
using TeamPerformance.Infrastructure.Security;

namespace TeamPerformance.WinForms
{
    public partial class RegisterForm : Form
    {
        static IUserRepository userRepository = new UserRepository();
        static DatabaseConnection databaseConnection = new DatabaseConnection();
        static IPasswordHasher passwordHasher = new PasswordHasher();
        public RegisterForm()
        {
            InitializeComponent();
            this.Resize += (s, e) => Positioning();
            Positioning();
        }

        private void Positioning()
        {
            LabelTitle.Left = (this.ClientSize.Width - LabelTitle.Width) / 2;
            FormContainer.Left = (this.ClientSize.Width / 3) - (FormContainer.Width / 2);
        }

        private void LoginBtn_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.TopLevel = false;
            loginForm.FormBorderStyle = FormBorderStyle.None;
            loginForm.Dock = DockStyle.Fill;
            this.Controls.Clear();
            this.Controls.Add(loginForm);
            loginForm.Show();
        }



        private void ProfilePictureBtn_Click(object sender, EventArgs e)
        {
            ProfilePictureFileDialog.Filter = "Képfájlok (*.jpg; *.jpeg; *.png)|*.jpg;*.jpeg;*.png";
            ProfilePictureFileDialog.Title = "Válassz profilképet!";

            if (ProfilePictureFileDialog.ShowDialog() == DialogResult.OK)
            {
                string imagePath = ProfilePictureFileDialog.FileName;
            }
        }

        private void SubmitBtn_Click(object sender, EventArgs e)
        {
            MySqlConnection connection = databaseConnection.DataBaseConnection();
            userRepository.CreateUser(connection,new Core.Models.User(FirstNameTextBox.Text,LastNameTextBox.Text,EmailTextBox.Text, passwordHasher.HashPassword(PasswordTextBox.Text),PhoneNumberTextBox.Text, DateOnly.FromDateTime(DateTime.Now)));
        }
    }
}
