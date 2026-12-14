
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace Mr.Edip_s_Guzel_Programmers_Project2
{
    public partial class SeeProductsForm : Form
    {
        private readonly string filePath =
            Path.Combine(Application.StartupPath, "products.txt");

        private List<TV> tvList = new List<TV>();
        private List<Fridge> fridgeList = new List<Fridge>();
        private List<Stove> stoveList = new List<Stove>();

        private List<product> displayedProducts = new List<product>();

        public SeeProductsForm()
        {
            InitializeComponent();
        }

        private void SeeProductsForm_Load(object sender, EventArgs e)
        {
            LoadProducts();

            cmbFilter.SelectedIndex = 0;

            ShowProducts();
        }

        private void LoadProducts()
        {
            tvList.Clear();
            fridgeList.Clear();
            stoveList.Clear();

            if (!File.Exists(filePath))
                return;

            try
            {
                string[] lines = File.ReadAllLines(filePath);

                for (int i = 0; i < lines.Length; i++)
                {
                    if (lines[i].Trim() == "")
                        continue;

                    string[] parts = lines[i].Split('|');

                    if (parts.Length != 8)
                    {
                        MessageBox.Show("Invalid data on line " + (i + 1));
                        continue;
                    }

                    string type = parts[0];
                    string id = parts[1];
                    string brand = parts[2];
                    string model = parts[3];

                    double price;

                    if (id == "" || brand == "" || model == "" ||
                        !double.TryParse(parts[4], out price) || price <= 0)
                    {
                        MessageBox.Show("Invalid general information on line " + (i + 1));
                        continue;
                    }

                    if (type == "TV")
                    {
                        int size, responseTime;
                        bool smart;

                        if (!int.TryParse(parts[5], out size) || size <= 0 ||
                            !int.TryParse(parts[6], out responseTime) || responseTime <= 0 ||
                            !bool.TryParse(parts[7], out smart))
                        {
                            MessageBox.Show("Invalid TV information on line " + (i + 1));
                            continue;
                        }

                        TV tv = new TV(id, brand, model, price,
                            size, responseTime, smart);

                        tvList.Add(tv);
                    }
                    else if (type == "Fridge")
                    {
                        double capacity, noise;

                        if (!double.TryParse(parts[5], out capacity) || capacity <= 0 ||
                            parts[6] == "" ||
                            !double.TryParse(parts[7], out noise) || noise < 0)
                        {
                            MessageBox.Show("Invalid Fridge information on line " + (i + 1));
                            continue;
                        }

                        Fridge fridge = new Fridge(id, brand, model, price,
                            capacity, parts[6], noise);

                        fridgeList.Add(fridge);
                    }
                    else if (type == "Stove")
                    {
                        int heaters;
                        bool oven, gas;

                        if (!int.TryParse(parts[5], out heaters) || heaters <= 0 ||
                            !bool.TryParse(parts[6], out oven) ||
                            !bool.TryParse(parts[7], out gas))
                        {
                            MessageBox.Show("Invalid Stove information on line " + (i + 1));
                            continue;
                        }

                        Stove stove = new Stove(id, brand, model, price,
                            heaters, oven, gas);

                        stoveList.Add(stove);
                    }
                    else
                    {
                        MessageBox.Show("Unknown product type on line " + (i + 1));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load products: " + ex.Message);
            }
        }

        private void ShowProducts()
        {
            lstProducts.Items.Clear();
            displayedProducts.Clear();
            txtProductInfo.Clear();

            string selectedType = cmbFilter.Text;

            if (selectedType == "All" || selectedType == "TV")
            {
                foreach (TV tv in tvList)
                {
                    displayedProducts.Add(tv);
                    lstProducts.Items.Add("TV: " + tv.Brand + " - " + tv.ID);
                }
            }

            if (selectedType == "All" || selectedType == "Fridge")
            {
                foreach (Fridge fridge in fridgeList)
                {
                    displayedProducts.Add(fridge);
                    lstProducts.Items.Add("Fridge: " + fridge.Brand + " - " + fridge.ID);
                }
            }

            if (selectedType == "All" || selectedType == "Stove")
            {
                foreach (Stove stove in stoveList)
                {
                    displayedProducts.Add(stove);
                    lstProducts.Items.Add("Stove: " + stove.Brand + " - " + stove.ID);
                }
            }

            lblTotal.Text = "Total: " + lstProducts.Items.Count;
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            ShowProducts();
        }

        private void btnShowInfo_Click(object sender, EventArgs e)
        {
            int selectedIndex = lstProducts.SelectedIndex;

            if (selectedIndex == -1)
            {
                MessageBox.Show("Please select a product first.",
                    "No Product Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            product selectedProduct = displayedProducts[selectedIndex];

            txtProductInfo.Text = selectedProduct.Showinfo();
        }

        private void cmbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.labelTitle = new System.Windows.Forms.Label();
            this.lblFilter = new System.Windows.Forms.Label();
            this.cmbFilter = new System.Windows.Forms.ComboBox();
            this.lstProducts = new System.Windows.Forms.ListBox();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnBack = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // labelTitle
            // 
            this.labelTitle.Font = new System.Drawing.Font("Microsoft Tai Le", 14.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTitle.Location = new System.Drawing.Point(67, 29);
            this.labelTitle.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(2213, 95);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "See Products";
            this.labelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblFilter
            // 
            this.lblFilter.AutoSize = true;
            this.lblFilter.Location = new System.Drawing.Point(67, 162);
            this.lblFilter.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblFilter.Name = "lblFilter";
            this.lblFilter.Size = new System.Drawing.Size(93, 32);
            this.lblFilter.TabIndex = 1;
            this.lblFilter.Text = "Show:";
            // 
            // cmbFilter
            // 
            this.cmbFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilter.FormattingEnabled = true;
            this.cmbFilter.Items.AddRange(new object[] {
            "All",
            "TV",
            "Fridge",
            "Stove"});
            this.cmbFilter.Location = new System.Drawing.Point(187, 155);
            this.cmbFilter.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.cmbFilter.Name = "cmbFilter";
            this.cmbFilter.Size = new System.Drawing.Size(313, 39);
            this.cmbFilter.TabIndex = 2;
            this.cmbFilter.SelectedIndexChanged += new System.EventHandler(this.cmbFilter_SelectedIndexChanged);
            // 
            // lstProducts
            // 
            this.lstProducts.FormattingEnabled = true;
            this.lstProducts.HorizontalScrollbar = true;
            this.lstProducts.ItemHeight = 31;
            this.lstProducts.Location = new System.Drawing.Point(67, 238);
            this.lstProducts.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.lstProducts.Name = "lstProducts";
            this.lstProducts.Size = new System.Drawing.Size(2207, 748);
            this.lstProducts.TabIndex = 3;
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Microsoft Tai Le", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.Location = new System.Drawing.Point(67, 1049);
            this.lblTotal.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(123, 39);
            this.lblTotal.TabIndex = 4;
            this.lblTotal.Text = "Total: 0";
            // 
            // btnBack
            // 
            this.btnBack.Font = new System.Drawing.Font("Microsoft Tai Le", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBack.Location = new System.Drawing.Point(1960, 1030);
            this.btnBack.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(320, 76);
            this.btnBack.TabIndex = 5;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // SeeProductsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightGoldenrodYellow;
            this.ClientSize = new System.Drawing.Size(2347, 1157);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.lstProducts);
            this.Controls.Add(this.cmbFilter);
            this.Controls.Add(this.lblFilter);
            this.Controls.Add(this.labelTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.MaximizeBox = false;
            this.Name = "SeeProductsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "See Products";
            this.Load += new System.EventHandler(this.SeeProductsForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblInfoTitle_Click(object sender, EventArgs e)
        {

        }
    }
}
