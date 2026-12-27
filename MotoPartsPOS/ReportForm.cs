using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using ReaLTaiizor.Forms;
using ReaLTaiizor.Controls;

namespace MotoPartsPOS
{
    public partial class ReportForm : MaterialForm
    {
        DbHandler db = new DbHandler();
        string currentUserRole = "Owner"; // 'Owner' သို့မဟုတ် 'Partner'
        decimal currentNetProfit = 0;     // ရှယ်ယာရှင် အမြတ်ခွဲတမ်း တွက်ရာတွင် ပြန်သုံးရန်


        public ReportForm(string role)
        {
            InitializeComponent();
            currentUserRole = role;

            // ဖောင်စပွင့်တာနဲ့ ဒီလ ၁ ရက်နေ့ ကနေ ဒီနေ့အထိ Default ရက်စွဲ ရွေးထားပေးမယ်
            dtpFrom.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpTo.Value = DateTime.Now;
            cmbReportType.SelectedIndex = 0; // "Partner Profit Share" ကို အရင်ရွေးထားမယ်

            SetupPartnerPermissions(); // Partner (ရှယ်ယာရှင်) ဝင်ကြည့်ရင် အမြတ်ထုတ်ပေးခလုတ် ဖျောက်ထားမယ်
            CalculateSummaryCards();   // အလယ်က panel ၂ ခု တွက်ပြမယ်
            LoadSelectedReport();
        }

        // ၁။ ရှယ်ယာရှင် (Partner) ဝင်ကြည့်လျှင် Read-Only (ကြည့်ရုံသာ) ဖြစ်အောင် ထိန်းခြင်း
        private void SetupPartnerPermissions()
        {
            if (currentUserRole == "Partner")
            {
                btnPayProfit.Visible = false; // ရှယ်ယာရှင်က အမြတ်ထုတ်ပေးခွင့် မရှိပါ (ပိုင်ရှင်ပဲ လုပ်ခွင့်ရှိပါတယ်)
            }
        }

