namespace TeamPerformance.WinForms
{
    partial class LoginForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            RegisterBtn = new Button();
            LoginBtn = new Button();
            AboutBtn = new Button();
            NavBtn2 = new Button();
            LabelTitle = new Label();
            FormContainer = new Panel();
            button1 = new Button();
            SubmitBtn = new Button();
            checkBox1 = new CheckBox();
            label4 = new Label();
            PasswordTextBox = new TextBox();
            EmailTextBox = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            FormContainer.SuspendLayout();
            SuspendLayout();
            // 
            // RegisterBtn
            // 
            RegisterBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            RegisterBtn.Location = new Point(729, 12);
            RegisterBtn.Name = "RegisterBtn";
            RegisterBtn.Size = new Size(59, 25);
            RegisterBtn.TabIndex = 1;
            RegisterBtn.Text = "Register";
            RegisterBtn.UseVisualStyleBackColor = true;
            RegisterBtn.Click += RegisterBtn_Click;
            // 
            // LoginBtn
            // 
            LoginBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            LoginBtn.Location = new Point(643, 12);
            LoginBtn.Name = "LoginBtn";
            LoginBtn.Size = new Size(47, 25);
            LoginBtn.TabIndex = 2;
            LoginBtn.Text = "Login";
            LoginBtn.UseVisualStyleBackColor = true;
            // 
            // AboutBtn
            // 
            AboutBtn.Location = new Point(33, 12);
            AboutBtn.Name = "AboutBtn";
            AboutBtn.Size = new Size(66, 25);
            AboutBtn.TabIndex = 3;
            AboutBtn.Text = "About Us";
            AboutBtn.UseVisualStyleBackColor = true;
            // 
            // NavBtn2
            // 
            NavBtn2.Location = new Point(129, 12);
            NavBtn2.Name = "NavBtn2";
            NavBtn2.Size = new Size(56, 25);
            NavBtn2.TabIndex = 4;
            NavBtn2.Text = "NavBtn";
            NavBtn2.UseVisualStyleBackColor = true;
            // 
            // LabelTitle
            // 
            LabelTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            LabelTitle.Font = new Font("Segoe UI", 16F);
            LabelTitle.Location = new Point(301, 9);
            LabelTitle.Name = "LabelTitle";
            LabelTitle.Size = new Size(188, 30);
            LabelTitle.TabIndex = 5;
            LabelTitle.Text = "TeamPerformance";
            LabelTitle.TextAlign = ContentAlignment.TopCenter;
            // 
            // FormContainer
            // 
            FormContainer.BorderStyle = BorderStyle.FixedSingle;
            FormContainer.Controls.Add(button1);
            FormContainer.Controls.Add(SubmitBtn);
            FormContainer.Controls.Add(checkBox1);
            FormContainer.Controls.Add(label4);
            FormContainer.Controls.Add(PasswordTextBox);
            FormContainer.Controls.Add(EmailTextBox);
            FormContainer.Controls.Add(label3);
            FormContainer.Controls.Add(label2);
            FormContainer.Controls.Add(label1);
            FormContainer.Location = new Point(111, 101);
            FormContainer.Name = "FormContainer";
            FormContainer.Size = new Size(215, 343);
            FormContainer.TabIndex = 6;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 9F);
            button1.Location = new Point(9, 245);
            button1.Name = "button1";
            button1.Size = new Size(99, 28);
            button1.TabIndex = 8;
            button1.Text = "Elfelejtett jelszó";
            button1.UseVisualStyleBackColor = true;
            // 
            // SubmitBtn
            // 
            SubmitBtn.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            SubmitBtn.Font = new Font("Segoe UI", 9F);
            SubmitBtn.Location = new Point(9, 294);
            SubmitBtn.Name = "SubmitBtn";
            SubmitBtn.Size = new Size(93, 31);
            SubmitBtn.TabIndex = 7;
            SubmitBtn.Text = "Login";
            SubmitBtn.UseVisualStyleBackColor = true;
            SubmitBtn.Click += SubmitBtn_Click;
            // 
            // checkBox1
            // 
            checkBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            checkBox1.AutoSize = true;
            checkBox1.Font = new Font("Segoe UI", 9F);
            checkBox1.Location = new Point(105, 212);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(15, 14);
            checkBox1.TabIndex = 6;
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F);
            label4.Location = new Point(9, 212);
            label4.Name = "label4";
            label4.Size = new Size(85, 15);
            label4.TabIndex = 5;
            label4.Text = "Remember Me";
            // 
            // PasswordTextBox
            // 
            PasswordTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            PasswordTextBox.Font = new Font("Segoe UI", 9F);
            PasswordTextBox.Location = new Point(9, 174);
            PasswordTextBox.Name = "PasswordTextBox";
            PasswordTextBox.Size = new Size(180, 23);
            PasswordTextBox.TabIndex = 4;
            // 
            // EmailTextBox
            // 
            EmailTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            EmailTextBox.Font = new Font("Segoe UI", 9F);
            EmailTextBox.Location = new Point(9, 109);
            EmailTextBox.Name = "EmailTextBox";
            EmailTextBox.Size = new Size(180, 23);
            EmailTextBox.TabIndex = 3;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F);
            label3.Location = new Point(9, 146);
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
            label2.Location = new Point(9, 78);
            label2.Name = "label2";
            label2.Size = new Size(36, 15);
            label2.TabIndex = 1;
            label2.Text = "Email";
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F);
            label1.Location = new Point(64, 21);
            label1.Name = "label1";
            label1.Size = new Size(73, 32);
            label1.TabIndex = 0;
            label1.Text = "Login";
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(824, 495);
            Controls.Add(FormContainer);
            Controls.Add(LabelTitle);
            Controls.Add(NavBtn2);
            Controls.Add(AboutBtn);
            Controls.Add(LoginBtn);
            Controls.Add(RegisterBtn);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimumSize = new Size(840, 534);
            Name = "LoginForm";
            Text = "Form1";
            WindowState = FormWindowState.Maximized;
            Load += LoginForm_Load;
            FormContainer.ResumeLayout(false);
            FormContainer.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button RegisterBtn;
        private Button LoginBtn;
        private Button AboutBtn;
        private Button NavBtn2;
        private Label LabelTitle;
        private Panel FormContainer;
        private Label label1;
        private Label label3;
        private Label label2;
        private CheckBox checkBox1;
        private Label label4;
        private TextBox PasswordTextBox;
        private TextBox EmailTextBox;
        private Button SubmitBtn;
        private Button button1;
    }
}
