using MySql.Data.MySqlClient;
using System.Reflection.Emit;
using TeamPerformance.Core.Interfaces;
using TeamPerformance.Core.Services;
using TeamPerformance.Core.Validators;
using TeamPerformance.Infrastructure.Database;
using TeamPerformance.Infrastructure.Repositories;
using TeamPerformance.Infrastructure.Security;
using TeamPerformance.WinForms;

namespace TeamPerformance.WinForms
{
    public partial class LoginForm : Form
    {
        static DatabaseConnection databaseConnection= new DatabaseConnection();
        static IUserRepository userRepository = new UserRepository();
        static IPasswordHasher passwordHasher = new PasswordHasher();
        static UserValidator validator = new UserValidator();
        static LoginService loginService = new LoginService(userRepository, passwordHasher, validator);
        public LoginForm()
        {
            InitializeComponent();
            this.Resize += (s, e) => Positioning();
            Positioning();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            //userRepository.CreateUser(databaseConnection.dataBaseConnection(),new Core.Models.User("asd","asd2","pelda@pelda.com",passwordHasher.HashPassword("almafa1234"),"36202487741",DateOnly.FromDateTime(DateTime.Now)));
        }

        private void Positioning()
        {
            LabelTitle.Left = (this.ClientSize.Width - LabelTitle.Width) / 2;
            FormContainer.Left = (this.ClientSize.Width / 3) - (FormContainer.Width / 2);
        }

        private void RegisterBtn_Click(object sender, EventArgs e)
        {
            RegisterForm regForm = new RegisterForm();
            regForm.TopLevel = false;
            regForm.FormBorderStyle = FormBorderStyle.None;
            regForm.Dock = DockStyle.Fill;
            this.Controls.Clear();
            this.Controls.Add(regForm);
            regForm.Show();
        }
        private string email;
        private void SubmitBtn_Click(object sender, EventArgs e)
        {
            MySqlConnection connection = databaseConnection.DataBaseConnection();
            var loginResult = loginService.Login(connection, EmailTextBox.Text, PasswordTextBox.Text).ToString();
            if (loginResult== "EmailNotVerified")
            {
                email = EmailTextBox.Text;
                EmailVerificationForm emailVerificationForm = new EmailVerificationForm();
                emailVerificationForm.ShowDialog(this);
            }
            MessageBox.Show(loginResult);
        }
        internal string emailVerification
        {
            get { return email; }
        }
    }
}
