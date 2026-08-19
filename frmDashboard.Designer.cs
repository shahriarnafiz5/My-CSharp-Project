
namespace Login_and_Register
{
    partial class frmDashboard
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
            btnLogout = new Button();
            bmBrowser = new WebBrowser();
            visitWeb = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Nirmala UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(117, 89, 179);
            label1.Location = new Point(185, 9);
            label1.Name = "label1";
            label1.Size = new Size(483, 46);
            label1.TabIndex = 0;
            label1.Text = "Welcome to Bloggingmetrics";
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(117, 86, 174);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(422, 533);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(126, 35);
            btnLogout.TabIndex = 16;
            btnLogout.Text = "LOGOUT";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // bmBrowser
            // 
            bmBrowser.Location = new Point(12, 61);
            bmBrowser.MinimumSize = new Size(20, 20);
            bmBrowser.Name = "bmBrowser";
            bmBrowser.Size = new Size(776, 452);
            bmBrowser.TabIndex = 17;
         //   bmBrowser.DocumentCompleted += bmBrowser_DocumentCompleted;
            // 
            // visitWeb
            // 
            visitWeb.BackColor = Color.White;
            visitWeb.Cursor = Cursors.Hand;
            visitWeb.FlatStyle = FlatStyle.Flat;
            visitWeb.ForeColor = Color.FromArgb(117, 86, 179);
            visitWeb.Location = new Point(270, 533);
            visitWeb.Name = "visitWeb";
            visitWeb.Size = new Size(126, 35);
            visitWeb.TabIndex = 18;
            visitWeb.Text = "VISIT WEBSITE";
            visitWeb.UseVisualStyleBackColor = false;
            visitWeb.Click += visitWeb_Click;
            // 
            // frmDashboard
            // 
            AutoScaleDimensions = new SizeF(10F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(800, 580);
            Controls.Add(visitWeb);
            Controls.Add(bmBrowser);
            Controls.Add(btnLogout);
            Controls.Add(label1);
            Font = new Font("Nirmala UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4);
            Name = "frmDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmDashboard";
            Load += frmDashboard_Load;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.WebBrowser bmBrowser;
        private System.Windows.Forms.Button visitWeb;
    }
}