
namespace Login_and_Register
{
    partial class frmRegister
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
            label2 = new Label();
            txtUsername = new TextBox();
            Password = new Label();
            txtPassword = new TextBox();
            label4 = new Label();
            txtConPassword = new TextBox();
            checkbxShowPas = new CheckBox();
            btnRegister = new Button();
            btnClear = new Button();
            label3 = new Label();
            clickLogin = new Label();
            btnClose = new Label();
            label1 = new Label();
            textBox_Email = new TextBox();
            label_email = new Label();
            label_fullname = new Label();
            textBox_fullname = new TextBox();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(32, 114);
            label2.Name = "label2";
            label2.Size = new Size(89, 23);
            label2.TabIndex = 1;
            label2.Text = "Username";
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.FromArgb(230, 231, 233);
            txtUsername.BorderStyle = BorderStyle.None;
            txtUsername.Location = new Point(35, 143);
            txtUsername.Multiline = true;
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(216, 28);
            txtUsername.TabIndex = 2;
            txtUsername.TextChanged += txtUsername_TextChanged;
            // 
            // Password
            // 
            Password.AutoSize = true;
            Password.Location = new Point(32, 187);
            Password.Name = "Password";
            Password.Size = new Size(84, 23);
            Password.TabIndex = 1;
            Password.Text = "Password";
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.FromArgb(230, 231, 233);
            txtPassword.BorderStyle = BorderStyle.None;
            txtPassword.Location = new Point(35, 216);
            txtPassword.Multiline = true;
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '•';
            txtPassword.Size = new Size(216, 28);
            txtPassword.TabIndex = 2;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(32, 260);
            label4.Name = "label4";
            label4.Size = new Size(155, 23);
            label4.TabIndex = 1;
            label4.Text = "Confirm Password";
            // 
            // txtConPassword
            // 
            txtConPassword.BackColor = Color.FromArgb(230, 231, 233);
            txtConPassword.BorderStyle = BorderStyle.None;
            txtConPassword.Location = new Point(35, 289);
            txtConPassword.Multiline = true;
            txtConPassword.Name = "txtConPassword";
            txtConPassword.PasswordChar = '•';
            txtConPassword.Size = new Size(216, 28);
            txtConPassword.TabIndex = 2;
            // 
            // checkbxShowPas
            // 
            checkbxShowPas.AutoSize = true;
            checkbxShowPas.Cursor = Cursors.Hand;
            checkbxShowPas.FlatStyle = FlatStyle.Flat;
            checkbxShowPas.Location = new Point(105, 472);
            checkbxShowPas.Name = "checkbxShowPas";
            checkbxShowPas.Size = new Size(151, 27);
            checkbxShowPas.TabIndex = 3;
            checkbxShowPas.Text = "Show Password";
            checkbxShowPas.UseVisualStyleBackColor = true;
            checkbxShowPas.CheckedChanged += checkbxShowPas_CheckedChanged;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.FromArgb(117, 86, 174);
            btnRegister.Cursor = Cursors.Hand;
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.ForeColor = Color.White;
            btnRegister.Location = new Point(40, 521);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(216, 35);
            btnRegister.TabIndex = 4;
            btnRegister.Text = "REGISTER";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.White;
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.ForeColor = Color.FromArgb(117, 86, 179);
            btnClear.Location = new Point(40, 573);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(216, 35);
            btnClear.TabIndex = 4;
            btnClear.Text = "CLEAR";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(45, 611);
            label3.Name = "label3";
            label3.Size = new Size(211, 23);
            label3.TabIndex = 5;
            label3.Text = "Already Have an Account";
            label3.Click += label3_Click;
            // 
            // clickLogin
            // 
            clickLogin.AutoSize = true;
            clickLogin.Cursor = Cursors.Hand;
            clickLogin.Font = new Font("Nirmala UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            clickLogin.ForeColor = Color.FromArgb(117, 89, 179);
            clickLogin.Location = new Point(75, 634);
            clickLogin.Name = "clickLogin";
            clickLogin.Size = new Size(126, 23);
            clickLogin.TabIndex = 5;
            clickLogin.Text = "Back to LOGIN";
            clickLogin.Click += clickLogin_Click;
            // 
            // btnClose
            // 
            btnClose.AutoSize = true;
            btnClose.Font = new Font("Nirmala UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClose.ForeColor = Color.Black;
            btnClose.Location = new Point(249, 7);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(35, 32);
            btnClose.TabIndex = 6;
            btnClose.Text = "✕";
            btnClose.Click += btnClose_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(116, 86, 174);
            label1.Location = new Point(28, 52);
            label1.Name = "label1";
            label1.Size = new Size(200, 46);
            label1.TabIndex = 7;
            label1.Text = "Get Started";
            // 
            // textBox_Email
            // 
            textBox_Email.BackColor = Color.FromArgb(230, 231, 233);
            textBox_Email.BorderStyle = BorderStyle.None;
            textBox_Email.Location = new Point(35, 355);
            textBox_Email.Multiline = true;
            textBox_Email.Name = "textBox_Email";
            textBox_Email.Size = new Size(216, 28);
            textBox_Email.TabIndex = 8;
            textBox_Email.TextChanged += textBox_Email_TextChanged;
            // 
            // label_email
            // 
            label_email.AutoSize = true;
            label_email.Location = new Point(35, 329);
            label_email.Name = "label_email";
            label_email.Size = new Size(54, 23);
            label_email.TabIndex = 9;
            label_email.Text = "Email";
            // 
            // label_fullname
            // 
            label_fullname.AutoSize = true;
            label_fullname.Location = new Point(35, 401);
            label_fullname.Name = "label_fullname";
            label_fullname.Size = new Size(83, 23);
            label_fullname.TabIndex = 10;
            label_fullname.Text = "Fullname";
            // 
            // textBox_fullname
            // 
            textBox_fullname.BackColor = Color.FromArgb(230, 231, 233);
            textBox_fullname.BorderStyle = BorderStyle.None;
            textBox_fullname.Location = new Point(35, 427);
            textBox_fullname.Multiline = true;
            textBox_fullname.Name = "textBox_fullname";
            textBox_fullname.Size = new Size(216, 28);
            textBox_fullname.TabIndex = 11;
            textBox_fullname.TextChanged += textBox_fullname_TextChanged;
            // 
            // frmRegister
            // 
            AutoScaleDimensions = new SizeF(10F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(285, 697);
            Controls.Add(textBox_fullname);
            Controls.Add(label_fullname);
            Controls.Add(label_email);
            Controls.Add(textBox_Email);
            Controls.Add(label1);
            Controls.Add(btnClose);
            Controls.Add(clickLogin);
            Controls.Add(label3);
            Controls.Add(btnClear);
            Controls.Add(btnRegister);
            Controls.Add(checkbxShowPas);
            Controls.Add(txtConPassword);
            Controls.Add(label4);
            Controls.Add(txtPassword);
            Controls.Add(Password);
            Controls.Add(txtUsername);
            Controls.Add(label2);
            Font = new Font("Nirmala UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ForeColor = Color.FromArgb(164, 165, 169);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4);
            Name = "frmRegister";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += frmRegister_Load;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label Password;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtConPassword;
        private System.Windows.Forms.CheckBox checkbxShowPas;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label clickLogin;
        private System.Windows.Forms.Label btnClose;
        private System.Windows.Forms.Label label1;
        private TextBox textBox_Email;
        private Label label_email;
        private Label label_fullname;
        private TextBox textBox_fullname;
    }
}
