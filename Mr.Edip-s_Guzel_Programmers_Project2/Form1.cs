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
            int middle = ClientSize.Width / 2;

            label1.Left = middle - label1.Width / 2;
            label2.Left = middle - label2.Width / 2;
            label3.Left = middle - label3.Width / 2;

            int left = middle - btnAddProducts.Width / 2;
            btnAddProducts.Left = left;
            btnSeeProducts.Left = left;
            btnExitF1.Left = left;

            int top = (ClientSize.Height - 301) / 2;
            if (top < 302)
            {
                top = 302;
            }

            btnAddProducts.Top = top;
            btnSeeProducts.Top = top + 89;
            btnExitF1.Top = top + 234;

            label1.Top = top - 258;
            label2.Top = top - 146;
            label3.Top = ClientSize.Height - 147;
        }

        private void btnAddProducts_Click(object sender, EventArgs e)
        {
            AddProductForm form = new AddProductForm();
            form.ShowDialog();
        }
    }
}
