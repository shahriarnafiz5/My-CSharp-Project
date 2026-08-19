using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Login_and_Register
{
    public partial class Users : Form
    {
        // Apnar server ebong database name diye connection string toiri kora holo
        string connectionString = @"Data Source=(localdb)\MSSQLLocalDB; Initial Catalog=<24-59162-3>_LoginDB; Integrated Security=True;";

        public Users()
        {
            InitializeComponent();
        }

        private void Users_Load(object sender, EventArgs e)
        {
            LoadUserData();
        }

        private void LoadUserData()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    // PasswordHash baade baki shob column select kora hocche
                    string query = "SELECT UserID, Username, Email, FullName, CreatedAt FROM Users";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);

                            // DataGridView-te data show korano
                            dataGridView1.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Event handler
        }
    }
}