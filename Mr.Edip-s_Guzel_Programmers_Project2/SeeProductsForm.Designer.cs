using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace Mr.Edip_s_Guzel_Programmers_Project2
{
    public partial class SeeProductsForm : Form
    {
        private readonly string filePath = Path.Combine(Application.StartupPath, "products.txt");
        private List<string> products = new List<string>();

        public SeeProductsForm()
        {
            InitializeComponent();
        }

        private void SeeProductsForm_Load(object sender, EventArgs e)
        {
            LoadProducts();
            cmbFilter.SelectedIndex = 0;

            if (products.Count == 0)
            {
                MessageBox.Show("There are no products to show yet.", "No Products",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void LoadProducts()
        {
            products.Clear();

            if (!File.Exists(filePath)) return;

            try
            {
                string[] lines = File.ReadAllLines(filePath);
                foreach (string line in lines)
                {
                    if (line.Trim() != "")
                        products.Add(line);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("The products could not be loaded: " + ex.Message, "Load Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowProducts()
        {
            lstProducts.Items.Clear();
            string type = cmbFilter.Text;

            foreach (string line in products)
            {
                if (type == "All" || line.StartsWith(type + " |"))
                    lstProducts.Items.Add(line);
            }

            lblTotal.Text = "Total: " + lstProducts.Items.Count;
        }

        private void cmbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowProducts();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}