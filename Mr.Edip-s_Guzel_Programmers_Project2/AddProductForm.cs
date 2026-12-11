using System;
using System.IO;
using System.Windows.Forms;

namespace Mr.Edip_s_Guzel_Programmers_Project2
{
    public partial class AddProductForm : Form
    {
        public AddProductForm()
        {
            InitializeComponent();
        }

        // Task 5: open only the section we picked
        private void btnProceed_Click(object sender, EventArgs e)
        {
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
            else if (cmbType.Text == "Stove")
            {
                gbStove.Enabled = true;
            }
            else
            {
                MessageBox.Show("Please choose a product type first.");
            }
        }

        // Task 6: save TV
        private void btnAddTV_Click(object sender, EventArgs e)
        {
            double price = 0;
            int size = 0;
            int response = 0;

            if (txtID.Text == "" || txtBrand.Text == "" || txtModel.Text == "")
            {
                MessageBox.Show("Please fill ID, Brand and Model.");
                return;
            }

            if (!double.TryParse(txtPrice.Text, out price) ||
                !int.TryParse(txtSize.Text, out size) ||
                !int.TryParse(txtResponseTime.Text, out response))
            {
                MessageBox.Show("Please type numbers in the TV fields.");
                return;
            }

            TV tv = new TV(txtID.Text, txtBrand.Text, txtModel.Text, price, size, response, chkSmart.Checked);
            Save("TV | " + tv.Showinfo());

            MessageBox.Show("TV added successfully!");
        }

        // Task 6: save Fridge
        private void btnAddFridge_Click(object sender, EventArgs e)
        {
            double price = 0;
            double capacity = 0;
            double noise = 0;

            if (txtID.Text == "" || txtBrand.Text == "" || txtModel.Text == "" || txtElectricity.Text == "")
            {
                MessageBox.Show("Please fill all the fields.");
                return;
            }

            if (!double.TryParse(txtPrice.Text, out price) ||
                !double.TryParse(txtCapacity.Text, out capacity) ||
                !double.TryParse(txtNoise.Text, out noise))
            {
                MessageBox.Show("Please type numbers in the fridge fields.");
                return;
            }

            Fridge fridge = new Fridge(txtID.Text, txtBrand.Text, txtModel.Text, price, capacity, txtElectricity.Text, noise);
            Save("Fridge | " + fridge.Showinfo());

            MessageBox.Show("Fridge added successfully!");
        }

        // Task 6: save Stove
        private void btnAddStove_Click(object sender, EventArgs e)
        {
            double price = 0;
            int heaters = 0;

            if (txtID.Text == "" || txtBrand.Text == "" || txtModel.Text == "")
            {
                MessageBox.Show("Please fill ID, Brand and Model.");
                return;
            }

            if (!double.TryParse(txtPrice.Text, out price) || !int.TryParse(txtHeaters.Text, out heaters))
            {
                MessageBox.Show("Please type numbers in the stove fields.");
                return;
            }

            Stove stove = new Stove(txtID.Text, txtBrand.Text, txtModel.Text, price, heaters, chkOven.Checked, chkGas.Checked);
            Save("Stove | " + stove.Showinfo());

            MessageBox.Show("Stove added successfully!");
        }

        // write one line to the file
        private void Save(string text)
        {
            StreamWriter file = new StreamWriter("products.txt", true);
            file.WriteLine(text);
            file.Close();
        }

        // back to menu
        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
