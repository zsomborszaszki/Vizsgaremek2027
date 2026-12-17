namespace TeamPerformance.WinForms
{
    partial class RegisterForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            LabelTitle = new Label();
            NavBtn2 = new Button();
            AboutBtn = new Button();
            LoginBtn = new Button();
            RegisterBtn = new Button();
            FormContainer = new Panel();
            ProfilePictureBtn = new Button();
            PhoneNumberTextBox = new TextBox();
            label7 = new Label();
            FirstNameTextBox = new TextBox();
            label6 = new Label();
            LastNameTextBox = new TextBox();
            label5 = new Label();
            SubmitBtn = new Button();
            PasswordTextBox = new TextBox();
            EmailTextBox = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            ProfilePictureFileDialog = new OpenFileDialog();
            FormContainer.SuspendLayout();
            SuspendLayout();
            // 
            // LabelTitle
            // 
            LabelTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            LabelTitle.Font = new Font("Segoe UI", 16F);
            LabelTitle.Location = new Point(300, 9);
            LabelTitle.Name = "LabelTitle";
            LabelTitle.Size = new Size(188, 119);
            LabelTitle.TabIndex = 10;
            LabelTitle.Text = "TeamPerformance";
            LabelTitle.TextAlign = ContentAlignment.TopCenter;
            // 
            // NavBtn2
            // 
            NavBtn2.Location = new Point(128, 12);
            NavBtn2.Name = "NavBtn2";
            NavBtn2.Size = new Size(75, 23);
            NavBtn2.TabIndex = 9;
            NavBtn2.Text = "NavBtn";
            NavBtn2.UseVisualStyleBackColor = true;
            // 
            // AboutBtn
            // 
            AboutBtn.Location = new Point(32, 12);
            AboutBtn.Name = "AboutBtn";
            AboutBtn.Size = new Size(75, 23);
            AboutBtn.TabIndex = 8;
            AboutBtn.Text = "About Us";
            AboutBtn.UseVisualStyleBackColor = true;
            // 
            // LoginBtn
            // 
            LoginBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            LoginBtn.Location = new Point(609, 12);
            LoginBtn.Name = "LoginBtn";
            LoginBtn.Size = new Size(75, 23);
            LoginBtn.TabIndex = 7;
            LoginBtn.Text = "Login";
            LoginBtn.UseVisualStyleBackColor = true;
            LoginBtn.Click += LoginBtn_Click;
            // 
            // RegisterBtn
            // 
            RegisterBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            RegisterBtn.Location = new Point(707, 12);
            RegisterBtn.Name = "RegisterBtn";
            RegisterBtn.Size = new Size(75, 23);
            RegisterBtn.TabIndex = 6;
            RegisterBtn.Text = "Register";
            RegisterBtn.UseVisualStyleBackColor = true;
            // 
            // FormContainer
            // 
            FormContainer.BorderStyle = BorderStyle.FixedSingle;
            FormContainer.Controls.Add(ProfilePictureBtn);
            FormContainer.Controls.Add(PhoneNumberTextBox);
            FormContainer.Controls.Add(label7);
            FormContainer.Controls.Add(FirstNameTextBox);
            FormContainer.Controls.Add(label6);
            FormContainer.Controls.Add(LastNameTextBox);
            FormContainer.Controls.Add(label5);
            FormContainer.Controls.Add(SubmitBtn);
            FormContainer.Controls.Add(PasswordTextBox);
            FormContainer.Controls.Add(EmailTextBox);
            FormContainer.Controls.Add(label3);
            FormContainer.Controls.Add(label2);
            FormContainer.Controls.Add(label1);
            FormContainer.Location = new Point(128, 87);
            FormContainer.Name = "FormContainer";
            FormContainer.Size = new Size(271, 390);
            FormContainer.TabIndex = 11;
            // 
            // ProfilePictureBtn
            // 
            ProfilePictureBtn.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            ProfilePictureBtn.Font = new Font("Segoe UI", 9F);
            ProfilePictureBtn.Location = new Point(133, 329);
            ProfilePictureBtn.Name = "ProfilePictureBtn";
            ProfilePictureBtn.Size = new Size(122, 39);
            ProfilePictureBtn.TabIndex = 14;
            ProfilePictureBtn.Text = "Profilkép hozzáadás";
            ProfilePictureBtn.UseVisualStyleBackColor = true;
            ProfilePictureBtn.Click += ProfilePictureBtn_Click;
            // 
            // PhoneNumberTextBox
            // 
            PhoneNumberTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            PhoneNumberTextBox.Font = new Font("Segoe UI", 9F);
            PhoneNumberTextBox.Location = new Point(9, 288);
            PhoneNumberTextBox.Name = "PhoneNumberTextBox";
            PhoneNumberTextBox.Size = new Size(246, 23);
            PhoneNumberTextBox.TabIndex = 13;
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F);
            label7.Location = new Point(9, 255);
            label7.Name = "label7";
            label7.Size = new Size(72, 15);
            label7.TabIndex = 12;
            label7.Text = "Telefonszám";
            // 
            // FirstNameTextBox
            // 
            FirstNameTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            FirstNameTextBox.Font = new Font("Segoe UI", 9F);
            FirstNameTextBox.Location = new Point(149, 141);
            FirstNameTextBox.Name = "FirstNameTextBox";
            FirstNameTextBox.Size = new Size(106, 23);
            FirstNameTextBox.TabIndex = 11;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F);
            label6.Location = new Point(149, 110);
            label6.Name = "label6";
            label6.Size = new Size(63, 15);
            label6.TabIndex = 10;
            label6.Text = "Keresztnév";
            // 
            // LastNameTextBox
            // 
            LastNameTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            LastNameTextBox.Font = new Font("Segoe UI", 9F);
            LastNameTextBox.Location = new Point(9, 141);
            LastNameTextBox.Name = "LastNameTextBox";
            LastNameTextBox.Size = new Size(94, 23);
            LastNameTextBox.TabIndex = 9;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F);
            label5.Location = new Point(9, 110);
            label5.Name = "label5";
            label5.Size = new Size(65, 15);
            label5.TabIndex = 8;
            label5.Text = "Vezetéknév";
            // 
            // SubmitBtn
            // 
            SubmitBtn.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            SubmitBtn.Font = new Font("Segoe UI", 9F);
            SubmitBtn.Location = new Point(9, 329);
            SubmitBtn.Name = "SubmitBtn";
            SubmitBtn.Size = new Size(94, 39);
            SubmitBtn.TabIndex = 7;
            SubmitBtn.Text = "Register";
            SubmitBtn.UseVisualStyleBackColor = true;
            SubmitBtn.Click += SubmitBtn_Click;
            // 
            // PasswordTextBox
            // 
            PasswordTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            PasswordTextBox.Font = new Font("Segoe UI", 9F);
            PasswordTextBox.Location = new Point(9, 207);
            PasswordTextBox.Name = "PasswordTextBox";
            PasswordTextBox.Size = new Size(246, 23);
            PasswordTextBox.TabIndex = 4;
            // 
            // EmailTextBox
            // 
            EmailTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            EmailTextBox.Font = new Font("Segoe UI", 9F);
            EmailTextBox.Location = new Point(9, 73);
            EmailTextBox.Name = "EmailTextBox";
            EmailTextBox.Size = new Size(246, 23);
            EmailTextBox.TabIndex = 3;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F);
            label3.Location = new Point(9, 176);
            label3.Name = "label3";
            label3.Size = new Size(57, 15);
            label3.TabIndex = 2;
            label3.Text = "Password";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F);
            label2.Location = new Point(9, 42);
            label2.Name = "label2";
            label2.Size = new Size(36, 15);
            label2.TabIndex = 1;
            label2.Text = "Email";
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F);
            label1.Location = new Point(96, 12);
            label1.Name = "label1";
            label1.Size = new Size(82, 28);
            label1.TabIndex = 0;
            label1.Text = "Register";
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(798, 514);
            Controls.Add(FormContainer);
            Controls.Add(LabelTitle);
            Controls.Add(NavBtn2);
            Controls.Add(AboutBtn);
            Controls.Add(LoginBtn);
            Controls.Add(RegisterBtn);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimumSize = new Size(814, 553);
            Name = "RegisterForm";
            Text = "RegisterForm";
            WindowState = FormWindowState.Maximized;
            FormContainer.ResumeLayout(false);
            FormContainer.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label LabelTitle;
        private Button NavBtn2;
        private Button AboutBtn;
        private Button LoginBtn;
        private Button RegisterBtn;
        private Panel FormContainer;
        private Button SubmitBtn;
        private TextBox PasswordTextBox;
        private TextBox EmailTextBox;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox FirstNameTextBox;
        private Label label6;
        private TextBox LastNameTextBox;
        private Label label5;
        private TextBox PhoneNumberTextBox;
        private Label label7;
        private OpenFileDialog openFileDialog1;
        private OpenFileDialog ProfilePictureFileDialog;
        private Button ProfilePictureBtn;
    }
}