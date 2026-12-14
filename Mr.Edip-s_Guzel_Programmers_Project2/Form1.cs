using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mr.Edip_s_Guzel_Programmers_Project2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            CenterControls();
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            CenterControls();
        }

        private void CenterControls()
        {
            int x = ClientSize.Width / 2;

            label1.Left = x - label1.Width / 2;
            label2.Left = x - label2.Width / 2;
            label3.Left = x - label3.Width / 2;

            int left = x - btnAddProducts.Width / 2;
            btnAddProducts.Left = left;
            btnSeeProducts.Left = left;
            btnExitF1.Left = left;
        }

        private void btnAddProducts_Click(object sender, EventArgs e)
        {
            AddProductForm form = new AddProductForm();
            form.ShowDialog();
        }

        private void btnSeeProducts_Click(object sender, EventArgs e)
        {
            SeeProductsForm form = new SeeProductsForm();
            form.ShowDialog();
        }

        private void btnExitF1_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to exit?", "Exit",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}