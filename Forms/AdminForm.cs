using System;
using System.Windows.Forms;

namespace QuanLyQuanCafe
{
    public partial class AdminForm : Form
    {
        public AdminForm()
        {
            InitializeComponent();
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {
            this.Text = "Qu?n lý - Admin";
        }

        // Add event handlers here for your controls
    }
}
