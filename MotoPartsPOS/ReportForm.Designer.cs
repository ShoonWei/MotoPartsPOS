namespace MotoPartsPOS
{
    partial class ReportForm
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
            lblFrom = new Label();
            lblTo = new Label();
            lblReport = new Label();
            dtpFrom = new DateTimePicker();
            dtpTo = new DateTimePicker();
            cmbReportType = new ComboBox();
            btnGenerate = new ReaLTaiizor.Controls.HopeButton();
            btnExportExcel = new ReaLTaiizor.Controls.HopeButton();
            btnSavePrint = new ReaLTaiizor.Controls.HopeButton();
            btnLogout = new ReaLTaiizor.Controls.HopeButton();
            pnlProfitLoss = new Panel();
            lblNetProfit = new Label();
            lblExpenses = new Label();
            lblGrossProfit = new Label();
            lblCostOfSales = new Label();
            lblTotalSales = new Label();
            lblWholesaleSales = new Label();
            lblRetailSales = new Label();
            lblplSummary = new Label();
            pnlBalance = new Panel();
            label1 = new Label();
            btnPayProfit = new ReaLTaiizor.Controls.HopeButton();
            lblCashBalance = new Label();
            lblProfitPaidOut = new Label();
            lblStockValue = new Label();
            lblTotalCapital = new Label();
            lblCCBalance = new Label();
            dgvReport = new DataGridView();
            pnlProfitLoss.SuspendLayout();
            pnlBalance.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReport).BeginInit();
            SuspendLayout();
            // 
            // lblFrom
            // 
            lblFrom.AutoSize = true;
            lblFrom.BackColor = Color.FromArgb(248, 250, 252);
            lblFrom.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblFrom.Location = new Point(25, 80);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(52, 17);
            lblFrom.TabIndex = 0;
            lblFrom.Text = "From : ";
            // 
            // lblTo
            // 
            lblTo.AutoSize = true;
            lblTo.BackColor = Color.FromArgb(248, 250, 252);
            lblTo.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblTo.Location = new Point(225, 80);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(35, 17);
            lblTo.TabIndex = 1;
            lblTo.Text = "To : ";
            // 
            // lblReport
            // 
            lblReport.AutoSize = true;
            lblReport.BackColor = Color.FromArgb(248, 250, 252);
            lblReport.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblReport.Location = new Point(410, 80);
            lblReport.Name = "lblReport";
            lblReport.Size = new Size(61, 17);
            lblReport.TabIndex = 2;
            lblReport.Text = "Report : ";
            // 
            // dtpFrom
            // 
            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpFrom.Location = new Point(75, 77);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(140, 25);
            dtpFrom.TabIndex = 3;
            // 
            // dtpTo
            // 
            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Location = new Point(257, 77);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(140, 25);
            dtpTo.TabIndex = 4;
            // 
            // cmbReportType
            // 
            cmbReportType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbReportType.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbReportType.FormattingEnabled = true;
            cmbReportType.Items.AddRange(new object[] { "Partner Profit Share", "Retail Sales", "Wholesale Sales", "Purchase History", "Expenses & Salary", "Capital History", "Profit Payout History " });
            cmbReportType.Location = new Point(470, 77);
            cmbReportType.Name = "cmbReportType";
            cmbReportType.Size = new Size(220, 25);
            cmbReportType.TabIndex = 5;
            // 
            // btnGenerate
            // 
            btnGenerate.BorderColor = Color.FromArgb(220, 223, 230);
            btnGenerate.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            btnGenerate.DangerColor = Color.FromArgb(245, 108, 108);
            btnGenerate.DefaultColor = Color.FromArgb(255, 255, 255);
            btnGenerate.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnGenerate.HoverTextColor = Color.FromArgb(48, 49, 51);
            btnGenerate.InfoColor = Color.FromArgb(144, 147, 153);
            btnGenerate.Location = new Point(700, 74);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.PrimaryColor = Color.FromArgb(30, 58, 138);
            btnGenerate.Size = new Size(85, 34);
            btnGenerate.SuccessColor = Color.FromArgb(103, 194, 58);
            btnGenerate.TabIndex = 6;
            btnGenerate.Text = "Show";
            btnGenerate.TextColor = Color.White;
            btnGenerate.WarningColor = Color.FromArgb(230, 162, 60);
            btnGenerate.Click += btnGenerate_Click;
            // 
            // btnExportExcel
            // 
            btnExportExcel.BorderColor = Color.FromArgb(220, 223, 230);
            btnExportExcel.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            btnExportExcel.DangerColor = Color.FromArgb(245, 108, 108);
            btnExportExcel.DefaultColor = Color.FromArgb(255, 255, 255);
            btnExportExcel.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnExportExcel.HoverTextColor = Color.FromArgb(48, 49, 51);
            btnExportExcel.InfoColor = Color.FromArgb(144, 147, 153);
            btnExportExcel.Location = new Point(795, 74);
            btnExportExcel.Name = "btnExportExcel";
            btnExportExcel.PrimaryColor = Color.FromArgb(13, 148, 136);
            btnExportExcel.Size = new Size(140, 34);
            btnExportExcel.SuccessColor = Color.FromArgb(103, 194, 58);
            btnExportExcel.TabIndex = 7;
            btnExportExcel.Text = "Export All (Excel) ";
            btnExportExcel.TextColor = Color.White;
            btnExportExcel.WarningColor = Color.FromArgb(230, 162, 60);
            btnExportExcel.Click += btnExportExcel_Click;
            // 
            // btnSavePrint
            // 
            btnSavePrint.BorderColor = Color.FromArgb(220, 223, 230);
            btnSavePrint.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            btnSavePrint.DangerColor = Color.FromArgb(245, 108, 108);
            btnSavePrint.DefaultColor = Color.FromArgb(255, 255, 255);
            btnSavePrint.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnSavePrint.HoverTextColor = Color.FromArgb(48, 49, 51);
            btnSavePrint.InfoColor = Color.FromArgb(144, 147, 153);
            btnSavePrint.Location = new Point(945, 74);
            btnSavePrint.Name = "btnSavePrint";
            btnSavePrint.PrimaryColor = Color.FromArgb(30, 58, 138);
            btnSavePrint.Size = new Size(110, 34);
            btnSavePrint.SuccessColor = Color.FromArgb(103, 194, 58);
            btnSavePrint.TabIndex = 8;
            btnSavePrint.Text = "Print / Image ";
            btnSavePrint.TextColor = Color.White;
            btnSavePrint.WarningColor = Color.FromArgb(230, 162, 60);
            btnSavePrint.Click += btnSavePrint_Click;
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
            btnLogout.Location = new Point(1065, 74);
            btnLogout.Name = "btnLogout";
            btnLogout.PrimaryColor = Color.FromArgb(225, 29, 72);
            btnLogout.Size = new Size(65, 34);
            btnLogout.SuccessColor = Color.FromArgb(103, 194, 58);
            btnLogout.TabIndex = 9;
            btnLogout.Text = "Logout";
            btnLogout.TextColor = Color.White;
            btnLogout.WarningColor = Color.FromArgb(230, 162, 60);
            btnLogout.Click += btnLogout_Click;
            // 
            // pnlProfitLoss
            // 
            pnlProfitLoss.BackColor = Color.FromArgb(248, 250, 252);
            pnlProfitLoss.BorderStyle = BorderStyle.FixedSingle;
            pnlProfitLoss.Controls.Add(lblNetProfit);
            pnlProfitLoss.Controls.Add(lblExpenses);
            pnlProfitLoss.Controls.Add(lblGrossProfit);
            pnlProfitLoss.Controls.Add(lblCostOfSales);
            pnlProfitLoss.Controls.Add(lblTotalSales);
            pnlProfitLoss.Controls.Add(lblWholesaleSales);
            pnlProfitLoss.Controls.Add(lblRetailSales);
            pnlProfitLoss.Controls.Add(lblplSummary);
            pnlProfitLoss.Location = new Point(25, 125);
            pnlProfitLoss.Name = "pnlProfitLoss";
            pnlProfitLoss.Size = new Size(540, 210);
            pnlProfitLoss.TabIndex = 10;
            // 
            // lblNetProfit
            // 
            lblNetProfit.AutoSize = true;
            lblNetProfit.BackColor = Color.FromArgb(248, 250, 252);
            lblNetProfit.Font = new Font("Segoe UI", 12.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNetProfit.ForeColor = Color.FromArgb(30, 58, 138);
            lblNetProfit.Location = new Point(15, 145);
            lblNetProfit.Name = "lblNetProfit";
            lblNetProfit.Size = new Size(153, 23);
            lblNetProfit.TabIndex = 7;
            lblNetProfit.Text = "NET PROFIT : 0 Ks";
            // 
            // lblExpenses
            // 
            lblExpenses.AutoSize = true;
            lblExpenses.BackColor = Color.FromArgb(248, 250, 252);
            lblExpenses.ForeColor = Color.FromArgb(225, 29, 72);
            lblExpenses.Location = new Point(270, 102);
            lblExpenses.Name = "lblExpenses";
            lblExpenses.Size = new Size(101, 17);
            lblExpenses.TabIndex = 6;
            lblExpenses.Text = "Expenses : 0 Ks";
            // 
            // lblGrossProfit
            // 
            lblGrossProfit.AutoSize = true;
            lblGrossProfit.BackColor = Color.FromArgb(248, 250, 252);
            lblGrossProfit.ForeColor = Color.FromArgb(13, 148, 136);
            lblGrossProfit.Location = new Point(15, 102);
            lblGrossProfit.Name = "lblGrossProfit";
            lblGrossProfit.Size = new Size(118, 17);
            lblGrossProfit.TabIndex = 5;
            lblGrossProfit.Text = "Gross Profit : 0 Ks";
            // 
            // lblCostOfSales
            // 
            lblCostOfSales.AutoSize = true;
            lblCostOfSales.BackColor = Color.FromArgb(248, 250, 252);
            lblCostOfSales.Location = new Point(270, 72);
            lblCostOfSales.Name = "lblCostOfSales";
            lblCostOfSales.Size = new Size(124, 17);
            lblCostOfSales.TabIndex = 4;
            lblCostOfSales.Text = "Cost of Sales : 0 Ks";
            // 
            // lblTotalSales
            // 
            lblTotalSales.AutoSize = true;
            lblTotalSales.BackColor = Color.FromArgb(248, 250, 252);
            lblTotalSales.Location = new Point(15, 72);
            lblTotalSales.Name = "lblTotalSales";
            lblTotalSales.Size = new Size(111, 17);
            lblTotalSales.TabIndex = 3;
            lblTotalSales.Text = "Total Sales : 0 Ks";
            // 
            // lblWholesaleSales
            // 
            lblWholesaleSales.AutoSize = true;
            lblWholesaleSales.BackColor = Color.FromArgb(248, 250, 252);
            lblWholesaleSales.Location = new Point(270, 42);
            lblWholesaleSales.Name = "lblWholesaleSales";
            lblWholesaleSales.Size = new Size(144, 17);
            lblWholesaleSales.TabIndex = 2;
            lblWholesaleSales.Text = "Wholesale Sales : 0 Ks";
            // 
            // lblRetailSales
            // 
            lblRetailSales.AutoSize = true;
            lblRetailSales.BackColor = Color.FromArgb(248, 250, 252);
            lblRetailSales.Location = new Point(15, 42);
            lblRetailSales.Name = "lblRetailSales";
            lblRetailSales.Size = new Size(115, 17);
            lblRetailSales.TabIndex = 1;
            lblRetailSales.Text = "Retail Sales : 0 Ks";
            // 
            // lblplSummary
            // 
            lblplSummary.AutoSize = true;
            lblplSummary.BackColor = Color.FromArgb(248, 250, 252);
            lblplSummary.ForeColor = Color.FromArgb(30, 58, 138);
            lblplSummary.Location = new Point(15, 12);
            lblplSummary.Name = "lblplSummary";
            lblplSummary.Size = new Size(161, 17);
            lblplSummary.TabIndex = 0;
            lblplSummary.Text = "PROFIT & LOSS SUMMARY";
            // 
            // pnlBalance
            // 
            pnlBalance.BackColor = Color.White;
            pnlBalance.BorderStyle = BorderStyle.FixedSingle;
            pnlBalance.Controls.Add(label1);
            pnlBalance.Controls.Add(btnPayProfit);
            pnlBalance.Controls.Add(lblCashBalance);
            pnlBalance.Controls.Add(lblProfitPaidOut);
            pnlBalance.Controls.Add(lblStockValue);
            pnlBalance.Controls.Add(lblTotalCapital);
            pnlBalance.Controls.Add(lblCCBalance);
            pnlBalance.Location = new Point(585, 125);
            pnlBalance.Name = "pnlBalance";
            pnlBalance.Size = new Size(545, 210);
            pnlBalance.TabIndex = 11;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 8.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Gray;
            label1.Location = new Point(409, 120);
            label1.Name = "label1";
            label1.Size = new Size(100, 13);
            label1.TabIndex = 8;
            label1.Text = "(အမြတ်ဝေစု ထုတ်ပေးမည်) ";
            // 
            // btnPayProfit
            // 
            btnPayProfit.BorderColor = Color.FromArgb(220, 223, 230);
            btnPayProfit.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            btnPayProfit.DangerColor = Color.FromArgb(245, 108, 108);
            btnPayProfit.DefaultColor = Color.FromArgb(255, 255, 255);
            btnPayProfit.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnPayProfit.HoverTextColor = Color.FromArgb(48, 49, 51);
            btnPayProfit.InfoColor = Color.FromArgb(144, 147, 153);
            btnPayProfit.Location = new Point(15, 140);
            btnPayProfit.Name = "btnPayProfit";
            btnPayProfit.PrimaryColor = Color.FromArgb(13, 148, 136);
            btnPayProfit.Size = new Size(510, 42);
            btnPayProfit.SuccessColor = Color.FromArgb(103, 194, 58);
            btnPayProfit.TabIndex = 7;
            btnPayProfit.Text = "Record Profit Payout ";
            btnPayProfit.TextColor = Color.White;
            btnPayProfit.WarningColor = Color.FromArgb(230, 162, 60);
            btnPayProfit.Click += btnPayProfit_Click;
            // 
            // lblCashBalance
            // 
            lblCashBalance.AutoSize = true;
            lblCashBalance.BackColor = Color.FromArgb(248, 250, 252);
            lblCashBalance.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblCashBalance.ForeColor = Color.FromArgb(13, 148, 136);
            lblCashBalance.Location = new Point(275, 72);
            lblCashBalance.Name = "lblCashBalance";
            lblCashBalance.Size = new Size(125, 17);
            lblCashBalance.TabIndex = 4;
            lblCashBalance.Text = "Cash Balance : 0 Ks";
            // 
            // lblProfitPaidOut
            // 
            lblProfitPaidOut.AutoSize = true;
            lblProfitPaidOut.BackColor = Color.FromArgb(248, 250, 252);
            lblProfitPaidOut.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblProfitPaidOut.Location = new Point(15, 72);
            lblProfitPaidOut.Name = "lblProfitPaidOut";
            lblProfitPaidOut.Size = new Size(138, 17);
            lblProfitPaidOut.TabIndex = 3;
            lblProfitPaidOut.Text = "Profit Paid Out : 0 Ks";
            // 
            // lblStockValue
            // 
            lblStockValue.AutoSize = true;
            lblStockValue.BackColor = Color.FromArgb(248, 250, 252);
            lblStockValue.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblStockValue.Location = new Point(275, 42);
            lblStockValue.Name = "lblStockValue";
            lblStockValue.Size = new Size(120, 17);
            lblStockValue.TabIndex = 2;
            lblStockValue.Text = "Sotck Value : 0 Ks ";
            // 
            // lblTotalCapital
            // 
            lblTotalCapital.AutoSize = true;
            lblTotalCapital.BackColor = Color.FromArgb(248, 250, 252);
            lblTotalCapital.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblTotalCapital.Location = new Point(15, 42);
            lblTotalCapital.Name = "lblTotalCapital";
            lblTotalCapital.Size = new Size(123, 17);
            lblTotalCapital.TabIndex = 1;
            lblTotalCapital.Text = "Total Capital : 0 Ks";
            // 
            // lblCCBalance
            // 
            lblCCBalance.AutoSize = true;
            lblCCBalance.BackColor = Color.FromArgb(248, 250, 252);
            lblCCBalance.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblCCBalance.ForeColor = Color.FromArgb(30, 58, 138);
            lblCCBalance.Location = new Point(15, 12);
            lblCCBalance.Name = "lblCCBalance";
            lblCCBalance.Size = new Size(164, 17);
            lblCCBalance.TabIndex = 0;
            lblCCBalance.Text = "CAPITAL & CASH BALANCE";
            // 
            // dgvReport
            // 
            dgvReport.AllowUserToAddRows = false;
            dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReport.BackgroundColor = Color.White;
            dgvReport.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(30, 58, 138);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(128, 128, 255);
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvReport.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvReport.DefaultCellStyle = dataGridViewCellStyle2;
            dgvReport.EnableHeadersVisualStyles = false;
            dgvReport.Location = new Point(25, 350);
            dgvReport.Name = "dgvReport";
            dgvReport.ReadOnly = true;
            dgvReport.RowHeadersVisible = false;
            dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReport.Size = new Size(1105, 340);
            dgvReport.TabIndex = 12;
            // 
            // ReportForm
            // 
            AutoScaleDimensions = new SizeF(8F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1314, 788);
            Controls.Add(dgvReport);
            Controls.Add(pnlBalance);
            Controls.Add(pnlProfitLoss);
            Controls.Add(btnLogout);
            Controls.Add(btnSavePrint);
            Controls.Add(btnExportExcel);
            Controls.Add(btnGenerate);
            Controls.Add(cmbReportType);
            Controls.Add(dtpTo);
            Controls.Add(dtpFrom);
            Controls.Add(lblReport);
            Controls.Add(lblTo);
            Controls.Add(lblFrom);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            Name = "ReportForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Financial Reports & Partner Profit Share ";
            FormClosing += ReportForm_FormClosing;
            Load += ReportForm_Load;
            pnlProfitLoss.ResumeLayout(false);
            pnlProfitLoss.PerformLayout();
            pnlBalance.ResumeLayout(false);
            pnlBalance.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReport).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFrom;
        private Label lblTo;
        private Label lblReport;
        private DateTimePicker dtpFrom;
        private DateTimePicker dtpTo;
        private ComboBox cmbReportType;
        private ReaLTaiizor.Controls.HopeButton btnGenerate;
        //private ReaLTaiizor.Controls.HopeButton btnPayProfit;
        private ReaLTaiizor.Controls.HopeButton btnExportExcel;
        private ReaLTaiizor.Controls.HopeButton btnSavePrint;
        private ReaLTaiizor.Controls.HopeButton btnLogout;
        private Panel pnlProfitLoss;
        private Label lblNetProfit;
        private Label lblExpenses;
        private Label lblGrossProfit;
        private Label lblCostOfSales;
        private Label lblTotalSales;
        private Label lblWholesaleSales;
        private Label lblRetailSales;
        private Label lblplSummary;
        private Panel pnlBalance;
        private ReaLTaiizor.Controls.HopeButton btnPayProfit;
        private Label lblCashBalance;
        private Label lblProfitPaidOut;
        private Label lblStockValue;
        private Label lblTotalCapital;
        private Label lblCCBalance;
        private DataGridView dgvReport;
        private Label label1;
    }
}