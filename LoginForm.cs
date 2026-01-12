using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyQuanCafe
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            this.Text = "Quản lý Quán Cafe - Chọn vai trò";
        }

        private void BtnAdmin_Click(object sender, EventArgs e)
        {
            OpenMainForm("Admin");
        }

        private void BtnStaff_Click(object sender, EventArgs e)
        {
            OpenMainForm("User");
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void BtnAdmin_MouseEnter(object sender, EventArgs e)
        {
            btnAdmin.BackColor = Color.FromArgb(0, 80, 160);
        }

        private void BtnAdmin_MouseLeave(object sender, EventArgs e)
        {
            btnAdmin.BackColor = Color.FromArgb(0, 102, 204);
        }

        private void BtnStaff_MouseEnter(object sender, EventArgs e)
        {
            btnStaff.BackColor = Color.FromArgb(32, 130, 54);
        }

        private void BtnStaff_MouseLeave(object sender, EventArgs e)
        {
            btnStaff.BackColor = Color.FromArgb(40, 167, 69);
        }

        private void BtnExit_MouseEnter(object sender, EventArgs e)
        {
            btnExit.BackColor = Color.FromArgb(200, 40, 60);
        }

        private void BtnExit_MouseLeave(object sender, EventArgs e)
        {
            btnExit.BackColor = Color.FromArgb(220, 53, 69);
        }

        private void OpenMainForm(string role)
        {
            try
            {
                MainForm mainForm = new MainForm(role);
                mainForm.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
