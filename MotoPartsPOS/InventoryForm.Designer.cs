namespace MotoPartsPOS
{
    partial class InventoryForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblPartName = new Label();
            lblCategory = new Label();
            lblCostPrice = new Label();
            lblSellingPrice = new Label();
            lblStockQuantity = new Label();
            txtPartName = new TextBox();
            txtCostPrice = new TextBox();
            txtSellPrice = new TextBox();
            txtQty = new TextBox();
            txtSearch = new TextBox();
            cmbCategory = new ComboBox();
            btnSave = new ReaLTaiizor.Controls.HopeButton();
            btnClear = new ReaLTaiizor.Controls.HopeButton();
            dgvInventory = new DataGridView();
            this.btnUpdate = new ReaLTaiizor.Controls.HopeButton();
            btnDelete = new ReaLTaiizor.Controls.HopeButton();
            ((System.ComponentModel.ISupportInitialize)dgvInventory).BeginInit();
            SuspendLayout();
            // 
            // lblPartName
            // 
            lblPartName.AutoSize = true;
            lblPartName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPartName.Location = new Point(35, 95);
            lblPartName.Name = "lblPartName";
            lblPartName.Size = new Size(81, 19);
            lblPartName.TabIndex = 0;
            lblPartName.Text = "Part Name";
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCategory.Location = new Point(35, 170);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(72, 19);
            lblCategory.TabIndex = 1;
            lblCategory.Text = "Category";
            // 
            // lblCostPrice
            // 
            lblCostPrice.AutoSize = true;
            lblCostPrice.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCostPrice.Location = new Point(35, 245);
            lblCostPrice.Name = "lblCostPrice";
            lblCostPrice.Size = new Size(105, 19);
            lblCostPrice.TabIndex = 2;
            lblCostPrice.Text = "Cost Price (Ks)";
            // 
            // lblSellingPrice
            // 
            lblSellingPrice.AutoSize = true;
            lblSellingPrice.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSellingPrice.Location = new Point(35, 320);
            lblSellingPrice.Name = "lblSellingPrice";
            lblSellingPrice.Size = new Size(121, 19);
            lblSellingPrice.TabIndex = 3;
            lblSellingPrice.Text = "Selling Price (Ks)";
            // 
            // lblStockQuantity
            // 
            lblStockQuantity.AutoSize = true;
            lblStockQuantity.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblStockQuantity.Location = new Point(35, 395);
            lblStockQuantity.Name = "lblStockQuantity";
            lblStockQuantity.Size = new Size(107, 19);
            lblStockQuantity.TabIndex = 4;
            lblStockQuantity.Text = "Stock Quantity";
            // 
            // txtPartName
            // 
            txtPartName.Font = new Font("Segoe UI", 11F);
            txtPartName.Location = new Point(35, 120);
            txtPartName.Name = "txtPartName";
            txtPartName.Size = new Size(320, 27);
            txtPartName.TabIndex = 5;
            // 
            // txtCostPrice
            // 
            txtCostPrice.Font = new Font("Segoe UI", 11F);
            txtCostPrice.Location = new Point(35, 270);
            txtCostPrice.Name = "txtCostPrice";
            txtCostPrice.Size = new Size(320, 27);
            txtCostPrice.TabIndex = 6;
            // 
            // txtSellPrice
            // 
            txtSellPrice.Font = new Font("Segoe UI", 11F);
            txtSellPrice.Location = new Point(35, 345);
            txtSellPrice.Name = "txtSellPrice";
            txtSellPrice.Size = new Size(320, 27);
            txtSellPrice.TabIndex = 7;
            // 
            // txtQty
            // 
            txtQty.Font = new Font("Segoe UI", 11F);
            txtQty.Location = new Point(35, 420);
            txtQty.Name = "txtQty";
            txtQty.Size = new Size(320, 27);
            txtQty.TabIndex = 8;
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 11F);
            txtSearch.Location = new Point(400, 120);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search part name...";
            txtSearch.Size = new Size(660, 27);
            txtSearch.TabIndex = 9;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // cmbCategory
            // 
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.Font = new Font("Segoe UI", 11F);
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Items.AddRange(new object[] { "Engine", "Brakes", "Oil & Fluids", "Tires", "Electrical", "Body Parts" });
            cmbCategory.Location = new Point(35, 195);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(320, 28);
            cmbCategory.TabIndex = 10;
            // 
            // btnSave
            // 
            btnSave.BorderColor = Color.FromArgb(220, 223, 230);
            btnSave.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            btnSave.DangerColor = Color.FromArgb(245, 108, 108);
            btnSave.DefaultColor = Color.FromArgb(255, 255, 255);
            btnSave.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.HoverTextColor = Color.FromArgb(48, 49, 51);
            btnSave.InfoColor = Color.FromArgb(144, 147, 153);
            btnSave.Location = new Point(35, 480);
            btnSave.Name = "btnSave";
            btnSave.PrimaryColor = Color.FromArgb(30, 58, 138);
            btnSave.Size = new Size(155, 42);
            btnSave.SuccessColor = Color.FromArgb(103, 194, 58);
            btnSave.TabIndex = 11;
            btnSave.Text = "Save Part";
            btnSave.TextColor = Color.White;
            btnSave.WarningColor = Color.FromArgb(230, 162, 60);
            btnSave.Click += btnSave_Click;
            // 
            // btnClear
            // 
            btnClear.BorderColor = Color.FromArgb(220, 223, 230);
            btnClear.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            btnClear.DangerColor = Color.FromArgb(245, 108, 108);
            btnClear.DefaultColor = Color.FromArgb(255, 255, 255);
            btnClear.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.HoverTextColor = Color.FromArgb(48, 49, 51);
            btnClear.InfoColor = Color.FromArgb(144, 147, 153);
            btnClear.Location = new Point(200, 480);
            btnClear.Name = "btnClear";
            btnClear.PrimaryColor = Color.FromArgb(226, 232, 24);
            btnClear.Size = new Size(155, 42);
            btnClear.SuccessColor = Color.FromArgb(103, 194, 58);
            btnClear.TabIndex = 12;
            btnClear.Text = "Clear";
            btnClear.TextColor = Color.FromArgb(30, 41, 59);
            btnClear.WarningColor = Color.FromArgb(230, 162, 60);
            btnClear.Click += btnClear_Click;
            // 
            // dgvInventory
            // 
            dgvInventory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvInventory.BackgroundColor = Color.White;
            dgvInventory.BorderStyle = BorderStyle.None;
            dgvInventory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInventory.GridColor = Color.FromArgb(226, 232, 240);
            dgvInventory.Location = new Point(400, 170);
            dgvInventory.Name = "dgvInventory";
            dgvInventory.RowHeadersVisible = false;
            dgvInventory.Size = new Size(660, 352);
            dgvInventory.TabIndex = 13;
            dgvInventory.CellClick += dgvInventory_CellClick;
            // 
            // btnUpdate
            // 
            this.btnUpdate.BorderColor = Color.FromArgb(220, 223, 230);
            this.btnUpdate.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            this.btnUpdate.DangerColor = Color.FromArgb(245, 108, 108);
            this.btnUpdate.DefaultColor = Color.FromArgb(255, 255, 255);
            this.btnUpdate.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            this.btnUpdate.HoverTextColor = Color.FromArgb(48, 49, 51);
            this.btnUpdate.InfoColor = Color.FromArgb(144, 147, 153);
            this.btnUpdate.Location = new Point(35, 530);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.PrimaryColor = Color.FromArgb(13, 148, 136);
            this.btnUpdate.Size = new Size(155, 42);
            this.btnUpdate.SuccessColor = Color.FromArgb(103, 194, 58);
            this.btnUpdate.TabIndex = 14;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.TextColor = Color.White;
            this.btnUpdate.WarningColor = Color.FromArgb(230, 162, 60);
            this.btnUpdate.Click += this.btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.BorderColor = Color.FromArgb(220, 223, 230);
            btnDelete.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            btnDelete.DangerColor = Color.FromArgb(245, 108, 108);
            btnDelete.DefaultColor = Color.FromArgb(255, 255, 255);
            btnDelete.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.HoverTextColor = Color.FromArgb(48, 49, 51);
            btnDelete.InfoColor = Color.FromArgb(144, 147, 153);
            btnDelete.Location = new Point(200, 530);
            btnDelete.Name = "btnDelete";
            btnDelete.PrimaryColor = Color.FromArgb(220, 38, 38);
            btnDelete.Size = new Size(155, 42);
            btnDelete.SuccessColor = Color.FromArgb(103, 194, 58);
            btnDelete.TabIndex = 15;
            btnDelete.Text = "Delete";
            btnDelete.TextColor = Color.White;
            btnDelete.WarningColor = Color.FromArgb(230, 162, 60);
            btnDelete.Click += btnDelete_Click;
            // 
            // InventoryForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(1100, 650);
            Controls.Add(btnDelete);
            Controls.Add(this.btnUpdate);
            Controls.Add(dgvInventory);
            Controls.Add(btnClear);
            Controls.Add(btnSave);
            Controls.Add(cmbCategory);
            Controls.Add(txtSearch);
            Controls.Add(txtQty);
            Controls.Add(txtSellPrice);
            Controls.Add(txtCostPrice);
            Controls.Add(txtPartName);
            Controls.Add(lblStockQuantity);
            Controls.Add(lblSellingPrice);
            Controls.Add(lblCostPrice);
            Controls.Add(lblCategory);
            Controls.Add(lblPartName);
            Font = new Font("Segoe UI", 10F);
            Name = "InventoryForm";
            Text = "Moto Parts Inventory";
            ((System.ComponentModel.ISupportInitialize)dgvInventory).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPartName;
        private Label lblCategory;
        private Label lblCostPrice;
        private Label lblSellingPrice;
        private Label lblStockQuantity;
        private TextBox txtPartName;
        private TextBox txtCostPrice;
        private TextBox txtSellPrice;
        private TextBox txtQty;
        private TextBox txtSearch;
        private ComboBox cmbCategory;
        private ReaLTaiizor.Controls.HopeButton btnSave;
        private ReaLTaiizor.Controls.HopeButton btnClear;
        private DataGridView dgvInventory;
        private ReaLTaiizor.Controls.HopeButton hopeButton1;
        private ReaLTaiizor.Controls.HopeButton btnDelete;
    }
}
