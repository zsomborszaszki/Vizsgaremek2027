namespace TeamPerformance.WinForms
{
    partial class EmailVerificationForm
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
            label1 = new Label();
            EmailCodeTextBox = new TextBox();
            EmailResendBtn = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(154, 23);
            label1.Name = "label1";
            label1.Size = new Size(113, 15);
            label1.TabIndex = 0;
            label1.Text = "Email Aktiváló ablak";
            // 
            // EmailCodeTextBox
            // 
            EmailCodeTextBox.Location = new Point(154, 56);
            EmailCodeTextBox.Name = "EmailCodeTextBox";
            EmailCodeTextBox.Size = new Size(113, 23);
            EmailCodeTextBox.TabIndex = 1;
            // 
            // EmailResendBtn
            // 
            EmailResendBtn.Location = new Point(154, 96);
            EmailResendBtn.Name = "EmailResendBtn";
            EmailResendBtn.Size = new Size(113, 23);
            EmailResendBtn.TabIndex = 2;
            EmailResendBtn.Text = "Email újraküldése";
            EmailResendBtn.UseVisualStyleBackColor = true;
            EmailResendBtn.Click += EmailResendBtn_Click;
            // 
            // EmailVerificationForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(461, 251);
            Controls.Add(EmailResendBtn);
            Controls.Add(EmailCodeTextBox);
            Controls.Add(label1);
            Name = "EmailVerificationForm";
            Text = "EmailVerificationForm";
            Load += EmailVerificationForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox EmailCodeTextBox;
        private Button EmailResendBtn;
    }
}