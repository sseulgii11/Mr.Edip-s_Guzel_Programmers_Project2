using System;
using System.IO;
using System.Windows.Forms;

namespace Mr.Edip_s_Guzel_Programmers_Project2
{
    public partial class AddProductForm : Form
    {
        private readonly string filePath = Path.Combine(Application.StartupPath, "products.txt");

        public AddProductForm()
        {
            InitializeComponent();
        }

        private void btnProceed_Click(object sender, EventArgs e)
        {
            if (cmbType.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a product type first.", "Type Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            gbTV.Enabled = cmbType.Text == "TV";
            gbFridge.Enabled = cmbType.Text == "Fridge";
            gbStove.Enabled = cmbType.Text == "Stove";
        }

        private bool ReadGeneral(out string id, out string brand, out string model, out double price)
        {
            id = txtID.Text.Trim();
            brand = txtBrand.Text.Trim();
            model = txtModel.Text.Trim();
            price = 0;

            if (id == "" || brand == "" || model == "")
            {
                MessageBox.Show("Please fill in ID, Brand and Model.", "Missing Data",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!double.TryParse(txtPrice.Text, out price) || price <= 0)
            {
                MessageBox.Show("Please enter a valid price.", "Invalid Price",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnAddTV_Click(object sender, EventArgs e)
        {
            string id, brand, model;
            double price;
            if (!ReadGeneral(out id, out brand, out model, out price)) return;

            int size, responseTime;
            if (!int.TryParse(txtSize.Text, out size) || size <= 0)
            {
                MessageBox.Show("Please enter a valid TV size.", "Invalid Size",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtResponseTime.Text, out responseTime) || responseTime <= 0)
            {
                MessageBox.Show("Please enter a valid response time.", "Invalid Response Time",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            TV tv = new TV(id, brand, model, price, size, responseTime, chkSmart.Checked);
            SaveProduct("TV | " + tv.Showinfo());

            MessageBox.Show("TV added successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnAddFridge_Click(object sender, EventArgs e)
        {
            string id, brand, model;
            double price;
            if (!ReadGeneral(out id, out brand, out model, out price)) return;

            double capacity, noise;
            if (!double.TryParse(txtCapacity.Text, out capacity) || capacity <= 0)
            {
                MessageBox.Show("Please enter a valid fridge capacity.", "Invalid Capacity",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string electricity = txtElectricity.Text.Trim();
            if (electricity == "")
            {
                MessageBox.Show("Please enter the electricity class.", "Missing Data",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(txtNoise.Text, out noise) || noise < 0)
            {
                MessageBox.Show("Please enter a valid noise level.", "Invalid Noise",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Fridge fridge = new Fridge(id, brand, model, price, capacity, electricity, noise);
            SaveProduct("Fridge | " + fridge.Showinfo());

            MessageBox.Show("Fridge added successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnAddStove_Click(object sender, EventArgs e)
        {
            string id, brand, model;
            double price;
            if (!ReadGeneral(out id, out brand, out model, out price)) return;

            int heaters;
            if (!int.TryParse(txtHeaters.Text, out heaters) || heaters <= 0)
            {
                MessageBox.Show("Please enter a valid number of heaters.", "Invalid Heaters",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Stove stove = new Stove(id, brand, model, price, heaters, chkOven.Checked, chkGas.Checked);
            SaveProduct("Stove | " + stove.Showinfo());

            MessageBox.Show("Stove added successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void SaveProduct(string info)
        {
            try
            {
                File.AppendAllText(filePath, info + Environment.NewLine);
            }
            catch (Exception ex)
            {
                MessageBox.Show("The product could not be saved: " + ex.Message, "Save Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