        private void CalculateSummaryCards()
        {
            // ရက်စွဲ အစ (မနက် 00:00:00) နှင့် အဆုံး (ည 23:59:59) တိတိကျကျ သတ်မှတ်မယ်
            DateTime fromDate = dtpFrom.Value.Date;
            DateTime toDate = dtpTo.Value.Date.AddDays(1).AddSeconds(-1);

            SqlParameter[] dateParams1 = { new SqlParameter("@from", fromDate), new SqlParameter("@to", toDate) };
            SqlParameter[] dateParams2 = { new SqlParameter("@from", fromDate), new SqlParameter("@to", toDate) };
            SqlParameter[] dateParams3 = { new SqlParameter("@from", fromDate), new SqlParameter("@to", toDate) };
            SqlParameter[] dateParams4 = { new SqlParameter("@from", fromDate), new SqlParameter("@to", toDate) };

            // (က) Profit & Loss တွက်ချက်ခြင်း
            decimal retailSales = db.GetTotalAmount("SELECT ISNULL(SUM(TotalAmount), 0) FROM Sales WHERE SaleType = 'Retail' AND SaleDate BETWEEN @from AND @to", dateParams1);
            decimal wholesaleSales = db.GetTotalAmount("SELECT ISNULL(SUM(TotalAmount), 0) FROM Sales WHERE SaleType = 'Wholesale' AND SaleDate BETWEEN @from AND @to", dateParams2);
            decimal totalSales = retailSales + wholesaleSales;

            // ရောင်းကုန်အရင်းတန်ဖိုး (Cost of Sales = CostPrice * Qty)
            decimal costOfSales = db.GetTotalAmount("SELECT ISNULL(SUM(CostPrice * Qty), 0) FROM Sales WHERE SaleDate BETWEEN @from AND @to", dateParams3);
            decimal grossProfit = totalSales - costOfSales;

            // ကုန်ကျစရိတ် စုစုပေါင်း (Expenses)
            decimal expenses = db.GetTotalAmount("SELECT ISNULL(SUM(Amount), 0) FROM Expenses WHERE ExpenseDate BETWEEN @from AND @to", dateParams4);

            // အသားတင် အမြတ် (Net Profit)
            currentNetProfit = grossProfit - expenses;

            // ဘယ်ဘက် panelပြား Label များတွင် ဖော်ပြခြင်း
            lblRetailSales.Text = "Retail Sales: " + retailSales.ToString("N0") + " Ks";
            lblWholesaleSales.Text = "Wholesale Sales: " + wholesaleSales.ToString("N0") + " Ks";
            lblTotalSales.Text = "Total Sales: " + totalSales.ToString("N0") + " Ks";
            lblCostOfSales.Text = "Cost of Sales: " + costOfSales.ToString("N0") + " Ks";
            lblGrossProfit.Text = "Gross Profit: " + grossProfit.ToString("N0") + " Ks";
            lblExpenses.Text = "Expenses: " + expenses.ToString("N0") + " Ks";
            lblNetProfit.Text = "NET PROFIT: " + currentNetProfit.ToString("N0") + " Ks";

            // (ခ) Capital & Cash Balance တွက်ချက်ခြင်း
            decimal totalInvest = db.GetTotalAmount("SELECT ISNULL(SUM(Amount), 0) FROM Capital WHERE Note = 'Invest'");
            decimal totalWithdraw = db.GetTotalAmount("SELECT ISNULL(SUM(Amount), 0) FROM Capital WHERE Note = 'Withdraw'");
            decimal totalCapital = totalInvest - totalWithdraw;

            // လက်ရှိ ဆိုင်ထဲကျန် ပစ္စည်းတန်ဖိုး (Stock Value)
            decimal stockValue = db.GetTotalAmount("SELECT ISNULL(SUM(CostPrice * StockQty), 0) FROM Products");

            // ထုတ်ယူပြီးသော အမြတ်ငွေ စုစုပေါင်း (Profit Paid Out)
            decimal profitPaidOut = db.GetTotalAmount("SELECT ISNULL(SUM(Amount), 0) FROM ProfitPayouts");

            // စုစုပေါင်း အဝယ်ဖိုး (Total Purchases)
            decimal totalPurchases = db.GetTotalAmount("SELECT ISNULL(SUM(TotalCost), 0) FROM Purchases");
            decimal allTimeSales = db.GetTotalAmount("SELECT ISNULL(SUM(TotalAmount), 0) FROM Sales");
            decimal allTimeExpenses = db.GetTotalAmount("SELECT ISNULL(SUM(Amount), 0) FROM Expenses");

            // လက်ရှိ ငွေသားလက်ကျန် (Cash Balance)
            decimal cashBalance = totalCapital + allTimeSales - totalPurchases - allTimeExpenses - profitPaidOut;

            // ညာဘက် panel Label များတွင် ဖော်ပြခြင်း
            lblTotalCapital.Text = "Total Capital: " + totalCapital.ToString("N0") + " Ks";
            lblStockValue.Text = "Stock Value: " + stockValue.ToString("N0") + " Ks";
            lblProfitPaidOut.Text = "Profit Paid Out: " + profitPaidOut.ToString("N0") + " Ks";
            lblCashBalance.Text = "Cash Balance: " + cashBalance.ToString("N0") + " Ks";
        }

