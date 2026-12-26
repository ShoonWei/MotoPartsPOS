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
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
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
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(30, 58, 138);
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle5.ForeColor = Color.White;
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(128, 128, 255);
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            dgvCapital.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dgvCapital.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = SystemColors.Window;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle6.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle6.SelectionForeColor = Color.Black;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dgvCapital.DefaultCellStyle = dataGridViewCellStyle6;
            dgvCapital.EnableHeadersVisualStyles = false;
            dgvCapital.Location = new Point(30, 250);
            dgvCapital.Name = "dgvCapital";
            dgvCapital.ReadOnly = true;
            dgvCapital.RowHeadersVisible = false;
            dgvCapital.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCapital.Size = new Size(475, 350);
            dgvCapital.TabIndex = 10;
            // 
            // dgvExpenses
            // 
            dgvExpenses.AllowUserToAddRows = false;
            dgvExpenses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvExpenses.BackgroundColor = Color.White;
            dgvExpenses.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = Color.FromArgb(30, 58, 138);
            dataGridViewCellStyle7.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle7.ForeColor = Color.White;
            dataGridViewCellStyle7.SelectionBackColor = Color.FromArgb(128, 128, 255);
            dataGridViewCellStyle7.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = DataGridViewTriState.True;
            dgvExpenses.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            dgvExpenses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = SystemColors.Window;
            dataGridViewCellStyle8.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle8.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle8.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle8.SelectionForeColor = Color.Black;
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.False;
            dgvExpenses.DefaultCellStyle = dataGridViewCellStyle8;
            dgvExpenses.EnableHeadersVisualStyles = false;
            dgvExpenses.Location = new Point(540, 250);
            dgvExpenses.Name = "dgvExpenses";
            dgvExpenses.ReadOnly = true;
            dgvExpenses.RowHeadersVisible = false;
            dgvExpenses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvExpenses.Size = new Size(525, 350);
            dgvExpenses.TabIndex = 11;
            // 
            // lblCapital
            // 
            lblCapital.AutoSize = true;
            lblCapital.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCapital.ForeColor = Color.FromArgb(30, 58, 138);
            lblCapital.Location = new Point(30, 80);
            lblCapital.Name = "lblCapital";
            lblCapital.Size = new Size(115, 20);
            lblCapital.TabIndex = 12;
            lblCapital.Text = "Capital (ရင်းနှီးငွေ)";
            // 
            // lblPartnerName
            // 
            lblPartnerName.AutoSize = true;
            lblPartnerName.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblPartnerName.Location = new Point(30, 115);
            lblPartnerName.Name = "lblPartnerName";
            lblPartnerName.Size = new Size(93, 17);
            lblPartnerName.TabIndex = 13;
            lblPartnerName.Text = "Partner Name";
            // 
            // lblInvestWithdraw
            // 
            lblInvestWithdraw.AutoSize = true;
            lblInvestWithdraw.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblInvestWithdraw.Location = new Point(275, 115);
            lblInvestWithdraw.Name = "lblInvestWithdraw";
            lblInvestWithdraw.Size = new Size(119, 17);
            lblInvestWithdraw.TabIndex = 14;
            lblInvestWithdraw.Text = "Invest / Withdraw";
            // 
            // lblAmount
            // 
            lblAmount.AutoSize = true;
            lblAmount.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblAmount.Location = new Point(30, 180);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new Size(86, 17);
            lblAmount.TabIndex = 15;
            lblAmount.Text = "Amount (Ks)";
            // 
            // txtPartnerName
            // 
            txtPartnerName.Font = new Font("Segoe UI", 9.75F);
            txtPartnerName.Location = new Point(30, 138);
            txtPartnerName.Name = "txtPartnerName";
            txtPartnerName.Size = new Size(230, 25);
            txtPartnerName.TabIndex = 16;
            // 
            // txtCapAmount
            // 
            txtCapAmount.Font = new Font("Segoe UI", 9.75F);
            txtCapAmount.Location = new Point(30, 203);
            txtCapAmount.Name = "txtCapAmount";
            txtCapAmount.Size = new Size(230, 25);
            txtCapAmount.TabIndex = 17;
            // 
            // cmbCapType
            // 
            cmbCapType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCapType.Font = new Font("Segoe UI", 9.75F);
            cmbCapType.FormattingEnabled = true;
            cmbCapType.Items.AddRange(new object[] { "Invest", "Withdraw" });
            cmbCapType.Location = new Point(275, 138);
            cmbCapType.Name = "cmbCapType";
            cmbCapType.Size = new Size(230, 25);
            cmbCapType.TabIndex = 18;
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
            btnSaveCapital.Location = new Point(275, 200);
            btnSaveCapital.Name = "btnSaveCapital";
            btnSaveCapital.PrimaryColor = Color.FromArgb(13, 148, 136);
            btnSaveCapital.Size = new Size(230, 35);
            btnSaveCapital.SuccessColor = Color.FromArgb(103, 194, 58);
            btnSaveCapital.TabIndex = 19;
            btnSaveCapital.Text = "Save Capital";
            btnSaveCapital.TextColor = Color.White;
            btnSaveCapital.WarningColor = Color.FromArgb(230, 162, 60);
            // 
            // FinanceForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 650);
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
    }
}