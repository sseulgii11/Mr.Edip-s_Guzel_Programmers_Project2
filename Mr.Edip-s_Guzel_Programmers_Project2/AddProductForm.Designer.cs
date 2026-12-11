namespace Mr.Edip_s_Guzel_Programmers_Project2
{
    partial class AddProductForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.labelTitle = new System.Windows.Forms.Label();
            this.gbGeneral = new System.Windows.Forms.GroupBox();
            this.btnProceed = new System.Windows.Forms.Button();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.txtModel = new System.Windows.Forms.TextBox();
            this.lblModel = new System.Windows.Forms.Label();
            this.txtBrand = new System.Windows.Forms.TextBox();
            this.lblBrand = new System.Windows.Forms.Label();
            this.txtID = new System.Windows.Forms.TextBox();
            this.lblID = new System.Windows.Forms.Label();
            this.cmbType = new System.Windows.Forms.ComboBox();
            this.lblType = new System.Windows.Forms.Label();
            this.gbTV = new System.Windows.Forms.GroupBox();
            this.btnAddTV = new System.Windows.Forms.Button();
            this.chkSmart = new System.Windows.Forms.CheckBox();
            this.txtResponseTime = new System.Windows.Forms.TextBox();
            this.lblResponseTime = new System.Windows.Forms.Label();
            this.txtSize = new System.Windows.Forms.TextBox();
            this.lblSize = new System.Windows.Forms.Label();
            this.gbFridge = new System.Windows.Forms.GroupBox();
            this.btnAddFridge = new System.Windows.Forms.Button();
            this.txtNoise = new System.Windows.Forms.TextBox();
            this.lblNoise = new System.Windows.Forms.Label();
            this.txtElectricity = new System.Windows.Forms.TextBox();
            this.lblElectricity = new System.Windows.Forms.Label();
            this.txtCapacity = new System.Windows.Forms.TextBox();
            this.lblCapacity = new System.Windows.Forms.Label();
            this.gbStove = new System.Windows.Forms.GroupBox();
            this.btnAddStove = new System.Windows.Forms.Button();
            this.chkGas = new System.Windows.Forms.CheckBox();
            this.chkOven = new System.Windows.Forms.CheckBox();
            this.txtHeaters = new System.Windows.Forms.TextBox();
            this.lblHeaters = new System.Windows.Forms.Label();
            this.btnBack = new System.Windows.Forms.Button();
            this.gbGeneral.SuspendLayout();
            this.gbTV.SuspendLayout();
            this.gbFridge.SuspendLayout();
            this.gbStove.SuspendLayout();
            this.SuspendLayout();
            // 
            // labelTitle
            // 
            this.labelTitle.Font = new System.Drawing.Font("Microsoft Tai Le", 14.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTitle.Location = new System.Drawing.Point(25, 12);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(830, 40);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "Add Products";
            this.labelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // gbGeneral
            // 
            this.gbGeneral.Controls.Add(this.btnProceed);
            this.gbGeneral.Controls.Add(this.txtPrice);
            this.gbGeneral.Controls.Add(this.lblPrice);
            this.gbGeneral.Controls.Add(this.txtModel);
            this.gbGeneral.Controls.Add(this.lblModel);
            this.gbGeneral.Controls.Add(this.txtBrand);
            this.gbGeneral.Controls.Add(this.lblBrand);
            this.gbGeneral.Controls.Add(this.txtID);
            this.gbGeneral.Controls.Add(this.lblID);
            this.gbGeneral.Controls.Add(this.cmbType);
            this.gbGeneral.Controls.Add(this.lblType);
            this.gbGeneral.Location = new System.Drawing.Point(25, 60);
            this.gbGeneral.Name = "gbGeneral";
            this.gbGeneral.Size = new System.Drawing.Size(830, 120);
            this.gbGeneral.TabIndex = 1;
            this.gbGeneral.TabStop = false;
            this.gbGeneral.Text = "General Information";
            // 
            // btnProceed
            // 
            this.btnProceed.Font = new System.Drawing.Font("Microsoft Tai Le", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnProceed.Location = new System.Drawing.Point(680, 64);
            this.btnProceed.Name = "btnProceed";
            this.btnProceed.Size = new System.Drawing.Size(120, 30);
            this.btnProceed.TabIndex = 10;
            this.btnProceed.Text = "Proceed";
            this.btnProceed.UseVisualStyleBackColor = true;
            this.btnProceed.Click += new System.EventHandler(this.btnProceed_Click);
            // 
            // txtPrice
            // 
            this.txtPrice.Location = new System.Drawing.Point(70, 69);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(120, 20);
            this.txtPrice.TabIndex = 9;
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.Location = new System.Drawing.Point(15, 72);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(34, 13);
            this.lblPrice.TabIndex = 8;
            this.lblPrice.Text = "Price:";
            // 
            // txtModel
            // 
            this.txtModel.Location = new System.Drawing.Point(578, 25);
            this.txtModel.Name = "txtModel";
            this.txtModel.Size = new System.Drawing.Size(120, 20);
            this.txtModel.TabIndex = 7;
            // 
            // lblModel
            // 
            this.lblModel.AutoSize = true;
            this.lblModel.Location = new System.Drawing.Point(530, 28);
            this.lblModel.Name = "lblModel";
            this.lblModel.Size = new System.Drawing.Size(39, 13);
            this.lblModel.TabIndex = 6;
            this.lblModel.Text = "Model:";
            // 
            // txtBrand
            // 
            this.txtBrand.Location = new System.Drawing.Point(405, 25);
            this.txtBrand.Name = "txtBrand";
            this.txtBrand.Size = new System.Drawing.Size(110, 20);
            this.txtBrand.TabIndex = 5;
            // 
            // lblBrand
            // 
            this.lblBrand.AutoSize = true;
            this.lblBrand.Location = new System.Drawing.Point(360, 28);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(38, 13);
            this.lblBrand.TabIndex = 4;
            this.lblBrand.Text = "Brand:";
            // 
            // txtID
            // 
            this.txtID.Location = new System.Drawing.Point(235, 25);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(110, 20);
            this.txtID.TabIndex = 3;
            // 
            // lblID
            // 
            this.lblID.AutoSize = true;
            this.lblID.Location = new System.Drawing.Point(205, 28);
            this.lblID.Name = "lblID";
            this.lblID.Size = new System.Drawing.Size(21, 13);
            this.lblID.TabIndex = 2;
            this.lblID.Text = "ID:";
            // 
            // cmbType
            // 
            this.cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbType.FormattingEnabled = true;
            this.cmbType.Items.AddRange(new object[] {
            "TV",
            "Fridge",
            "Stove"});
            this.cmbType.Location = new System.Drawing.Point(70, 25);
            this.cmbType.Name = "cmbType";
            this.cmbType.Size = new System.Drawing.Size(120, 21);
            this.cmbType.TabIndex = 1;
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.Location = new System.Drawing.Point(15, 28);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(34, 13);
            this.lblType.TabIndex = 0;
            this.lblType.Text = "Type:";
            // 
            // gbTV
            // 
            this.gbTV.Controls.Add(this.btnAddTV);
            this.gbTV.Controls.Add(this.chkSmart);
            this.gbTV.Controls.Add(this.txtResponseTime);
            this.gbTV.Controls.Add(this.lblResponseTime);
            this.gbTV.Controls.Add(this.txtSize);
            this.gbTV.Controls.Add(this.lblSize);
            this.gbTV.Enabled = false;
            this.gbTV.Location = new System.Drawing.Point(25, 195);
            this.gbTV.Name = "gbTV";
            this.gbTV.Size = new System.Drawing.Size(270, 235);
            this.gbTV.TabIndex = 2;
            this.gbTV.TabStop = false;
            this.gbTV.Text = "TV";
            // 
            // btnAddTV
            // 
            this.btnAddTV.Font = new System.Drawing.Font("Microsoft Tai Le", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddTV.Location = new System.Drawing.Point(12, 190);
            this.btnAddTV.Name = "btnAddTV";
            this.btnAddTV.Size = new System.Drawing.Size(245, 32);
            this.btnAddTV.TabIndex = 5;
            this.btnAddTV.Text = "Add TV";
            this.btnAddTV.UseVisualStyleBackColor = true;
            this.btnAddTV.Click += new System.EventHandler(this.btnAddTV_Click);
            // 
            // chkSmart
            // 
            this.chkSmart.AutoSize = true;
            this.chkSmart.Location = new System.Drawing.Point(12, 128);
            this.chkSmart.Name = "chkSmart";
            this.chkSmart.Size = new System.Drawing.Size(70, 17);
            this.chkSmart.TabIndex = 4;
            this.chkSmart.Text = "Smart TV";
            this.chkSmart.UseVisualStyleBackColor = true;
            // 
            // txtResponseTime
            // 
            this.txtResponseTime.Location = new System.Drawing.Point(12, 98);
            this.txtResponseTime.Name = "txtResponseTime";
            this.txtResponseTime.Size = new System.Drawing.Size(245, 20);
            this.txtResponseTime.TabIndex = 3;
            // 
            // lblResponseTime
            // 
            this.lblResponseTime.AutoSize = true;
            this.lblResponseTime.Location = new System.Drawing.Point(12, 78);
            this.lblResponseTime.Name = "lblResponseTime";
            this.lblResponseTime.Size = new System.Drawing.Size(82, 13);
            this.lblResponseTime.TabIndex = 2;
            this.lblResponseTime.Text = "Response Time:";
            // 
            // txtSize
            // 
            this.txtSize.Location = new System.Drawing.Point(12, 50);
            this.txtSize.Name = "txtSize";
            this.txtSize.Size = new System.Drawing.Size(245, 20);
            this.txtSize.TabIndex = 1;
            // 
            // lblSize
            // 
            this.lblSize.AutoSize = true;
            this.lblSize.Location = new System.Drawing.Point(12, 30);
            this.lblSize.Name = "lblSize";
            this.lblSize.Size = new System.Drawing.Size(30, 13);
            this.lblSize.TabIndex = 0;
            this.lblSize.Text = "Size:";
            // 
            // gbFridge
            // 
            this.gbFridge.Controls.Add(this.btnAddFridge);
            this.gbFridge.Controls.Add(this.txtNoise);
            this.gbFridge.Controls.Add(this.lblNoise);
            this.gbFridge.Controls.Add(this.txtElectricity);
            this.gbFridge.Controls.Add(this.lblElectricity);
            this.gbFridge.Controls.Add(this.txtCapacity);
            this.gbFridge.Controls.Add(this.lblCapacity);
            this.gbFridge.Enabled = false;
            this.gbFridge.Location = new System.Drawing.Point(305, 195);
            this.gbFridge.Name = "gbFridge";
            this.gbFridge.Size = new System.Drawing.Size(270, 235);
            this.gbFridge.TabIndex = 3;
            this.gbFridge.TabStop = false;
            this.gbFridge.Text = "Fridge";
            // 
            // btnAddFridge
            // 
            this.btnAddFridge.Font = new System.Drawing.Font("Microsoft Tai Le", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddFridge.Location = new System.Drawing.Point(12, 190);
            this.btnAddFridge.Name = "btnAddFridge";
            this.btnAddFridge.Size = new System.Drawing.Size(245, 32);
            this.btnAddFridge.TabIndex = 6;
            this.btnAddFridge.Text = "Add Fridge";
            this.btnAddFridge.UseVisualStyleBackColor = true;
            this.btnAddFridge.Click += new System.EventHandler(this.btnAddFridge_Click);
            // 
            // txtNoise
            // 
            this.txtNoise.Location = new System.Drawing.Point(12, 146);
            this.txtNoise.Name = "txtNoise";
            this.txtNoise.Size = new System.Drawing.Size(245, 20);
            this.txtNoise.TabIndex = 5;
            // 
            // lblNoise
            // 
            this.lblNoise.AutoSize = true;
            this.lblNoise.Location = new System.Drawing.Point(12, 126);
            this.lblNoise.Name = "lblNoise";
            this.lblNoise.Size = new System.Drawing.Size(37, 13);
            this.lblNoise.TabIndex = 4;
            this.lblNoise.Text = "Noise:";
            // 
            // txtElectricity
            // 
            this.txtElectricity.Location = new System.Drawing.Point(12, 98);
            this.txtElectricity.Name = "txtElectricity";
            this.txtElectricity.Size = new System.Drawing.Size(245, 20);
            this.txtElectricity.TabIndex = 3;
            // 
            // lblElectricity
            // 
            this.lblElectricity.AutoSize = true;
            this.lblElectricity.Location = new System.Drawing.Point(12, 78);
            this.lblElectricity.Name = "lblElectricity";
            this.lblElectricity.Size = new System.Drawing.Size(55, 13);
            this.lblElectricity.TabIndex = 2;
            this.lblElectricity.Text = "Electricity:";
            // 
            // txtCapacity
            // 
            this.txtCapacity.Location = new System.Drawing.Point(12, 50);
            this.txtCapacity.Name = "txtCapacity";
            this.txtCapacity.Size = new System.Drawing.Size(245, 20);
            this.txtCapacity.TabIndex = 1;
            // 
            // lblCapacity
            // 
            this.lblCapacity.AutoSize = true;
            this.lblCapacity.Location = new System.Drawing.Point(12, 30);
            this.lblCapacity.Name = "lblCapacity";
            this.lblCapacity.Size = new System.Drawing.Size(51, 13);
            this.lblCapacity.TabIndex = 0;
            this.lblCapacity.Text = "Capacity:";
            // 
            // gbStove
            // 
            this.gbStove.Controls.Add(this.btnAddStove);
            this.gbStove.Controls.Add(this.chkGas);
            this.gbStove.Controls.Add(this.chkOven);
            this.gbStove.Controls.Add(this.txtHeaters);
            this.gbStove.Controls.Add(this.lblHeaters);
            this.gbStove.Enabled = false;
            this.gbStove.Location = new System.Drawing.Point(585, 195);
            this.gbStove.Name = "gbStove";
            this.gbStove.Size = new System.Drawing.Size(270, 235);
            this.gbStove.TabIndex = 4;
            this.gbStove.TabStop = false;
            this.gbStove.Text = "Stove";
            // 
            // btnAddStove
            // 
            this.btnAddStove.Font = new System.Drawing.Font("Microsoft Tai Le", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddStove.Location = new System.Drawing.Point(12, 190);
            this.btnAddStove.Name = "btnAddStove";
            this.btnAddStove.Size = new System.Drawing.Size(245, 32);
            this.btnAddStove.TabIndex = 4;
            this.btnAddStove.Text = "Add Stove";
            this.btnAddStove.UseVisualStyleBackColor = true;
            this.btnAddStove.Click += new System.EventHandler(this.btnAddStove_Click);
            // 
            // chkGas
            // 
            this.chkGas.AutoSize = true;
            this.chkGas.Location = new System.Drawing.Point(12, 122);
            this.chkGas.Name = "chkGas";
            this.chkGas.Size = new System.Drawing.Size(75, 17);
            this.chkGas.TabIndex = 3;
            this.chkGas.Text = "Gas stove";
            this.chkGas.UseVisualStyleBackColor = true;
            // 
            // chkOven
            // 
            this.chkOven.AutoSize = true;
            this.chkOven.Location = new System.Drawing.Point(12, 96);
            this.chkOven.Name = "chkOven";
            this.chkOven.Size = new System.Drawing.Size(73, 17);
            this.chkOven.TabIndex = 2;
            this.chkOven.Text = "Has oven";
            this.chkOven.UseVisualStyleBackColor = true;
            // 
            // txtHeaters
            // 
            this.txtHeaters.Location = new System.Drawing.Point(12, 50);
            this.txtHeaters.Name = "txtHeaters";
            this.txtHeaters.Size = new System.Drawing.Size(245, 20);
            this.txtHeaters.TabIndex = 1;
            // 
            // lblHeaters
            // 
            this.lblHeaters.AutoSize = true;
            this.lblHeaters.Location = new System.Drawing.Point(12, 30);
            this.lblHeaters.Name = "lblHeaters";
            this.lblHeaters.Size = new System.Drawing.Size(90, 13);
            this.lblHeaters.TabIndex = 0;
            this.lblHeaters.Text = "Number of heaters:";
            // 
            // btnBack
            // 
            this.btnBack.Font = new System.Drawing.Font("Microsoft Tai Le", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBack.Location = new System.Drawing.Point(305, 445);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(270, 40);
            this.btnBack.TabIndex = 5;
            this.btnBack.Text = "Back to Menu";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // AddProductForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightGoldenrodYellow;
            this.ClientSize = new System.Drawing.Size(880, 505);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.gbStove);
            this.Controls.Add(this.gbFridge);
            this.Controls.Add(this.gbTV);
            this.Controls.Add(this.gbGeneral);
            this.Controls.Add(this.labelTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AddProductForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Add Products";
            this.gbGeneral.ResumeLayout(false);
            this.gbGeneral.PerformLayout();
            this.gbTV.ResumeLayout(false);
            this.gbTV.PerformLayout();
            this.gbFridge.ResumeLayout(false);
            this.gbFridge.PerformLayout();
            this.gbStove.ResumeLayout(false);
            this.gbStove.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.GroupBox gbGeneral;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.ComboBox cmbType;
        private System.Windows.Forms.Label lblID;
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.TextBox txtBrand;
        private System.Windows.Forms.Label lblModel;
        private System.Windows.Forms.TextBox txtModel;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.Button btnProceed;
        private System.Windows.Forms.GroupBox gbTV;
        private System.Windows.Forms.Label lblSize;
        private System.Windows.Forms.TextBox txtSize;
        private System.Windows.Forms.Label lblResponseTime;
        private System.Windows.Forms.TextBox txtResponseTime;
        private System.Windows.Forms.CheckBox chkSmart;
        private System.Windows.Forms.Button btnAddTV;
        private System.Windows.Forms.GroupBox gbFridge;
        private System.Windows.Forms.Label lblCapacity;
        private System.Windows.Forms.TextBox txtCapacity;
        private System.Windows.Forms.Label lblElectricity;
        private System.Windows.Forms.TextBox txtElectricity;
        private System.Windows.Forms.Label lblNoise;
        private System.Windows.Forms.TextBox txtNoise;
        private System.Windows.Forms.Button btnAddFridge;
        private System.Windows.Forms.GroupBox gbStove;
        private System.Windows.Forms.Label lblHeaters;
        private System.Windows.Forms.TextBox txtHeaters;
        private System.Windows.Forms.CheckBox chkOven;
        private System.Windows.Forms.CheckBox chkGas;
        private System.Windows.Forms.Button btnAddStove;
        private System.Windows.Forms.Button btnBack;
    }
}