        // ၃။ ရွေးချယ်ထားသော Report (၇ မျိုးထဲမှ ၁ မျိုး) ကို  (dgvReport) တွင် ပြသခြင်း
        private void LoadSelectedReport()
        {
            DateTime fromDate = dtpFrom.Value.Date;
            DateTime toDate = dtpTo.Value.Date.AddDays(1).AddSeconds(-1);
            string selected = cmbReportType.Text;

            if (selected == "Partner Profit Share")
            {
                // ရှယ်ယာရှင် (ပိုင်ရှင်အပါအဝင်) တစ်ဦးချင်းစီ၏ ရင်းနှီးငွေအချိုး (%) နှင့် အမြတ်ဝေစု ရှင်းတမ်း
                DataTable dtShare = new DataTable();
                dtShare.Columns.Add("Partner Name", typeof(string));
                dtShare.Columns.Add("Net Capital (Ks)", typeof(string));
                dtShare.Columns.Add("Share (%)", typeof(string));
                dtShare.Columns.Add("Profit Share (Ks)", typeof(string));
                dtShare.Columns.Add("Paid Out (Ks)", typeof(string));
                dtShare.Columns.Add("Remaining (Ks)", typeof(string));

                // စုစုပေါင်း ရင်းနှီးငွေ အရင်ရှာမယ်
                decimal totalCap = db.GetTotalAmount("SELECT ISNULL(SUM(CASE WHEN Note='Invest' THEN Amount ELSE -Amount END), 0) FROM Capital");

                // ရှယ်ယာရှင် တစ်ဦးချင်းစီရဲ့ အသားတင် ရင်းနှီးငွေကို ဆွဲထုတ်မယ်
                DataTable dtPartners = db.GetData("SELECT PartnerName, ISNULL(SUM(CASE WHEN Note='Invest' THEN Amount ELSE -Amount END), 0) AS NetCap FROM Capital GROUP BY PartnerName");

                foreach (DataRow r in dtPartners.Rows)
                {
                    string pName = r["PartnerName"].ToString();
                    decimal netCap = Convert.ToDecimal(r["NetCap"]);
                    decimal sharePct = (totalCap > 0) ? (netCap / totalCap) * 100 : 0;
                    decimal profitShare = (currentNetProfit > 0) ? (currentNetProfit * (sharePct / 100)) : 0;

                    SqlParameter[] p = { new SqlParameter("@pname", pName) };
                    decimal paidOut = db.GetTotalAmount("SELECT ISNULL(SUM(Amount), 0) FROM ProfitPayouts WHERE PartnerName = @pname", p);
                    decimal remaining = profitShare - paidOut;

                    dtShare.Rows.Add(pName, netCap.ToString("N0"), sharePct.ToString("0.00") + "%", profitShare.ToString("N0"), paidOut.ToString("N0"), remaining.ToString("N0"));
                }
                dgvReport.DataSource = dtShare;
            }
            else if (selected == "Retail Sales")
            {
                SqlParameter[] p = { new SqlParameter("@from", fromDate), new SqlParameter("@to", toDate) };
                dgvReport.DataSource = db.GetData("SELECT ReceiptNo, PartName, Qty, UnitPrice, TotalAmount, SoldBy, SaleDate FROM Sales WHERE SaleType = 'Retail' AND SaleDate BETWEEN @from AND @to ORDER BY SaleDate DESC", p);
            }
            else if (selected == "Wholesale Sales")
            {
                SqlParameter[] p = { new SqlParameter("@from", fromDate), new SqlParameter("@to", toDate) };
                dgvReport.DataSource = db.GetData("SELECT ReceiptNo, PartName, Qty, UnitPrice, TotalAmount, SoldBy, SaleDate FROM Sales WHERE SaleType = 'Wholesale' AND SaleDate BETWEEN @from AND @to ORDER BY SaleDate DESC", p);
            }
            else if (selected == "Purchase History")
            {
                SqlParameter[] p = { new SqlParameter("@from", fromDate), new SqlParameter("@to", toDate) };
                dgvReport.DataSource = db.GetData("SELECT * FROM Purchases WHERE PurchaseDate BETWEEN @from AND @to ORDER BY PurchaseDate DESC", p);
            }
            else if (selected == "Expenses & Salary")
            {
                SqlParameter[] p = { new SqlParameter("@from", fromDate), new SqlParameter("@to", toDate) };
                dgvReport.DataSource = db.GetData("SELECT * FROM Expenses WHERE ExpenseDate BETWEEN @from AND @to ORDER BY ExpenseDate DESC", p);
            }
            else if (selected == "Capital History")
            {
                SqlParameter[] p = { new SqlParameter("@from", fromDate), new SqlParameter("@to", toDate) };
                dgvReport.DataSource = db.GetData("SELECT * FROM Capital WHERE AddedDate BETWEEN @from AND @to ORDER BY AddedDate DESC", p);
            }
            else //if (selected == "Profit Payout History")
            {
                SqlParameter[] p = { new SqlParameter("@from", fromDate), new SqlParameter("@to", toDate) };
                dgvReport.DataSource = db.GetData("SELECT * FROM ProfitPayouts WHERE PayoutDate BETWEEN @from AND @to ORDER BY PayoutDate DESC", p);
            }
        }


        private void ReportForm_Load(object sender, EventArgs e)
        {

        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            CalculateSummaryCards();
            LoadSelectedReport();
        }

