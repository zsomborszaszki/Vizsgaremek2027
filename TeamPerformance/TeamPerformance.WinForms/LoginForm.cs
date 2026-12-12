using System.Reflection.Emit;

namespace TeamPerformance.WinForms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            this.Resize += (s, e) => Positioning();
            Positioning();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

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
    }
}
