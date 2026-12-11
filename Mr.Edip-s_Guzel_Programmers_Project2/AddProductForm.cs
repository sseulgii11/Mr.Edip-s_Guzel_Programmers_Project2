using System;
using System.IO;
using System.Windows.Forms;

namespace Mr.Edip_s_Guzel_Programmers_Project2
{
    public partial class AddProductForm : Form
    {
        string fileName = "products.txt";

        public AddProductForm()
        {
            InitializeComponent();
        }

        private void btnProceed_Click(object sender, EventArgs e)
        {
            if (cmbType.SelectedIndex == -1)
            {
                MessageBox.Show("Please choose a product type first.");
                return;
            }

            gbTV.Enabled = false;
            gbFridge.Enabled = false;
            gbStove.Enabled = false;

            if (cmbType.Text == "TV")
            {
                gbTV.Enabled = true;
            }
            else if (cmbType.Text == "Fridge")
            {
                gbFridge.Enabled = true;
            }
            else
            {
                gbStove.Enabled = true;
            }
        }

        private void btnAddTV_Click(object sender, EventArgs e)
        {
            if (txtID.Text == "" || txtBrand.Text == "" || txtModel.Text == "")
            {
                MessageBox.Show("Please fill in ID, Brand and Model.");
                return;
            }

            double price;
            if (!double.TryParse(txtPrice.Text, out price))
            {
                MessageBox.Show("Price must be a number.");
                return;
            }

            int size;
            if (!int.TryParse(txtSize.Text, out size))
            {
                MessageBox.Show("Size must be a number.");
                return;
            }

            int responseTime;
            if (!int.TryParse(txtResponseTime.Text, out responseTime))
            {
                MessageBox.Show("Response time must be a number.");
                return;
            }

            TV tv = new TV(txtID.Text, txtBrand.Text, txtModel.Text, price, size, responseTime, chkSmart.Checked);
            Save("TV | " + tv.Showinfo());

            MessageBox.Show("TV added successfully!");
        }

        private void btnAddFridge_Click(object sender, EventArgs e)
        {
            if (txtID.Text == "" || txtBrand.Text == "" || txtModel.Text == "")
            {
                MessageBox.Show("Please fill in ID, Brand and Model.");
                return;
            }

            double price;
            if (!double.TryParse(txtPrice.Text, out price))
            {
                MessageBox.Show("Price must be a number.");
                return;
            }

            double capacity;
            if (!double.TryParse(txtCapacity.Text, out capacity))
            {
                MessageBox.Show("Capacity must be a number.");
                return;
            }

            if (txtElectricity.Text == "")
            {
                MessageBox.Show("Please fill in the electricity class.");
                return;
            }

            double noise;
            if (!double.TryParse(txtNoise.Text, out noise))
            {
                MessageBox.Show("Noise must be a number.");
                return;
            }

            Fridge fridge = new Fridge(txtID.Text, txtBrand.Text, txtModel.Text, price, capacity, txtElectricity.Text, noise);
            Save("Fridge | " + fridge.Showinfo());

            MessageBox.Show("Fridge added successfully!");
        }

        private void btnAddStove_Click(object sender, EventArgs e)
        {
            if (txtID.Text == "" || txtBrand.Text == "" || txtModel.Text == "")
            {
                MessageBox.Show("Please fill in ID, Brand and Model.");
                return;
            }

            double price;
            if (!double.TryParse(txtPrice.Text, out price))
            {
                MessageBox.Show("Price must be a number.");
                return;
            }

            int heaters;
            if (!int.TryParse(txtHeaters.Text, out heaters))
            {
                MessageBox.Show("Number of heaters must be a number.");
                return;
            }

            Stove stove = new Stove(txtID.Text, txtBrand.Text, txtModel.Text, price, heaters, chkOven.Checked, chkGas.Checked);
            Save("Stove | " + stove.Showinfo());

            MessageBox.Show("Stove added successfully!");
        }

        private void Save(string line)
        {
            StreamWriter writer = new StreamWriter(fileName, true);
            writer.WriteLine(line);
            writer.Close();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
