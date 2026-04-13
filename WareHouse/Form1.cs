using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LogisticsSystem;

namespace WareHouse
{
    public partial class Form1 : Form
    {
        private WarehouseManager manager;
        private BindingList<Product> productBinding;

        public Form1()
        {
            InitializeComponent();
            manager = new WarehouseManager();
        }

        private void SetupUI()
        {
            // Create TabControl
            var tabControl = new TabControl
            {
                Dock = DockStyle.Fill
            };

            // Create TabPages
            var tabProducts = new TabPage("Products Management");
            var tabVehicles = new TabPage("Vehicles");
            var tabOrders = new TabPage("Orders");

            // Add TabPages to TabControl
            tabControl.TabPages.Add(tabProducts);
            tabControl.TabPages.Add(tabVehicles);
            tabControl.TabPages.Add(tabOrders);

            // Hide lstProducts
            lstProducts.Visible = false;

            // Configure dgvProducts
            dgvProducts.Dock = DockStyle.Right;
            dgvProducts.Width = 450;
            tabProducts.Controls.Add(dgvProducts);

            // Position textboxes and labels in Products Management tab
            int labelX = 10, textBoxX = 100, startY = 10, spacingY = 40;

            lblId.Location = new Point(labelX, startY);
            txtId.Location = new Point(textBoxX, startY);

            lblName.Location = new Point(labelX, startY + spacingY);
            txtName.Location = new Point(textBoxX, startY + spacingY);

            lblPrice.Location = new Point(labelX, startY + 2 * spacingY);
            txtPrice.Location = new Point(textBoxX, startY + 2 * spacingY);

            lblQty.Location = new Point(labelX, startY + 3 * spacingY);
            txtQty.Location = new Point(textBoxX, startY + 3 * spacingY);

            tabProducts.Controls.Add(lblId);
            tabProducts.Controls.Add(txtId);
            tabProducts.Controls.Add(lblName);
            tabProducts.Controls.Add(txtName);
            tabProducts.Controls.Add(lblPrice);
            tabProducts.Controls.Add(txtPrice);
            tabProducts.Controls.Add(lblQty);
            tabProducts.Controls.Add(txtQty);

            // Position buttons in Products Management tab
            int buttonX = labelX, buttonStartY = startY + 4 * spacingY;

            btnAdd.Location = new Point(buttonX, buttonStartY);
            btnSave.Location = new Point(buttonX + 80, buttonStartY);
            btnLoad.Location = new Point(buttonX + 160, buttonStartY);

            tabProducts.Controls.Add(btnAdd);
            tabProducts.Controls.Add(btnSave);
            tabProducts.Controls.Add(btnLoad);

            // Organize controls in Vehicles tab
            int vehiclesLabelX = 10, vehiclesInputX = 150, vehiclesStartY = 10, vehiclesSpacingY = 40;

            lblVehicleType.Location = new Point(vehiclesLabelX, vehiclesStartY);
            cmbVehicleType.Location = new Point(vehiclesInputX, vehiclesStartY);

            lblPlate.Location = new Point(vehiclesLabelX, vehiclesStartY + vehiclesSpacingY);
            txtPlate.Location = new Point(vehiclesInputX, vehiclesStartY + vehiclesSpacingY);

            lblCapacity.Location = new Point(vehiclesLabelX, vehiclesStartY + 2 * vehiclesSpacingY);
            txtCapacity.Location = new Point(vehiclesInputX, vehiclesStartY + 2 * vehiclesSpacingY);

            lblBaseCost.Location = new Point(vehiclesLabelX, vehiclesStartY + 3 * vehiclesSpacingY);
            txtBaseCost.Location = new Point(vehiclesInputX, vehiclesStartY + 3 * vehiclesSpacingY);

            btnAddVehicle.Location = new Point(vehiclesLabelX, vehiclesStartY + 4 * vehiclesSpacingY);

            tabVehicles.Controls.Add(lblVehicleType);
            tabVehicles.Controls.Add(cmbVehicleType);
            tabVehicles.Controls.Add(lblPlate);
            tabVehicles.Controls.Add(txtPlate);
            tabVehicles.Controls.Add(lblCapacity);
            tabVehicles.Controls.Add(txtCapacity);
            tabVehicles.Controls.Add(lblBaseCost);
            tabVehicles.Controls.Add(txtBaseCost);
            tabVehicles.Controls.Add(btnAddVehicle);

            // Configure lstVehicles
            lstVehicles.Dock = DockStyle.Right;
            lstVehicles.Width = 450;
            tabVehicles.Controls.Add(lstVehicles);

            // Organize controls in Orders tab
            int ordersLabelX = 10, ordersInputX = 150, ordersStartY = 10, ordersSpacingY = 40;

            lblOrderId.Location = new Point(ordersLabelX, ordersStartY);
            txtOrderId.Location = new Point(ordersInputX, ordersStartY);

            lblOrderProduct.Location = new Point(ordersLabelX, ordersStartY + ordersSpacingY);
            cmbOrderProduct.Location = new Point(ordersInputX, ordersStartY + ordersSpacingY);

            lblOrderVehicle.Location = new Point(ordersLabelX, ordersStartY + 2 * ordersSpacingY);
            cmbOrderVehicle.Location = new Point(ordersInputX, ordersStartY + 2 * ordersSpacingY);

            lblDistance.Location = new Point(ordersLabelX, ordersStartY + 3 * ordersSpacingY);
            txtDistance.Location = new Point(ordersInputX, ordersStartY + 3 * ordersSpacingY);

            btnCreateOrder.Location = new Point(ordersLabelX, ordersStartY + 4 * ordersSpacingY);

            tabOrders.Controls.Add(lblOrderId);
            tabOrders.Controls.Add(txtOrderId);
            tabOrders.Controls.Add(lblOrderProduct);
            tabOrders.Controls.Add(cmbOrderProduct);
            tabOrders.Controls.Add(lblOrderVehicle);
            tabOrders.Controls.Add(cmbOrderVehicle);
            tabOrders.Controls.Add(lblDistance);
            tabOrders.Controls.Add(txtDistance);
            tabOrders.Controls.Add(btnCreateOrder);

            // Configure lstOrders
            lstOrders.Dock = DockStyle.Right;
            lstOrders.Width = 450;
            tabOrders.Controls.Add(lstOrders);

            // Position Ship and Deliver buttons
            btnShipOrder.Location = new Point(lstOrders.Left - 90, lstOrders.Top);
            btnDeliverOrder.Location = new Point(lstOrders.Left - 90, lstOrders.Top + 40);

            tabOrders.Controls.Add(btnShipOrder);
            tabOrders.Controls.Add(btnDeliverOrder);

            // Add TabControl to the Form
            this.Controls.Add(tabControl);

            // Ensure lblStats remains on the Form
            lblStats.Dock = DockStyle.Bottom;
            this.Controls.Add(lblStats);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            SetupUI();

            // Configure DataGridView columns explicitly to demonstrate OOP properties clearly
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.Columns.Clear();

            var colId = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ID",
                HeaderText = "ID",
                ReadOnly = true
            };
            var colName = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Name",
                HeaderText = "Name",
                ReadOnly = false
            };
            var colPrice = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Price",
                HeaderText = "Price",
                DefaultCellStyle = { Format = "C2" }
            };
            var colStock = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "StockLevel",
                HeaderText = "Stock",
                ReadOnly = true
            };

            dgvProducts.Columns.AddRange(new DataGridViewColumn[] { colId, colName, colPrice, colStock });
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Now bind the data
            productBinding = new BindingList<Product>(manager.Products.Cast<Product>().ToList());
            dgvProducts.DataSource = productBinding;

            // Setup other controls
            cmbVehicleType.Items.AddRange(new string[] { "Truck", "Van" });
            cmbVehicleType.SelectedIndex = 0;

            // Bind products to order product combo
            cmbOrderProduct.DisplayMember = "DisplayName";
            cmbOrderProduct.ValueMember = "ID";
            cmbOrderProduct.DataSource = manager.Products;

            RefreshList();
            RefreshVehicles();
            RefreshOrders();
            UpdateStats();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // 1. Validation (حماية المدخلات)
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("يا هندسة، كود المنتج (ID) لازم يكون رقم صحيح!", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // بنوقف الكود هنا عشان ميكملش
            }

            string name = txtName.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("اسم المنتج مينفعش يكون فاضي!", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(txtPrice.Text, out double price) || price <= 0)
            {
                MessageBox.Show("السعر لازم يكون رقم أكبر من الصفر!", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtQty.Text, out int qty) || qty < 0)
            {
                MessageBox.Show("الكمية لازم تكون رقم صحيح ومينفعش تكون بالسالب!", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Execution (لو كل الداتا سليمة، نفذ الشغل)
            try
            {
                manager.AddProduct(id, name, price, qty);
                RefreshAllBindings();

                // تنظيف الخانات بعد الإضافة
                txtId.Clear();
                txtName.Clear();
                txtPrice.Clear();
                txtQty.Clear();
            }
            catch (Exception ex)
            {
                // هنا بنمسك أي خطأ تاني غير متوقع (زي لو الـ ID متكرر مثلاً)
                MessageBox.Show($"حصلت مشكلة: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                manager.SaveProductsToFile();
                manager.SaveVehiclesToFile();
                manager.SaveOrdersToFile();
                MessageBox.Show("Data saved.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            try
            {
                manager.LoadProductsFromFile();
                manager.LoadVehiclesFromFile();
                manager.LoadOrdersFromFile();
                RefreshAllBindings();
                MessageBox.Show("Data loaded.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvProducts_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                var row = dgvProducts.Rows[e.RowIndex];
                var prod = row.DataBoundItem as Product;
                if (prod.Price <= 0 || prod.StockLevel < 0)
                {
                    MessageBox.Show("Invalid price or quantity.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    RefreshAllBindings();
                }
            }
            catch { }
        }

        private void btnAddVehicle_Click(object sender, EventArgs e)
        {
            try
            {
                var type = cmbVehicleType.SelectedItem.ToString();
                var plate = txtPlate.Text;
                var cap = double.Parse(txtCapacity.Text);
                var baseCost = double.Parse(txtBaseCost.Text);
                manager.AddVehicle(type, plate, cap, baseCost);
                RefreshVehicles();
                txtPlate.Clear(); txtCapacity.Clear(); txtBaseCost.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding vehicle: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCreateOrder_Click(object sender, EventArgs e)
        {
            try
            {
                int oid = int.Parse(txtOrderId.Text);
                if (cmbOrderProduct.SelectedValue == null)
                    throw new InvalidOperationException("No product selected");
                int pid = (int)cmbOrderProduct.SelectedValue;
                if (cmbOrderVehicle.SelectedItem == null)
                    throw new InvalidOperationException("No vehicle selected");
                var veh = cmbOrderVehicle.SelectedItem.ToString();
                var dist = double.Parse(txtDistance.Text);
                manager.CreateOrder(oid, pid, veh, dist);
                RefreshOrders();
                RefreshAllBindings();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating order: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnShipOrder_Click(object sender, EventArgs e)
        {
            try
            {
                if (lstOrders.SelectedIndex < 0) return;
                var line = lstOrders.SelectedItem.ToString();
                var id = int.Parse(line.Split(']')[0].TrimStart('['));
                manager.UpdateOrderStatus(id, OrderStatus.Shipped);
                RefreshOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeliverOrder_Click(object sender, EventArgs e)
        {
            try
            {
                if (lstOrders.SelectedIndex < 0) return;
                var line = lstOrders.SelectedItem.ToString();
                var id = int.Parse(line.Split(']')[0].TrimStart('['));
                manager.UpdateOrderStatus(id, OrderStatus.Delivered);
                RefreshOrders();
                UpdateStats();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshList()
        {
            lstProducts.Items.Clear();
            foreach (var p in manager.Products)
            {
                lstProducts.Items.Add(p.GetItemDetails());
            }
        }

        private void RefreshVehicles()
        {
            lstVehicles.Items.Clear();
            cmbOrderVehicle.Items.Clear();
            foreach (var v in manager.Vehicles)
            {
                lstVehicles.Items.Add($"{v.GetType().Name} - {v.PlateNumber} - Cap:{v.Capacity}");
                cmbOrderVehicle.Items.Add(v.PlateNumber);
            }
            if (cmbOrderVehicle.Items.Count > 0) cmbOrderVehicle.SelectedIndex = 0;
        }

        private void RefreshOrders()
        {
            lstOrders.Items.Clear();
            foreach (var o in manager.Orders)
            {
                lstOrders.Items.Add($"[{o.OrderID}] Prod:{o.ProductID} Veh:{o.VehiclePlate} Dist:{o.Distance} Cost:{o.Cost} Status:{o.Status}");
            }
        }

        private void RefreshAllBindings()
        {
            // rebuild binding list
            productBinding = new BindingList<Product>(manager.Products.Cast<Product>().ToList());
            dgvProducts.DataSource = productBinding;

            // rebind order product dropdown
            cmbOrderProduct.DataSource = null;
            cmbOrderProduct.DataSource = manager.Products;
            cmbOrderProduct.DisplayMember = "DisplayName";
            cmbOrderProduct.ValueMember = "ID";

            RefreshList();
            RefreshVehicles();
            RefreshOrders();
            UpdateStats();
        }

        private void UpdateStats()
        {
            double revenue = manager.Orders.Sum(o => o.Cost);
            int totalProducts = manager.Products.Count;
            int totalOrders = manager.Orders.Count;
            lblStats.Text = $"Products:{totalProducts} Orders:{totalOrders} Revenue:{revenue:C2}";
        }
    }
}
