namespace MotoPartsPOS
{
    partial class MainPosForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            btnNavInventory = new ReaLTaiizor.Controls.HopeButton();
            btnNavStaff = new ReaLTaiizor.Controls.HopeButton();
            btnNavAccounts = new ReaLTaiizor.Controls.HopeButton();
            btnNavReports = new ReaLTaiizor.Controls.HopeButton();
            btnLogout = new ReaLTaiizor.Controls.HopeButton();
            lblSearchPart = new Label();
            lblInstruction = new Label();
            txtSearch = new TextBox();
            dgvProducts = new DataGridView();
            dgvCart = new DataGridView();
            btnRemoveItem = new ReaLTaiizor.Controls.HopeButton();
            lblCurrentReceipt = new Label();
            lblSoldBy = new Label();
            lblTotal = new Label();
            lblTotalAmount = new Label();
            lblCashPaid = new Label();
            lblChangeLabel = new Label();
            lblChange = new Label();
            txtCashPaid = new TextBox();
            btnCheckout = new ReaLTaiizor.Controls.HopeButton();
            cmbSoldBy = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            SuspendLayout();
            // 
            // btnNavInventory
            // 
            btnNavInventory.BorderColor = Color.FromArgb(220, 223, 230);
            btnNavInventory.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            btnNavInventory.DangerColor = Color.FromArgb(245, 108, 108);
            btnNavInventory.DefaultColor = Color.FromArgb(255, 255, 255);
            btnNavInventory.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnNavInventory.HoverTextColor = Color.FromArgb(48, 49, 51);
            btnNavInventory.InfoColor = Color.FromArgb(144, 147, 153);
            btnNavInventory.Location = new Point(25, 75);
            btnNavInventory.Name = "btnNavInventory";
            btnNavInventory.PrimaryColor = Color.FromArgb(30, 58, 138);
            btnNavInventory.Size = new Size(130, 36);
            btnNavInventory.SuccessColor = Color.FromArgb(103, 194, 58);
            btnNavInventory.TabIndex = 0;
            btnNavInventory.Text = "Inventory";
            btnNavInventory.TextColor = Color.White;
            btnNavInventory.WarningColor = Color.FromArgb(230, 162, 60);
            btnNavInventory.Click += btnNavInventory_Click;
            // 
            // btnNavStaff
            // 
            btnNavStaff.BorderColor = Color.FromArgb(220, 223, 230);
            btnNavStaff.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            btnNavStaff.DangerColor = Color.FromArgb(245, 108, 108);
            btnNavStaff.DefaultColor = Color.FromArgb(255, 255, 255);
            btnNavStaff.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnNavStaff.HoverTextColor = Color.FromArgb(48, 49, 51);
            btnNavStaff.InfoColor = Color.FromArgb(144, 147, 153);
            btnNavStaff.Location = new Point(165, 75);
            btnNavStaff.Name = "btnNavStaff";
            btnNavStaff.PrimaryColor = Color.FromArgb(30, 58, 138);
            btnNavStaff.Size = new Size(130, 36);
            btnNavStaff.SuccessColor = Color.FromArgb(103, 194, 58);
            btnNavStaff.TabIndex = 1;
            btnNavStaff.Text = "Staff";
            btnNavStaff.TextColor = Color.White;
            btnNavStaff.WarningColor = Color.FromArgb(230, 162, 60);
            btnNavStaff.Click += btnNavStaff_Click;
            // 
            // btnNavAccounts
            // 
            btnNavAccounts.BorderColor = Color.FromArgb(220, 223, 230);
            btnNavAccounts.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            btnNavAccounts.DangerColor = Color.FromArgb(245, 108, 108);
            btnNavAccounts.DefaultColor = Color.FromArgb(255, 255, 255);
            btnNavAccounts.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnNavAccounts.HoverTextColor = Color.FromArgb(48, 49, 51);
            btnNavAccounts.InfoColor = Color.FromArgb(144, 147, 153);
            btnNavAccounts.Location = new Point(305, 75);
            btnNavAccounts.Name = "btnNavAccounts";
            btnNavAccounts.PrimaryColor = Color.FromArgb(30, 58, 138);
            btnNavAccounts.Size = new Size(130, 36);
            btnNavAccounts.SuccessColor = Color.FromArgb(103, 194, 58);
            btnNavAccounts.TabIndex = 2;
            btnNavAccounts.Text = "Accounts";
            btnNavAccounts.TextColor = Color.White;
            btnNavAccounts.WarningColor = Color.FromArgb(230, 162, 60);
            btnNavAccounts.Click += btnNavAccounts_Click;
            // 
            // btnNavReports
            // 
            btnNavReports.BorderColor = Color.FromArgb(220, 223, 230);
            btnNavReports.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            btnNavReports.DangerColor = Color.FromArgb(245, 108, 108);
            btnNavReports.DefaultColor = Color.FromArgb(255, 255, 255);
            btnNavReports.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnNavReports.HoverTextColor = Color.FromArgb(48, 49, 51);
            btnNavReports.InfoColor = Color.FromArgb(144, 147, 153);
            btnNavReports.Location = new Point(445, 75);
            btnNavReports.Name = "btnNavReports";
            btnNavReports.PrimaryColor = Color.FromArgb(13, 148, 136);
            btnNavReports.Size = new Size(130, 36);
            btnNavReports.SuccessColor = Color.FromArgb(103, 194, 58);
            btnNavReports.TabIndex = 3;
            btnNavReports.Text = "Reports";
            btnNavReports.TextColor = Color.White;
            btnNavReports.WarningColor = Color.FromArgb(230, 162, 60);
            btnNavReports.Click += btnNavReports_Click;
            // 
            // btnLogout
            // 
            btnLogout.BorderColor = Color.FromArgb(220, 223, 230);
            btnLogout.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            btnLogout.DangerColor = Color.FromArgb(245, 108, 108);
            btnLogout.DefaultColor = Color.FromArgb(255, 255, 255);
            btnLogout.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnLogout.HoverTextColor = Color.FromArgb(48, 49, 51);
            btnLogout.InfoColor = Color.FromArgb(144, 147, 153);
            btnLogout.Location = new Point(1081, 75);
            btnLogout.Name = "btnLogout";
            btnLogout.PrimaryColor = Color.FromArgb(225, 29, 72);
            btnLogout.Size = new Size(130, 36);
            btnLogout.SuccessColor = Color.FromArgb(103, 194, 58);
            btnLogout.TabIndex = 4;
            btnLogout.Text = "Logout";
            btnLogout.TextColor = Color.White;
            btnLogout.WarningColor = Color.FromArgb(230, 162, 60);
            btnLogout.Click += btnLogout_Click;
            // 
            // lblSearchPart
            // 
            lblSearchPart.AutoSize = true;
            lblSearchPart.BackColor = Color.FromArgb(248, 250, 252);
            lblSearchPart.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSearchPart.Location = new Point(25, 135);
            lblSearchPart.Name = "lblSearchPart";
            lblSearchPart.Size = new Size(89, 17);
            lblSearchPart.TabIndex = 5;
            lblSearchPart.Text = "Search Part : ";
            // 
            // lblInstruction
            // 
            lblInstruction.AutoSize = true;
            lblInstruction.BackColor = Color.FromArgb(248, 250, 252);
            lblInstruction.Font = new Font("Segoe UI", 9.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblInstruction.ForeColor = Color.Gray;
            lblInstruction.Location = new Point(415, 137);
            lblInstruction.Name = "lblInstruction";
            lblInstruction.Size = new Size(198, 17);
            lblInstruction.TabIndex = 6;
            lblInstruction.Text = "(Double-click a part below to add)";
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearch.Location = new Point(125, 132);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(280, 25);
            txtSearch.TabIndex = 7;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // dgvProducts
            // 
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.BackgroundColor = Color.White;
            dgvProducts.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(30, 58, 138);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(128, 128, 255);
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvProducts.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvProducts.DefaultCellStyle = dataGridViewCellStyle2;
            dgvProducts.EnableHeadersVisualStyles = false;
            dgvProducts.Location = new Point(25, 175);
            dgvProducts.Name = "dgvProducts";
            dgvProducts.ReadOnly = true;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.Size = new Size(600, 400);
            dgvProducts.TabIndex = 8;
            dgvProducts.CellDoubleClick += dgvProducts_CellDoubleClick;
            // 
            // dgvCart
            // 
            dgvCart.AllowUserToAddRows = false;
            dgvCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCart.BackgroundColor = Color.White;
            dgvCart.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(30, 58, 138);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(128, 128, 255);
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvCart.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvCart.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Window;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle4.SelectionForeColor = Color.Black;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvCart.DefaultCellStyle = dataGridViewCellStyle4;
            dgvCart.EnableHeadersVisualStyles = false;
            dgvCart.Location = new Point(650, 175);
            dgvCart.Name = "dgvCart";
            dgvCart.RowHeadersVisible = false;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCart.Size = new Size(580, 280);
            dgvCart.TabIndex = 9;
            dgvCart.CellEndEdit += dgvCart_CellEndEdit;
            // 
            // btnRemoveItem
            // 
            btnRemoveItem.BorderColor = Color.FromArgb(220, 223, 230);
            btnRemoveItem.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            btnRemoveItem.DangerColor = Color.FromArgb(245, 108, 108);
            btnRemoveItem.DefaultColor = Color.FromArgb(255, 255, 255);
            btnRemoveItem.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRemoveItem.HoverTextColor = Color.FromArgb(48, 49, 51);
            btnRemoveItem.InfoColor = Color.FromArgb(144, 147, 153);
            btnRemoveItem.Location = new Point(1101, 130);
            btnRemoveItem.Name = "btnRemoveItem";
            btnRemoveItem.PrimaryColor = Color.FromArgb(225, 29, 72);
            btnRemoveItem.Size = new Size(120, 34);
            btnRemoveItem.SuccessColor = Color.FromArgb(103, 194, 58);
            btnRemoveItem.TabIndex = 11;
            btnRemoveItem.Text = "Remove Item";
            btnRemoveItem.TextColor = Color.White;
            btnRemoveItem.WarningColor = Color.FromArgb(230, 162, 60);
            btnRemoveItem.Click += btnRemoveItem_Click;
            // 
            // lblCurrentReceipt
            // 
            lblCurrentReceipt.AutoSize = true;
            lblCurrentReceipt.BackColor = Color.FromArgb(248, 250, 252);
            lblCurrentReceipt.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCurrentReceipt.ForeColor = Color.FromArgb(30, 58, 138);
            lblCurrentReceipt.Location = new Point(650, 135);
            lblCurrentReceipt.Name = "lblCurrentReceipt";
            lblCurrentReceipt.Size = new Size(144, 20);
            lblCurrentReceipt.TabIndex = 12;
            lblCurrentReceipt.Text = "CURRENT RECEIPT ";
            // 
            // lblSoldBy
            // 
            lblSoldBy.AutoSize = true;
            lblSoldBy.BackColor = Color.FromArgb(248, 250, 252);
            lblSoldBy.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSoldBy.Location = new Point(650, 475);
            lblSoldBy.Name = "lblSoldBy";
            lblSoldBy.Size = new Size(66, 17);
            lblSoldBy.TabIndex = 13;
            lblSoldBy.Text = "Sold By : ";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.BackColor = Color.FromArgb(248, 250, 252);
            lblTotal.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(650, 515);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(126, 21);
            lblTotal.TabIndex = 14;
            lblTotal.Text = "Total Amount : ";
            // 
            // lblTotalAmount
            // 
            lblTotalAmount.AutoSize = true;
            lblTotalAmount.BackColor = Color.FromArgb(248, 250, 252);
            lblTotalAmount.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalAmount.ForeColor = Color.FromArgb(30, 58, 138);
            lblTotalAmount.Location = new Point(850, 515);
            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Size = new Size(48, 25);
            lblTotalAmount.TabIndex = 15;
            lblTotalAmount.Text = "0 Ks";
            // 
            // lblCashPaid
            // 
            lblCashPaid.AutoSize = true;
            lblCashPaid.BackColor = Color.FromArgb(248, 250, 252);
            lblCashPaid.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCashPaid.Location = new Point(650, 555);
            lblCashPaid.Name = "lblCashPaid";
            lblCashPaid.Size = new Size(108, 17);
            lblCashPaid.TabIndex = 16;
            lblCashPaid.Text = "Cash Paid (Ks) : ";
            // 
            // lblChangeLabel
            // 
            lblChangeLabel.AutoSize = true;
            lblChangeLabel.BackColor = Color.FromArgb(248, 250, 252);
            lblChangeLabel.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblChangeLabel.Location = new Point(945, 555);
            lblChangeLabel.Name = "lblChangeLabel";
            lblChangeLabel.Size = new Size(62, 17);
            lblChangeLabel.TabIndex = 17;
            lblChangeLabel.Text = "Change: ";
            // 
            // lblChange
            // 
            lblChange.AutoSize = true;
            lblChange.BackColor = Color.FromArgb(248, 250, 252);
            lblChange.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblChange.ForeColor = Color.FromArgb(13, 148, 136);
            lblChange.Location = new Point(1015, 555);
            lblChange.Name = "lblChange";
            lblChange.Size = new Size(43, 20);
            lblChange.TabIndex = 18;
            lblChange.Text = "0 Ks ";
            // 
            // txtCashPaid
            // 
            txtCashPaid.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCashPaid.Location = new Point(770, 552);
            txtCashPaid.Name = "txtCashPaid";
            txtCashPaid.Size = new Size(160, 27);
            txtCashPaid.TabIndex = 19;
            txtCashPaid.TextChanged += txtCashPaid_TextChanged;
            // 
            // btnCheckout
            // 
            btnCheckout.BorderColor = Color.FromArgb(220, 223, 230);
            btnCheckout.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            btnCheckout.DangerColor = Color.FromArgb(245, 108, 108);
            btnCheckout.DefaultColor = Color.FromArgb(255, 255, 255);
            btnCheckout.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCheckout.HoverTextColor = Color.FromArgb(48, 49, 51);
            btnCheckout.InfoColor = Color.FromArgb(144, 147, 153);
            btnCheckout.Location = new Point(650, 600);
            btnCheckout.Name = "btnCheckout";
            btnCheckout.PrimaryColor = Color.FromArgb(30, 58, 138);
            btnCheckout.Size = new Size(470, 52);
            btnCheckout.SuccessColor = Color.FromArgb(103, 194, 58);
            btnCheckout.TabIndex = 20;
            btnCheckout.Text = "CHECKOUT & PRINT RECEIPT";
            btnCheckout.TextColor = Color.White;
            btnCheckout.WarningColor = Color.FromArgb(230, 162, 60);
            btnCheckout.Click += btnCheckout_Click;
            // 
            // cmbSoldBy
            // 
            cmbSoldBy.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSoldBy.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbSoldBy.FormattingEnabled = true;
            cmbSoldBy.Location = new Point(750, 472);
            cmbSoldBy.Name = "cmbSoldBy";
            cmbSoldBy.Size = new Size(370, 25);
            cmbSoldBy.TabIndex = 21;
            // 
            // MainPosForm
            // 
            AutoScaleDimensions = new SizeF(8F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1314, 788);
            Controls.Add(cmbSoldBy);
            Controls.Add(btnCheckout);
            Controls.Add(txtCashPaid);
            Controls.Add(lblChange);
            Controls.Add(lblChangeLabel);
            Controls.Add(lblCashPaid);
            Controls.Add(lblTotalAmount);
            Controls.Add(lblTotal);
            Controls.Add(lblSoldBy);
            Controls.Add(lblCurrentReceipt);
            Controls.Add(btnRemoveItem);
            Controls.Add(dgvCart);
            Controls.Add(dgvProducts);
            Controls.Add(txtSearch);
            Controls.Add(lblInstruction);
            Controls.Add(lblSearchPart);
            Controls.Add(btnLogout);
            Controls.Add(btnNavReports);
            Controls.Add(btnNavAccounts);
            Controls.Add(btnNavStaff);
            Controls.Add(btnNavInventory);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            Name = "MainPosForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Moto Parts POS - Sales Counter";
            FormClosing += MainPosForm_FormClosing;
            Load += MainPosForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ReaLTaiizor.Controls.HopeButton btnNavInventory;
        private ReaLTaiizor.Controls.HopeButton btnNavStaff;
        private ReaLTaiizor.Controls.HopeButton btnNavAccounts;
        private ReaLTaiizor.Controls.HopeButton btnNavReports;
        private ReaLTaiizor.Controls.HopeButton btnLogout;
        private Label lblSearchPart;
        private Label lblInstruction;
        private TextBox txtSearch;
        private DataGridView dgvProducts;
        private DataGridView dgvCart;
        private ReaLTaiizor.Controls.HopeButton btnRemoveItem;
        private Label lblCurrentReceipt;
        private Label lblSoldBy;
        private Label lblTotal;
        private Label lblTotalAmount;
        private Label lblCashPaid;
        private Label lblChangeLabel;
        private Label lblChange;
        private TextBox txtCashPaid;
        private ReaLTaiizor.Controls.HopeButton btnCheckout;
        private ComboBox cmbSoldBy;
    }
}