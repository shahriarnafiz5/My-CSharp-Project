using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Login_and_Register
{
    public partial class frmDashboard : Form
    {
        // ১. ডিফল্ট কন্সট্রাকটর
        public frmDashboard()
        {
            InitializeComponent();
        }

        // ২. লগইন ফর্ম থেকে নাম রিসিভ করার কন্সট্রাকটর
        public frmDashboard(string fullName)
        {
            InitializeComponent();

            // আপনার লেবেলের নাম 'label1' হওয়ায় এখানে সরাসরি সেট করা হলো
            label1.Text = "Welcome, " + fullName;
        }

        private void visitWeb_Click(object sender, EventArgs e)
        {
            
            Users usersForm = new Users();
            usersForm.Show();

           
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Goodbye!");
            Application.Exit();
        }

        private void frmDashboard_Load(object sender, EventArgs e)
        {

        }
    }
}