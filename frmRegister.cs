using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient; // SQL Server er jonno updated namespace
using System.Security.Cryptography; // SHA256 hashing-er jonno namespace

namespace Login_and_Register
{
    public partial class frmRegister : Form
    {
        public frmRegister()
        {
            InitializeComponent();
        }

        // Apnar `<24-59162-3>_LoginDB` database er shathe connection string
        SqlConnection con = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=<24-59162-3>_LoginDB;Integrated Security=True;");

        // Password Hash korar jonno ekti helper method
        private string ComputeSha256Hash(string rawData)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                // ComputeHash - returns byte array
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));

                // Convert byte array to a string
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            // 1. Check if ANY field is empty (shobkoiti field check kora hocche)
            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                string.IsNullOrWhiteSpace(txtConPassword.Text) ||
                string.IsNullOrWhiteSpace(textBox_fullname.Text) ||
                string.IsNullOrWhiteSpace(textBox_Email.Text))
            {
                MessageBox.Show("All fields are required and cannot be empty.", "Register Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 2. Check if passwords match
            if (txtPassword.Text == txtConPassword.Text)
            {
                try
                {
                    con.Open();

                    // 3. Check if username already exists in Users table
                    string checkUserQuery = "SELECT COUNT(*) FROM Users WHERE Username = @Username";
                    using (SqlCommand checkCmd = new SqlCommand(checkUserQuery, con))
                    {
                        checkCmd.Parameters.AddWithValue("@Username", txtUsername.Text);
                        int userCount = (int)checkCmd.ExecuteScalar();

                        if (userCount > 0)
                        {
                            MessageBox.Show("This username already exists. Please choose a different one.", "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtUsername.Focus();
                            return;
                        }
                    }

                    // 4. Password-ti ke SHA256 Hash-e convert kora hochche
                    string hashedPassword = ComputeSha256Hash(txtPassword.Text);

                    // 5. Insert new user into Users table including FullName, Email, and current Timestamp (CreatedAt)
                    string registerQuery = "INSERT INTO Users (Username, PasswordHash, Email, FullName, CreatedAt) VALUES (@Username, @PasswordHash, @Email, @FullName, GETDATE())";

                    using (SqlCommand cmd = new SqlCommand(registerQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@Username", txtUsername.Text);
                        cmd.Parameters.AddWithValue("@PasswordHash", hashedPassword);
                        cmd.Parameters.AddWithValue("@Email", textBox_Email.Text);
                        cmd.Parameters.AddWithValue("@FullName", textBox_fullname.Text);

                        cmd.ExecuteNonQuery();
                    }

                    // Clear fields after success
                    txtUsername.Text = "";
                    txtPassword.Text = "";
                    txtConPassword.Text = "";
                    textBox_fullname.Text = "";
                    textBox_Email.Text = "";
                    txtUsername.Focus();

                    MessageBox.Show("Your Account has been Successfully Created with Hashed Password", "Registration Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error during registration: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    // Ensure the connection is always closed safely
                    if (con.State == ConnectionState.Open)
                    {
                        con.Close();
                    }
                }
            }
            else
            {
                MessageBox.Show("Passwords do not match, Please Re-enter", "Register Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Text = "";
                txtConPassword.Text = "";
                txtPassword.Focus();
            }
        }

        private void checkbxShowPas_CheckedChanged(object sender, EventArgs e)
        {
            if (checkbxShowPas.Checked)
            {
                txtPassword.PasswordChar = '\0';
                txtConPassword.PasswordChar = '\0';
            }
            else
            {
                txtPassword.PasswordChar = '•';
                txtConPassword.PasswordChar = '•';
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtUsername.Text = "";
            txtPassword.Text = "";
            txtConPassword.Text = "";
            textBox_fullname.Text = "";
            textBox_Email.Text = "";
            txtUsername.Focus();
        }

        private void clickLogin_Click(object sender, EventArgs e)
        {
            new frmLogin().Show();
            this.Hide();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Goodbye");
            Application.Exit();
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }

        private void frmRegister_Load(object sender, EventArgs e)
        {

        }

        private void textBox_Email_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox_fullname_TextChanged(object sender, EventArgs e)
        {

        }
    }
}