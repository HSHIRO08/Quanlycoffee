using System;
using System.Windows.Forms;

namespace QuanLyQuanCafe
{
    public partial class SalesForm : Form
    {
        public SalesForm()
        {
            InitializeComponent();
        }

        private void SalesForm_Load(object sender, EventArgs e)
        {
            this.Text = "Bán hàng - T?o Order";
        }

        // Add event handlers here for your controls
    }
}
