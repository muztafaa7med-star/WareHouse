namespace WareHouse
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            this.txtId = new System.Windows.Forms.TextBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.txtQty = new System.Windows.Forms.TextBox();
            this.lblId = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.lblQty = new System.Windows.Forms.Label();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnLoad = new System.Windows.Forms.Button();
            this.lstProducts = new System.Windows.Forms.ListBox();
            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.grpVehicle = new System.Windows.Forms.GroupBox();
            this.txtPlate = new System.Windows.Forms.TextBox();
            this.cmbVehicleType = new System.Windows.Forms.ComboBox();
            this.txtCapacity = new System.Windows.Forms.TextBox();
            this.txtBaseCost = new System.Windows.Forms.TextBox();
            this.btnAddVehicle = new System.Windows.Forms.Button();
            this.lstVehicles = new System.Windows.Forms.ListBox();
            this.grpOrders = new System.Windows.Forms.GroupBox();
            this.txtOrderId = new System.Windows.Forms.TextBox();
            this.cmbOrderProduct = new System.Windows.Forms.ComboBox();
            this.cmbOrderVehicle = new System.Windows.Forms.ComboBox();
            this.txtDistance = new System.Windows.Forms.TextBox();
            this.btnCreateOrder = new System.Windows.Forms.Button();
            this.lstOrders = new System.Windows.Forms.ListBox();
            this.btnShipOrder = new System.Windows.Forms.Button();
            this.btnDeliverOrder = new System.Windows.Forms.Button();
            this.lblStats = new System.Windows.Forms.Label();
            this.lblOrderId = new System.Windows.Forms.Label();
            this.lblOrderProduct = new System.Windows.Forms.Label();
            this.lblOrderVehicle = new System.Windows.Forms.Label();
            this.lblDistance = new System.Windows.Forms.Label();
            this.lblVehicleType = new System.Windows.Forms.Label();
            this.lblPlate = new System.Windows.Forms.Label();
            this.lblCapacity = new System.Windows.Forms.Label();
            this.lblBaseCost = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtId
            // 
            this.txtId.Location = new System.Drawing.Point(80, 18);
            this.txtId.Name = "txtId";
            this.txtId.Size = new System.Drawing.Size(140, 22);
            this.txtId.TabIndex = 0;
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(80, 50);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(180, 22);
            this.txtName.TabIndex = 1;
            // 
            // txtPrice
            // 
            this.txtPrice.Location = new System.Drawing.Point(80, 82);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(120, 22);
            this.txtPrice.TabIndex = 2;
            // 
            // txtQty
            // 
            this.txtQty.Location = new System.Drawing.Point(80, 112);
            this.txtQty.Name = "txtQty";
            this.txtQty.Size = new System.Drawing.Size(120, 22);
            this.txtQty.TabIndex = 3;
            // 
            // lblId
            // 
            this.lblId.AutoSize = true;
            this.lblId.Location = new System.Drawing.Point(15, 18);
            this.lblId.Name = "lblId";
            this.lblId.Size = new System.Drawing.Size(21, 17);
            this.lblId.TabIndex = 4;
            this.lblId.Text = "ID";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(15, 48);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(44, 17);
            this.lblName.TabIndex = 5;
            this.lblName.Text = "Name";
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.Location = new System.Drawing.Point(15, 78);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(40, 17);
            this.lblPrice.TabIndex = 6;
            this.lblPrice.Text = "Price";
            // 
            // lblQty
            // 
            this.lblQty.AutoSize = true;
            this.lblQty.Location = new System.Drawing.Point(15, 108);
            this.lblQty.Name = "lblQty";
            this.lblQty.Size = new System.Drawing.Size(31, 17);
            this.lblQty.TabIndex = 7;
            this.lblQty.Text = "Qty";
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(15, 150);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(80, 30);
            this.btnAdd.TabIndex = 8;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(105, 150);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(80, 30);
            this.btnSave.TabIndex = 9;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnLoad
            // 
            this.btnLoad.Location = new System.Drawing.Point(195, 150);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(80, 30);
            this.btnLoad.TabIndex = 10;
            this.btnLoad.Text = "Load";
            this.btnLoad.UseVisualStyleBackColor = true;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            // 
            // lstProducts
            // 
            this.lstProducts.FormattingEnabled = true;
            this.lstProducts.ItemHeight = 16;
            this.lstProducts.Location = new System.Drawing.Point(320, 190);
            this.lstProducts.Name = "lstProducts";
            this.lstProducts.Size = new System.Drawing.Size(450, 84);
            this.lstProducts.TabIndex = 11;
            // 
            // dgvProducts
            // 
            this.dgvProducts.Location = new System.Drawing.Point(320, 15);
            this.dgvProducts.Name = "dgvProducts";
            this.dgvProducts.Size = new System.Drawing.Size(540, 200);
            this.dgvProducts.TabIndex = 12;
            this.dgvProducts.AllowUserToAddRows = false;
            this.dgvProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProducts.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProducts_CellEndEdit);

            // txtPlate
            // 
            this.txtPlate.Location = new System.Drawing.Point(20, 190);
            this.txtPlate.Name = "txtPlate";
            this.txtPlate.Size = new System.Drawing.Size(120, 22);
            this.txtPlate.TabIndex = 13;

            // cmbVehicleType
            // 
            this.cmbVehicleType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVehicleType.Location = new System.Drawing.Point(150, 190);
            this.cmbVehicleType.Name = "cmbVehicleType";
            this.cmbVehicleType.Size = new System.Drawing.Size(80, 24);
            this.cmbVehicleType.TabIndex = 14;

            // txtCapacity
            // 
            this.txtCapacity.Location = new System.Drawing.Point(240, 190);
            this.txtCapacity.Name = "txtCapacity";
            this.txtCapacity.Size = new System.Drawing.Size(70, 22);
            this.txtCapacity.TabIndex = 15;

            // txtBaseCost
            // 
            this.txtBaseCost.Location = new System.Drawing.Point(320, 190);
            this.txtBaseCost.Name = "txtBaseCost";
            this.txtBaseCost.Size = new System.Drawing.Size(70, 22);
            this.txtBaseCost.TabIndex = 16;

            // btnAddVehicle
            // 
            this.btnAddVehicle.Location = new System.Drawing.Point(400, 188);
            this.btnAddVehicle.Name = "btnAddVehicle";
            this.btnAddVehicle.Size = new System.Drawing.Size(75, 26);
            this.btnAddVehicle.TabIndex = 17;
            this.btnAddVehicle.Text = "Add Veh";
            this.btnAddVehicle.UseVisualStyleBackColor = true;
            this.btnAddVehicle.Click += new System.EventHandler(this.btnAddVehicle_Click);

            // lstVehicles
            // 
            this.lstVehicles.FormattingEnabled = true;
            this.lstVehicles.ItemHeight = 16;
            this.lstVehicles.Location = new System.Drawing.Point(20, 220);
            this.lstVehicles.Name = "lstVehicles";
            this.lstVehicles.Size = new System.Drawing.Size(300, 84);
            this.lstVehicles.TabIndex = 18;

            // txtOrderId
            // 
            this.txtOrderId.Location = new System.Drawing.Point(20, 320);
            this.txtOrderId.Name = "txtOrderId";
            this.txtOrderId.Size = new System.Drawing.Size(80, 22);
            this.txtOrderId.TabIndex = 19;

            // cmbOrderProduct
            // 
            this.cmbOrderProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOrderProduct.Location = new System.Drawing.Point(110, 320);
            this.cmbOrderProduct.Name = "cmbOrderProduct";
            this.cmbOrderProduct.Size = new System.Drawing.Size(180, 24);
            this.cmbOrderProduct.TabIndex = 20;

            // cmbOrderVehicle
            // 
            this.cmbOrderVehicle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOrderVehicle.Location = new System.Drawing.Point(300, 320);
            this.cmbOrderVehicle.Name = "cmbOrderVehicle";
            this.cmbOrderVehicle.Size = new System.Drawing.Size(120, 24);
            this.cmbOrderVehicle.TabIndex = 21;

            // txtDistance
            // 
            this.txtDistance.Location = new System.Drawing.Point(430, 320);
            this.txtDistance.Name = "txtDistance";
            this.txtDistance.Size = new System.Drawing.Size(80, 22);
            this.txtDistance.TabIndex = 22;

            // btnCreateOrder
            // 
            this.btnCreateOrder.Location = new System.Drawing.Point(520, 318);
            this.btnCreateOrder.Name = "btnCreateOrder";
            this.btnCreateOrder.Size = new System.Drawing.Size(80, 26);
            this.btnCreateOrder.TabIndex = 23;
            this.btnCreateOrder.Text = "Create";
            this.btnCreateOrder.UseVisualStyleBackColor = true;
            this.btnCreateOrder.Click += new System.EventHandler(this.btnCreateOrder_Click);

            // lstOrders
            // 
            this.lstOrders.FormattingEnabled = true;
            this.lstOrders.ItemHeight = 16;
            this.lstOrders.Location = new System.Drawing.Point(320, 280);
            this.lstOrders.Name = "lstOrders";
            this.lstOrders.Size = new System.Drawing.Size(450, 84);
            this.lstOrders.TabIndex = 24;

            // btnShipOrder
            // 
            this.btnShipOrder.Location = new System.Drawing.Point(780, 280);
            this.btnShipOrder.Name = "btnShipOrder";
            this.btnShipOrder.Size = new System.Drawing.Size(75, 26);
            this.btnShipOrder.TabIndex = 25;
            this.btnShipOrder.Text = "Ship";
            this.btnShipOrder.UseVisualStyleBackColor = true;
            this.btnShipOrder.Click += new System.EventHandler(this.btnShipOrder_Click);

            // btnDeliverOrder
            // 
            this.btnDeliverOrder.Location = new System.Drawing.Point(780, 320);
            this.btnDeliverOrder.Name = "btnDeliverOrder";
            this.btnDeliverOrder.Size = new System.Drawing.Size(75, 26);
            this.btnDeliverOrder.TabIndex = 26;
            this.btnDeliverOrder.Text = "Deliver";
            this.btnDeliverOrder.UseVisualStyleBackColor = true;
            this.btnDeliverOrder.Click += new System.EventHandler(this.btnDeliverOrder_Click);

            // lblStats
            // 
            this.lblStats.Location = new System.Drawing.Point(20, 370);
            this.lblStats.Name = "lblStats";
            this.lblStats.Size = new System.Drawing.Size(600, 23);
            this.lblStats.TabIndex = 27;
            // 
            // lblOrderId
            // 
            this.lblOrderId.AutoSize = true;
            this.lblOrderId.Location = new System.Drawing.Point(15, 323);
            this.lblOrderId.Name = "lblOrderId";
            this.lblOrderId.Size = new System.Drawing.Size(63, 17);
            this.lblOrderId.TabIndex = 28;
            this.lblOrderId.Text = "Order ID";
            // 
            // lblOrderProduct
            // 
            this.lblOrderProduct.AutoSize = true;
            this.lblOrderProduct.Location = new System.Drawing.Point(110, 300);
            this.lblOrderProduct.Name = "lblOrderProduct";
            this.lblOrderProduct.Size = new System.Drawing.Size(96, 17);
            this.lblOrderProduct.TabIndex = 29;
            this.lblOrderProduct.Text = "Order Product";
            // 
            // lblOrderVehicle
            // 
            this.lblOrderVehicle.AutoSize = true;
            this.lblOrderVehicle.Location = new System.Drawing.Point(300, 300);
            this.lblOrderVehicle.Name = "lblOrderVehicle";
            this.lblOrderVehicle.Size = new System.Drawing.Size(93, 17);
            this.lblOrderVehicle.TabIndex = 30;
            this.lblOrderVehicle.Text = "Order Vehicle";
            // 
            // lblDistance
            // 
            this.lblDistance.AutoSize = true;
            this.lblDistance.Location = new System.Drawing.Point(430, 300);
            this.lblDistance.Name = "lblDistance";
            this.lblDistance.Size = new System.Drawing.Size(68, 17);
            this.lblDistance.TabIndex = 31;
            this.lblDistance.Text = "Distance";
            // 
            // lblVehicleType
            // 
            this.lblVehicleType.AutoSize = true;
            this.lblVehicleType.Location = new System.Drawing.Point(15, 194);
            this.lblVehicleType.Name = "lblVehicleType";
            this.lblVehicleType.Size = new System.Drawing.Size(95, 17);
            this.lblVehicleType.TabIndex = 32;
            this.lblVehicleType.Text = "Vehicle Type";
            // 
            // lblPlate
            // 
            this.lblPlate.AutoSize = true;
            this.lblPlate.Location = new System.Drawing.Point(20, 220);
            this.lblPlate.Name = "lblPlate";
            this.lblPlate.Size = new System.Drawing.Size(41, 17);
            this.lblPlate.TabIndex = 33;
            this.lblPlate.Text = "Plate";
            // 
            // lblCapacity
            // 
            this.lblCapacity.AutoSize = true;
            this.lblCapacity.Location = new System.Drawing.Point(20, 248);
            this.lblCapacity.Name = "lblCapacity";
            this.lblCapacity.Size = new System.Drawing.Size(64, 17);
            this.lblCapacity.TabIndex = 34;
            this.lblCapacity.Text = "Capacity";
            // 
            // lblBaseCost
            // 
            this.lblBaseCost.AutoSize = true;
            this.lblBaseCost.Location = new System.Drawing.Point(20, 276);
            this.lblBaseCost.Name = "lblBaseCost";
            this.lblBaseCost.Size = new System.Drawing.Size(70, 17);
            this.lblBaseCost.TabIndex = 35;
            this.lblBaseCost.Text = "Base Cost";
            // 
            // Form1
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 420);
            this.Controls.Add(this.lblStats);
            this.Controls.Add(this.btnDeliverOrder);
            this.Controls.Add(this.btnShipOrder);
            this.Controls.Add(this.lstOrders);
            this.Controls.Add(this.btnCreateOrder);
            this.Controls.Add(this.txtDistance);
            this.Controls.Add(this.cmbOrderVehicle);
            this.Controls.Add(this.cmbOrderProduct);
            this.Controls.Add(this.txtOrderId);
            this.Controls.Add(this.lstVehicles);
            this.Controls.Add(this.btnAddVehicle);
            this.Controls.Add(this.txtBaseCost);
            this.Controls.Add(this.txtCapacity);
            this.Controls.Add(this.cmbVehicleType);
            this.Controls.Add(this.txtPlate);
            this.Controls.Add(this.dgvProducts);
            this.Controls.Add(this.lstProducts);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.lblQty);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.lblId);
            this.Controls.Add(this.txtQty);
            this.Controls.Add(this.txtPrice);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.txtId);
            this.Controls.Add(this.lblOrderId);
            this.Controls.Add(this.lblOrderProduct);
            this.Controls.Add(this.lblOrderVehicle);
            this.Controls.Add(this.lblDistance);
            this.Controls.Add(this.lblVehicleType);
            this.Controls.Add(this.lblPlate);
            this.Controls.Add(this.lblCapacity);
            this.Controls.Add(this.lblBaseCost);
            this.Name = "Form1";
            this.Text = "Warehouse Manager";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.TextBox txtQty;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label lblQty;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.ListBox lstProducts;
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.GroupBox grpVehicle;
        private System.Windows.Forms.TextBox txtPlate;
        private System.Windows.Forms.ComboBox cmbVehicleType;
        private System.Windows.Forms.TextBox txtCapacity;
        private System.Windows.Forms.TextBox txtBaseCost;
        private System.Windows.Forms.Button btnAddVehicle;
        private System.Windows.Forms.ListBox lstVehicles;
        private System.Windows.Forms.GroupBox grpOrders;
        private System.Windows.Forms.TextBox txtOrderId;
        private System.Windows.Forms.ComboBox cmbOrderProduct;
        private System.Windows.Forms.ComboBox cmbOrderVehicle;
        private System.Windows.Forms.TextBox txtDistance;
        private System.Windows.Forms.Button btnCreateOrder;
        private System.Windows.Forms.ListBox lstOrders;
        private System.Windows.Forms.Button btnShipOrder;
        private System.Windows.Forms.Button btnDeliverOrder;
        private System.Windows.Forms.Label lblStats;
        private System.Windows.Forms.Label lblOrderId;
        private System.Windows.Forms.Label lblOrderProduct;
        private System.Windows.Forms.Label lblOrderVehicle;
        private System.Windows.Forms.Label lblDistance;
        private System.Windows.Forms.Label lblVehicleType;
        private System.Windows.Forms.Label lblPlate;
        private System.Windows.Forms.Label lblCapacity;
        private System.Windows.Forms.Label lblBaseCost;

        #endregion
    }
}