        private void btnPayProfit_Click(object sender, EventArgs e)
        {
            if (cmbReportType.Text != "Partner Profit Share" || dgvReport.CurrentRow == null)
            {
                MaterialMessageBox.Show("Please select 'Partner Profit Share' report and click a partner row first!", "Info", MessageBoxButtons.OK, false);
                return;
            }

            string partnerName = dgvReport.CurrentRow.Cells["Partner Name"].Value.ToString();
            string remText = dgvReport.CurrentRow.Cells["Remaining (Ks)"].Value.ToString().Replace(",", "");
            decimal remainingAmt = Convert.ToDecimal(remText);

            if (remainingAmt <= 0)
            {
                MaterialMessageBox.Show(partnerName + " has no remaining profit to pay out!", "Info", MessageBoxButtons.OK, false);
                return;
            }

            DialogResult confirm = MaterialMessageBox.Show("Record profit payout of " + remainingAmt.ToString("N0") + " Ks to " + partnerName + "?", "Confirm Payout", MessageBoxButtons.YesNo, false);
            if (confirm == DialogResult.Yes)
            {
                string query = "INSERT INTO ProfitPayouts (PartnerName, Amount, PayoutDate) VALUES (@name, @amt, @date)";
                SqlParameter[] p = {
            new SqlParameter("@name", partnerName),
            new SqlParameter("@amt", remainingAmt),
            new SqlParameter("@date", DateTime.Now)
        };
                db.ExecuteQuery(query, p);
                MaterialMessageBox.Show("Profit payout recorded successfully!", "Success", MessageBoxButtons.OK, false);

                CalculateSummaryCards();
                LoadSelectedReport();
            }
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel CSV File (*.csv)|*.csv";
            sfd.FileName = "MotoParts_FullReport_" + DateTime.Now.ToString("yyyyMMdd") + ".csv";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                using (StreamWriter sw = new StreamWriter(sfd.FileName, false, System.Text.Encoding.UTF8))
                {
                    sw.WriteLine("MOTO PARTS POS - FULL FINANCIAL STATEMENT");
                    sw.WriteLine("Period:," + dtpFrom.Value.ToString("dd/MM/yyyy") + " to " + dtpTo.Value.ToString("dd/MM/yyyy"));
                    sw.WriteLine("");
                    sw.WriteLine("=== 1. SUMMARY ===");
                    sw.WriteLine(lblRetailSales.Text.Replace(",", "").Replace(": ", ","));
                    sw.WriteLine(lblWholesaleSales.Text.Replace(",", "").Replace(": ", ","));
                    sw.WriteLine(lblTotalSales.Text.Replace(",", "").Replace(": ", ","));
                    sw.WriteLine(lblCostOfSales.Text.Replace(",", "").Replace(": ", ","));
                    sw.WriteLine(lblGrossProfit.Text.Replace(",", "").Replace(": ", ","));
                    sw.WriteLine(lblExpenses.Text.Replace(",", "").Replace(": ", ","));
                    sw.WriteLine(lblNetProfit.Text.Replace(",", "").Replace(": ", ","));
                    sw.WriteLine(lblTotalCapital.Text.Replace(",", "").Replace(": ", ","));
                    sw.WriteLine(lblStockValue.Text.Replace(",", "").Replace(": ", ","));
                    sw.WriteLine(lblProfitPaidOut.Text.Replace(",", "").Replace(": ", ","));
                    sw.WriteLine(lblCashBalance.Text.Replace(",", "").Replace(": ", ","));
                    sw.WriteLine("");

                    // လက်ရှိ ဇယားထဲက ဒေတာများကိုပါ ဆက်ထည့်မယ်
                    sw.WriteLine("=== 2. " + cmbReportType.Text.ToUpper() + " ===");
                    for (int i = 0; i < dgvReport.Columns.Count; i++)
                    {
                        sw.Write(dgvReport.Columns[i].HeaderText + (i < dgvReport.Columns.Count - 1 ? "," : ""));
                    }
                    sw.WriteLine();

                    foreach (DataGridViewRow row in dgvReport.Rows)
                    {
                        for (int i = 0; i < dgvReport.Columns.Count; i++)
                        {
                            string val = row.Cells[i].Value?.ToString().Replace(",", "") ?? "";
                            sw.Write(val + (i < dgvReport.Columns.Count - 1 ? "," : ""));
                        }
                        sw.WriteLine();
                    }
                }
                MaterialMessageBox.Show("Exported to Excel successfully!", "Export Complete", MessageBoxButtons.OK, false);
            }
        }

        private void btnSavePrint_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "PNG Image (*.png)|*.png";
            sfd.FileName = "Report_" + cmbReportType.Text.Replace(" ", "_") + "_" + DateTime.Now.ToString("yyyyMMdd") + ".png";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                Bitmap bmp = new Bitmap(this.Width, this.Height);
                this.DrawToBitmap(bmp, new Rectangle(0, 0, this.Width, this.Height));
                bmp.Save(sfd.FileName, System.Drawing.Imaging.ImageFormat.Png);
                MaterialMessageBox.Show("Report image saved successfully!", "Image Saved", MessageBoxButtons.OK, false);
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.Show();
            this.Hide();
        }

        private void ReportForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (currentUserRole == "Partner") 
            {
                Application.Exit();
            }
           

        }
    }
}
