using System;
using System.Windows.Forms;

namespace QuanLyQuanCafe
{
    public partial class MainForm : Form
    {
        private string _userRole;

        public MainForm(string userRole = "User")
        {
            InitializeComponent();
            _userRole = userRole;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            this.Text = "Quản lý Quán Cafe - " + _userRole;
            SetupMenu();
        }

        private void SetupMenu()
        {
            // Setup menu theo vai trò
            if (_userRole == "Admin")
            {
                // Admin menu items
            }
            else
            {
                // User menu items
            }
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
