using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using TeamPerformance.Core.Interfaces;
using TeamPerformance.Core.Services;
using TeamPerformance.Infrastructure.Database;
using TeamPerformance.Infrastructure.Repositories;

namespace TeamPerformance.WinForms
{
    public partial class EmailVerificationForm : Form
    {
        static IEmailSender emailSender = new SmtpEmailSender();
        static IUserRepository userRepository = new UserRepository();
        static EmailVerificationService emailVerificationService = new EmailVerificationService(userRepository, emailSender);
        static DatabaseConnection databaseConnection = new DatabaseConnection();
        
        public EmailVerificationForm()
        {
            InitializeComponent();
        }

        private async Task EmailVerificationForm_Load(object sender, EventArgs e)
        {
            LoginForm foAblak = (LoginForm)this.Owner;
            string kapottEmail = foAblak.emailVerification;
            bool elkuldottEmail=await emailVerificationService.SendVerificationEmail(databaseConnection.DataBaseConnection(),kapottEmail);

        }

        private void EmailResendBtn_Click(object sender, EventArgs e)
        {
            LoginForm foAblak = (LoginForm)this.Owner;
            string kapottEmail = foAblak.emailVerification;
            bool elkuldottEmail = emailVerificationService.SendVerificationEmail(databaseConnection.DataBaseConnection(), kapottEmail).Result;
        }
    }
}
