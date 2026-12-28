namespace MotoPartsPOS
{
    partial class FinanceForm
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
            dgvCapital = new DataGridView();
            dgvExpenses = new DataGridView();
            lblCapital = new Label();
            lblPartnerName = new Label();
            lblInvestWithdraw = new Label();
            lblAmount = new Label();
            txtPartnerName = new TextBox();
            txtCapAmount = new TextBox();
            cmbCapType = new ComboBox();
            btnSaveCapital = new ReaLTaiizor.Controls.HopeButton();
            lblExpenses = new Label();
            lblExpenseType = new Label();
            lblSelectStaff = new Label();
            lblNote = new Label();
            lblAmount2 = new Label();
            txtExpDesc = new TextBox();
            txtExpAmount = new TextBox();
            cmbExpType = new ComboBox();
            cmbExpStaff = new ComboBox();
            btnSaveExpense = new ReaLTaiizor.Controls.HopeButton();
            btnBackupDB = new ReaLTaiizor.Controls.HopeButton();
            btnRestoreDB = new ReaLTaiizor.Controls.HopeButton();
            ((System.ComponentModel.ISupportInitialize)dgvCapital).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvExpenses).BeginInit();
            SuspendLayout();
            // 
            // dgvCapital
            // 
            dgvCapital.AllowUserToAddRows = false;
            dgvCapital.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCapital.BackgroundColor = Color.White;
            dgvCapital.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(30, 58, 138);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.75F);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(128, 128, 255);
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvCapital.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvCapital.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.75F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvCapital.DefaultCellStyle = dataGridViewCellStyle2;
            dgvCapital.EnableHeadersVisualStyles = false;
            dgvCapital.Location = new Point(30, 283);
            dgvCapital.Name = "dgvCapital";
            dgvCapital.ReadOnly = true;
            dgvCapital.RowHeadersVisible = false;
            dgvCapital.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCapital.Size = new Size(475, 397);
            dgvCapital.TabIndex = 10;
            // 
            // dgvExpenses
            // 
            dgvExpenses.AllowUserToAddRows = false;
            dgvExpenses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvExpenses.BackgroundColor = Color.White;
            dgvExpenses.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(30, 58, 138);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.75F);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(128, 128, 255);
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvExpenses.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvExpenses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Window;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9.75F);
            dataGridViewCellStyle4.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle4.SelectionForeColor = Color.Black;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvExpenses.DefaultCellStyle = dataGridViewCellStyle4;
            dgvExpenses.EnableHeadersVisualStyles = false;
            dgvExpenses.Location = new Point(540, 283);
            dgvExpenses.Name = "dgvExpenses";
            dgvExpenses.ReadOnly = true;
            dgvExpenses.RowHeadersVisible = false;
            dgvExpenses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvExpenses.Size = new Size(554, 397);
            dgvExpenses.TabIndex = 11;
            // 
            // lblCapital
            // 
            lblCapital.AutoSize = true;
            lblCapital.BackColor = Color.FromArgb(248, 250, 252);
            lblCapital.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCapital.ForeColor = Color.FromArgb(30, 58, 138);
            lblCapital.Location = new Point(30, 91);
            lblCapital.Name = "lblCapital";
            lblCapital.Size = new Size(115, 20);
            lblCapital.TabIndex = 12;
            lblCapital.Text = "Capital (ရင်းနှီးငွေ)";
            // 
            // lblPartnerName
            // 
            lblPartnerName.AutoSize = true;
            lblPartnerName.BackColor = Color.FromArgb(248, 250, 252);
            lblPartnerName.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblPartnerName.Location = new Point(30, 130);
            lblPartnerName.Name = "lblPartnerName";
            lblPartnerName.Size = new Size(93, 17);
            lblPartnerName.TabIndex = 13;
            lblPartnerName.Text = "Partner Name";
            // 
            // lblInvestWithdraw
            // 
            lblInvestWithdraw.AutoSize = true;
            lblInvestWithdraw.BackColor = Color.FromArgb(248, 250, 252);
            lblInvestWithdraw.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblInvestWithdraw.Location = new Point(275, 130);
            lblInvestWithdraw.Name = "lblInvestWithdraw";
            lblInvestWithdraw.Size = new Size(119, 17);
            lblInvestWithdraw.TabIndex = 14;
            lblInvestWithdraw.Text = "Invest / Withdraw";
            // 
            // lblAmount
            // 
            lblAmount.AutoSize = true;
            lblAmount.BackColor = Color.FromArgb(248, 250, 252);
            lblAmount.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblAmount.Location = new Point(30, 204);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new Size(86, 17);
            lblAmount.TabIndex = 15;
            lblAmount.Text = "Amount (Ks)";
            // 
            // txtPartnerName
            // 
            txtPartnerName.Font = new Font("Segoe UI", 9.75F);
            txtPartnerName.Location = new Point(30, 156);
            txtPartnerName.Name = "txtPartnerName";
            txtPartnerName.Size = new Size(230, 25);
            txtPartnerName.TabIndex = 16;
            txtPartnerName.TextChanged += txtPartnerName_TextChanged;
            // 
            // txtCapAmount
            // 
            txtCapAmount.Font = new Font("Segoe UI", 9.75F);
            txtCapAmount.Location = new Point(30, 230);
            txtCapAmount.Name = "txtCapAmount";
            txtCapAmount.Size = new Size(230, 25);
            txtCapAmount.TabIndex = 17;
            // 
            // cmbCapType
            // 
            cmbCapType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCapType.Font = new Font("Segoe UI", 9.75F);
            cmbCapType.FormattingEnabled = true;
            cmbCapType.Items.AddRange(new object[] { "Invest", "Withdraw", "Profit Payout " });
            cmbCapType.Location = new Point(275, 156);
            cmbCapType.Name = "cmbCapType";
            cmbCapType.Size = new Size(230, 25);
            cmbCapType.TabIndex = 18;
            cmbCapType.SelectedIndexChanged += cmbCapType_SelectedIndexChanged;
            // 
            // btnSaveCapital
            // 
            btnSaveCapital.BorderColor = Color.FromArgb(220, 223, 230);
            btnSaveCapital.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            btnSaveCapital.DangerColor = Color.FromArgb(245, 108, 108);
            btnSaveCapital.DefaultColor = Color.FromArgb(255, 255, 255);
            btnSaveCapital.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSaveCapital.HoverTextColor = Color.FromArgb(48, 49, 51);
            btnSaveCapital.InfoColor = Color.FromArgb(144, 147, 153);
            btnSaveCapital.Location = new Point(275, 227);
            btnSaveCapital.Name = "btnSaveCapital";
            btnSaveCapital.PrimaryColor = Color.FromArgb(13, 148, 136);
            btnSaveCapital.Size = new Size(230, 40);
            btnSaveCapital.SuccessColor = Color.FromArgb(103, 194, 58);
            btnSaveCapital.TabIndex = 19;
            btnSaveCapital.Text = "Save Capital";
            btnSaveCapital.TextColor = Color.White;
            btnSaveCapital.WarningColor = Color.FromArgb(230, 162, 60);
            btnSaveCapital.Click += btnSaveCapital_Click;
            // 
            // lblExpenses
            // 
            lblExpenses.AutoSize = true;
            lblExpenses.BackColor = Color.FromArgb(248, 250, 252);
            lblExpenses.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblExpenses.ForeColor = Color.FromArgb(225, 29, 72);
            lblExpenses.Location = new Point(540, 91);
            lblExpenses.Name = "lblExpenses";
            lblExpenses.Size = new Size(220, 20);
            lblExpenses.TabIndex = 20;
            lblExpenses.Text = "EXPENSES & SALARY (ကုန်ကျစရိတ်)";
            // 
            // lblExpenseType
            // 
            lblExpenseType.AutoSize = true;
            lblExpenseType.BackColor = Color.FromArgb(248, 250, 252);
            lblExpenseType.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblExpenseType.Location = new Point(540, 130);
            lblExpenseType.Name = "lblExpenseType";
            lblExpenseType.Size = new Size(209, 17);
            lblExpenseType.TabIndex = 21;
            lblExpenseType.Text = "Expense Type (ရွေးရန် သို့မဟုတ် စာရိုက်ရန်)";
            // 
            // lblSelectStaff
            // 
            lblSelectStaff.AutoSize = true;
            lblSelectStaff.BackColor = Color.FromArgb(248, 250, 252);
            lblSelectStaff.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblSelectStaff.Location = new Point(805, 130);
            lblSelectStaff.Name = "lblSelectStaff";
            lblSelectStaff.Size = new Size(171, 17);
            lblSelectStaff.TabIndex = 22;
            lblSelectStaff.Text = "Select Staff (လစာပေးလျှင် ရွေးရန်)";
            // 
            // lblNote
            // 
            lblNote.AutoSize = true;
            lblNote.BackColor = Color.FromArgb(248, 250, 252);
            lblNote.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNote.Location = new Point(750, 204);
            lblNote.Name = "lblNote";
            lblNote.Size = new Size(86, 17);
            lblNote.TabIndex = 23;
            lblNote.Text = "Amount (Ks)";
            // 
            // lblAmount2
            // 
            lblAmount2.AutoSize = true;
            lblAmount2.BackColor = Color.FromArgb(248, 250, 252);
            lblAmount2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblAmount2.Location = new Point(540, 204);
            lblAmount2.Name = "lblAmount2";
            lblAmount2.Size = new Size(165, 17);
            lblAmount2.TabIndex = 24;
            lblAmount2.Text = "Description / Bonus Note";
            // 
            // txtExpDesc
            // 
            txtExpDesc.Font = new Font("Segoe UI", 9.75F);
            txtExpDesc.Location = new Point(540, 230);
            txtExpDesc.Name = "txtExpDesc";
            txtExpDesc.Size = new Size(200, 25);
            txtExpDesc.TabIndex = 25;
            // 
            // txtExpAmount
            // 
            txtExpAmount.Font = new Font("Segoe UI", 9.75F);
            txtExpAmount.Location = new Point(750, 230);
            txtExpAmount.Name = "txtExpAmount";
            txtExpAmount.Size = new Size(150, 25);
            txtExpAmount.TabIndex = 26;
            // 
            // cmbExpType
            // 
            cmbExpType.Font = new Font("Segoe UI", 9.75F);
            cmbExpType.FormattingEnabled = true;
            cmbExpType.Items.AddRange(new object[] { "Staff Salary & Bonus", "Shop Rent", "Electricity Bill", "General Expense" });
            cmbExpType.Location = new Point(540, 156);
            cmbExpType.Name = "cmbExpType";
            cmbExpType.Size = new Size(250, 25);
            cmbExpType.TabIndex = 27;
            cmbExpType.SelectedIndexChanged += cmbExpType_SelectedIndexChanged;
            // 
            // cmbExpStaff
            // 
            cmbExpStaff.Font = new Font("Segoe UI", 9.75F);
            cmbExpStaff.FormattingEnabled = true;
            cmbExpStaff.Location = new Point(805, 156);
            cmbExpStaff.Name = "cmbExpStaff";
            cmbExpStaff.Size = new Size(260, 25);
            cmbExpStaff.TabIndex = 28;
            // 
            // btnSaveExpense
            // 
            btnSaveExpense.BorderColor = Color.FromArgb(220, 223, 230);
            btnSaveExpense.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            btnSaveExpense.DangerColor = Color.FromArgb(245, 108, 108);
            btnSaveExpense.DefaultColor = Color.FromArgb(255, 255, 255);
            btnSaveExpense.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSaveExpense.HoverTextColor = Color.FromArgb(48, 49, 51);
            btnSaveExpense.InfoColor = Color.FromArgb(144, 147, 153);
            btnSaveExpense.Location = new Point(910, 227);
            btnSaveExpense.Name = "btnSaveExpense";
            btnSaveExpense.PrimaryColor = Color.FromArgb(30, 58, 138);
            btnSaveExpense.Size = new Size(155, 40);
            btnSaveExpense.SuccessColor = Color.FromArgb(103, 194, 58);
            btnSaveExpense.TabIndex = 29;
            btnSaveExpense.Text = "Save Expense";
            btnSaveExpense.TextColor = Color.White;
            btnSaveExpense.WarningColor = Color.FromArgb(230, 162, 60);
            btnSaveExpense.Click += btnSaveExpense_Click;
            // 
            // btnBackupDB
            // 
            btnBackupDB.BorderColor = Color.FromArgb(220, 223, 230);
            btnBackupDB.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            btnBackupDB.DangerColor = Color.FromArgb(245, 108, 108);
            btnBackupDB.DefaultColor = Color.FromArgb(255, 255, 255);
            btnBackupDB.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBackupDB.HoverTextColor = Color.FromArgb(48, 49, 51);
            btnBackupDB.InfoColor = Color.FromArgb(144, 147, 153);
            btnBackupDB.Location = new Point(815, 685);
            btnBackupDB.Name = "btnBackupDB";
            btnBackupDB.PrimaryColor = Color.FromArgb(13, 148, 136);
            btnBackupDB.Size = new Size(120, 34);
            btnBackupDB.SuccessColor = Color.FromArgb(103, 194, 58);
            btnBackupDB.TabIndex = 30;
            btnBackupDB.Text = "Backup DB";
            btnBackupDB.TextColor = Color.White;
            btnBackupDB.WarningColor = Color.FromArgb(230, 162, 60);
            btnBackupDB.Click += btnBackupDB_Click;
            // 
            // btnRestoreDB
            // 
            btnRestoreDB.BorderColor = Color.FromArgb(220, 223, 230);
            btnRestoreDB.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            btnRestoreDB.DangerColor = Color.FromArgb(245, 108, 108);
            btnRestoreDB.DefaultColor = Color.FromArgb(255, 255, 255);
            btnRestoreDB.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRestoreDB.HoverTextColor = Color.FromArgb(48, 49, 51);
            btnRestoreDB.InfoColor = Color.FromArgb(144, 147, 153);
            btnRestoreDB.Location = new Point(945, 685);
            btnRestoreDB.Name = "btnRestoreDB";
            btnRestoreDB.PrimaryColor = Color.FromArgb(225, 29, 72);
            btnRestoreDB.Size = new Size(120, 34);
            btnRestoreDB.SuccessColor = Color.FromArgb(103, 194, 58);
            btnRestoreDB.TabIndex = 31;
            btnRestoreDB.Text = "Restore DB";
            btnRestoreDB.TextColor = Color.White;
            btnRestoreDB.WarningColor = Color.FromArgb(230, 162, 60);
            btnRestoreDB.Click += btnRestoreDB_Click;
            // 
            // FinanceForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(1100, 788);
            Controls.Add(btnRestoreDB);
            Controls.Add(btnBackupDB);
            Controls.Add(btnSaveExpense);
            Controls.Add(cmbExpStaff);
            Controls.Add(cmbExpType);
            Controls.Add(txtExpAmount);
            Controls.Add(txtExpDesc);
            Controls.Add(lblAmount2);
            Controls.Add(lblNote);
            Controls.Add(lblSelectStaff);
            Controls.Add(lblExpenseType);
            Controls.Add(lblExpenses);
            Controls.Add(btnSaveCapital);
            Controls.Add(cmbCapType);
            Controls.Add(txtCapAmount);
            Controls.Add(txtPartnerName);
            Controls.Add(lblAmount);
            Controls.Add(lblInvestWithdraw);
            Controls.Add(lblPartnerName);
            Controls.Add(lblCapital);
            Controls.Add(dgvExpenses);
            Controls.Add(dgvCapital);
            Font = new Font("Segoe UI", 9.75F);
            Name = "FinanceForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Capital & Expenses Management";
            Load += FinanceForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCapital).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvExpenses).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private DataGridView dgvCapital;
        private DataGridView dgvExpenses;
        private Label lblCapital;
        private Label lblPartnerName;
        private Label lblInvestWithdraw;
        private Label lblAmount;
        private TextBox txtPartnerName;
        private TextBox txtCapAmount;
        private ComboBox cmbCapType;
        private ReaLTaiizor.Controls.HopeButton btnSaveCapital;
        private Label lblExpenses;
        private Label lblExpenseType;
        private Label lblSelectStaff;
        private Label lblNote;
        private Label lblAmount2;
        private TextBox txtExpDesc;
        private TextBox txtExpAmount;
        private ComboBox cmbExpType;
        private ComboBox cmbExpStaff;
        private ReaLTaiizor.Controls.HopeButton btnSaveExpense;
        private ReaLTaiizor.Controls.HopeButton btnBackupDB;
        private ReaLTaiizor.Controls.HopeButton btnRestoreDB;
    }
}