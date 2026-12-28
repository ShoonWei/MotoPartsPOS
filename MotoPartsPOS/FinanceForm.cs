using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using ReaLTaiizor.Forms;
using ReaLTaiizor.Controls;

namespace MotoPartsPOS
{
    public partial class FinanceForm : MaterialForm
    {
        DbHandler db = new DbHandler();
        public FinanceForm()
        {
            InitializeComponent();
            cmbCapType.SelectedIndex = 0; // ပထမဆုံး "Invest" ကို ရွေးထားမယ်
            cmbExpType.SelectedIndex = 0; // ပထမဆုံး "Staff Salary & Bonus" ကို ရွေးထားမယ်

            LoadCapital();        // ဘယ်ဘက်ထဲ ရင်းနှီးငွေ မှတ်တမ်းတွေ ထည့်မယ်
            LoadExpenses();       // ညာဘက်ထဲ ကုန်ကျစရိတ် မှတ်တမ်းတွေ ထည့်မယ်
            LoadStaffForSalary(); // ဝန်ထမ်းရွေးရန် Drop-down ထဲ ဝန်ထမ်းနာမည်တွေ ထည့်မယ်

            //(ComboBox နဲ့ TextBox ပြောင်းတိုင်း အလိုအလျောက် အလုပ်လုပ်စေရန်)
            cmbCapType.SelectedIndexChanged += (s, e) => UpdatePayoutAmountBox();
            cmbCapType.SelectionChangeCommitted += (s, e) => UpdatePayoutAmountBox();
            cmbCapType.DropDownClosed += (s, e) => UpdatePayoutAmountBox();
            txtPartnerName.TextChanged += (s, e) => UpdatePayoutAmountBox();

        }

        private void FinanceForm_Load(object sender, EventArgs e)
        {

        }
        // ၁။ ဘယ်ဘက် (dgvCapital) ထဲသို့ Capital မှတ်တမ်းများ ဆွဲထည့်ခြင်း
        private void LoadCapital()
        {
            string query = "SELECT * FROM Capital ORDER BY AddedDate DESC";
            dgvCapital.DataSource = db.GetData(query);
        }

        // ၂။ ညာဘက် (dgvExpenses) ထဲသို့ Expenses မှတ်တမ်းများ ဆွဲထည့်ခြင်း
        private void LoadExpenses()
        {
            string query = "SELECT * FROM Expenses ORDER BY ExpenseDate DESC";
            dgvExpenses.DataSource = db.GetData(query);
        }

        // ၃။ လစာပေးရန် Drop-down (cmbExpStaff) ထဲသို့ ဝန်ထမ်းနာမည်နှင့် အခြေခံလစာ ဆွဲထည့်ခြင်း
        private void LoadStaffForSalary()
        {
            string query = "SELECT UserID, FullName, BasicSalary FROM Users WHERE Role = 'Staff'";
            DataTable dt = db.GetData(query);

            cmbExpStaff.DataSource = dt;
            cmbExpStaff.DisplayMember = "FullName";    // မျက်နှာပြင်တွင် နာမည်ပြမည်
            cmbExpStaff.ValueMember = "BasicSalary";   // နောက်ကွယ်တွင် သူ၏ အခြေခံလစာကို မှတ်ထားမည်
        }

        private decimal GetAvailableProfit(string partnerName)
        {
            if (string.IsNullOrWhiteSpace(partnerName)) return 0;

            try
            {
                // 1. စုစုပေါင်း ရောင်းရငွေ၊ ရောင်းကုန်အရင်းနှင့် စရိတ်များမှ Net Profit တွက်မယ်
                DataTable dtSales = db.GetData("SELECT * FROM Sales");
                DataTable dtProducts = db.GetData("SELECT * FROM Products");

                decimal totalSales = 0;
                decimal costOfSales = 0;

                foreach (DataRow r in dtSales.Rows)
                {
                    if (dtSales.Columns.Contains("TotalAmount") && r["TotalAmount"] != DBNull.Value)
                        totalSales += Convert.ToDecimal(r["TotalAmount"]);
                    else if (dtSales.Columns.Contains("SubTotal") && r["SubTotal"] != DBNull.Value)
                        totalSales += Convert.ToDecimal(r["SubTotal"]);

                    int prodId = dtSales.Columns.Contains("ProductID") && r["ProductID"] != DBNull.Value ? Convert.ToInt32(r["ProductID"]) : 0;
                    int qty = 0;
                    if (dtSales.Columns.Contains("Qty") && r["Qty"] != DBNull.Value) qty = Convert.ToInt32(r["Qty"]);
                    else if (dtSales.Columns.Contains("Quantity") && r["Quantity"] != DBNull.Value) qty = Convert.ToInt32(r["Quantity"]);

                    DataRow[] prodRows = dtProducts.Select("ProductID = " + prodId);
                    if (prodRows.Length > 0)
                    {
                        decimal buyPrice = 0;
                        if (dtProducts.Columns.Contains("BuyPrice") && prodRows[0]["BuyPrice"] != DBNull.Value)
                            buyPrice = Convert.ToDecimal(prodRows[0]["BuyPrice"]);
                        else if (dtProducts.Columns.Contains("CostPrice") && prodRows[0]["CostPrice"] != DBNull.Value)
                            buyPrice = Convert.ToDecimal(prodRows[0]["CostPrice"]);

                        costOfSales += (qty * buyPrice);
                    }
                }

                DataTable dtExp = db.GetData("SELECT ISNULL(SUM(Amount), 0) AS TotalExp FROM Expenses");
                decimal totalExp = Convert.ToDecimal(dtExp.Rows[0]["TotalExp"]);
                decimal totalNetProfit = totalSales - costOfSales - totalExp;

                // 2. Capital ဇယားထဲက မတည်ရင်းနှီးငွေ အချိုးအစား (Net Capital / Total Capital) အတိုင်း တွက်မယ်
                DataTable dtTotalCap = db.GetData(@"
                    SELECT ISNULL(SUM(CASE WHEN Note = 'Invest' THEN Amount ELSE -Amount END), 0) AS TotalCap FROM Capital");
                decimal totalCapital = Convert.ToDecimal(dtTotalCap.Rows[0]["TotalCap"]);

                if (totalCapital <= 0 || totalNetProfit <= 0) return 0;

                DataTable dtPartnerCap = db.GetData(@"
                    SELECT ISNULL(SUM(CASE WHEN Note = 'Invest' THEN Amount ELSE -Amount END), 0) AS PartnerCap 
                    FROM Capital WHERE PartnerName = @name",
                    new SqlParameter[] { new SqlParameter("@name", partnerName.Trim()) });
                decimal partnerCapital = Convert.ToDecimal(dtPartnerCap.Rows[0]["PartnerCap"]);

                decimal maxAllowedShare = Math.Round((totalNetProfit * partnerCapital) / totalCapital, 0);

                // 3. ယခင် ထုတ်ယူပြီးသား ProfitPayouts ကို နုတ်မယ်
                DataTable dtPaid = db.GetData("SELECT ISNULL(SUM(Amount), 0) AS Paid FROM ProfitPayouts WHERE PartnerName = @name",
                    new SqlParameter[] { new SqlParameter("@name", partnerName.Trim()) });
                decimal alreadyPaid = Convert.ToDecimal(dtPaid.Rows[0]["Paid"]);

                return Math.Max(0, maxAllowedShare - alreadyPaid);
            }
            catch
            {
                return 0;
            }
        }

        private void UpdatePayoutAmountBox()
        {
            string selectedType = (cmbCapType.SelectedItem?.ToString() ?? cmbCapType.Text).Trim();
            if (selectedType.Equals("Profit Payout", StringComparison.OrdinalIgnoreCase) || cmbCapType.SelectedIndex == 2)
            {
                decimal available = GetAvailableProfit(txtPartnerName.Text);
                txtCapAmount.Text = available.ToString("0");
                txtCapAmount.Enabled = false;
            }
            else
            {
                txtCapAmount.Enabled = true;
            }
        }



        private void btnSaveCapital_Click(object sender, EventArgs e)
        {
            // ၁။ ရှယ်ယာရှင် (သို့မဟုတ် ပိုင်ရှင်) နာမည် အလွတ်ဖြစ်နေလား စစ်မယ်
            if (txtPartnerName.Text.Trim() == "")
            {
                MaterialMessageBox.Show("Please enter Partner or Owner Name!", "Warning", MessageBoxButtons.OK, false);
                txtPartnerName.Focus();
                return;
            }

            string selectedType = (cmbCapType.SelectedItem?.ToString() ?? cmbCapType.Text).Trim();
            if (selectedType.Equals("Profit Payout", StringComparison.OrdinalIgnoreCase) || cmbCapType.SelectedIndex == 2)
            {
                decimal availableProfit = GetAvailableProfit(txtPartnerName.Text.Trim());
                if (availableProfit <= 0)
                {
                    MaterialMessageBox.Show("No available profit share to withdraw for " + txtPartnerName.Text.Trim() + "!", "Info", MessageBoxButtons.OK, false);
                    return;
                }

                string payoutQuery = "INSERT INTO ProfitPayouts (PartnerName, PeriodNote, Amount, PayoutDate) VALUES (@name, @note, @amt, @date)";
                SqlParameter[] payoutParams = {
                    new SqlParameter("@name", txtPartnerName.Text.Trim()),
                    new SqlParameter("@note", "Full Profit Share Payout (" + DateTime.Now.ToString("MMM yyyy") + ")"),
                    new SqlParameter("@amt", availableProfit),
                    new SqlParameter("@date", DateTime.Now)
                };

                db.ExecuteQuery(payoutQuery, payoutParams);
                MaterialMessageBox.Show($"Profit share of {availableProfit:N0} Ks paid out to {txtPartnerName.Text.Trim()}!", "Payout Success", MessageBoxButtons.OK, false);

                txtPartnerName.Text = "";
                txtCapAmount.Text = "";
                txtCapAmount.Enabled = true;
                cmbCapType.SelectedIndex = 0;
                return;
            }



            // ၂။ ငွေပမာဏ (Amount) ဂဏန်းအမှန် ဟုတ်/မဟုတ် နှင့် 0 ထက် ကြီး/မကြီး စစ်မယ်
            decimal amount = 0;
            if (!decimal.TryParse(txtCapAmount.Text, out amount) || amount <= 0)
            {
                MaterialMessageBox.Show("Please enter a valid Capital amount!", "Warning", MessageBoxButtons.OK, false);
                txtCapAmount.Focus();
                return;
            }

            // ၃။ Capital ဇယားထဲသို့ သိမ်းဆည်းမယ် (Invest = ထည့်ဝင်ငွေ, Withdraw = ပြန်ထုတ်ငွေ)
            string query = "INSERT INTO Capital (PartnerName, Note, Amount, AddedDate) VALUES (@name, @type, @amt, @date)";
            SqlParameter[] parameters = {
                new SqlParameter("@name", txtPartnerName.Text.Trim()),
                new SqlParameter("@type", cmbCapType.Text),
                new SqlParameter("@amt", amount),
                new SqlParameter("@date", DateTime.Now)
            };

            db.ExecuteQuery(query, parameters);
            MaterialMessageBox.Show("Capital record saved successfully!", "Success", MessageBoxButtons.OK, false);

            // ၄။ newly updated table ပြန်ဆွဲတင်ပြီး စာရိုက်အကွက်တွေ ပြန်ရှင်းမယ်
            LoadCapital();
            txtPartnerName.Text = "";
            txtCapAmount.Text = "";
        }

        private void btnSaveExpense_Click(object sender, EventArgs e)
        {
            // ၁။ ကုန်ကျစရိတ် အမျိုးအစား အလွတ်ဖြစ်နေလား စစ်မယ် (ရွေးလည်းရ စာရိုက်လည်းရ)
            if (cmbExpType.Text.Trim() == "")
            {
                MaterialMessageBox.Show("Please select or type an Expense Type!", "Warning", MessageBoxButtons.OK, false);
                cmbExpType.Focus();
                return;
            }

            // ၂။ ငွေပမာဏ ဂဏန်းအမှန် ဟုတ်/မဟုတ် စစ်မယ်
            decimal amount = 0;
            if (!decimal.TryParse(txtExpAmount.Text, out amount) || amount <= 0)
            {
                MaterialMessageBox.Show("Please enter a valid Expense amount!", "Warning", MessageBoxButtons.OK, false);
                txtExpAmount.Focus();
                return;
            }

            // ၃။ Expenses tableထဲသို့ သိမ်းဆည်းမယ်
            string query = "INSERT INTO Expenses (ExpenseType, Description, Amount, ExpenseDate) VALUES (@type, @desc, @amt, @date)";
            SqlParameter[] parameters = {
                new SqlParameter("@type", cmbExpType.Text.Trim()),
                new SqlParameter("@desc", txtExpDesc.Text.Trim()),
                new SqlParameter("@amt", amount),
                new SqlParameter("@date", DateTime.Now)
            };

            db.ExecuteQuery(query, parameters);
            MaterialMessageBox.Show("Expense saved successfully!", "Success", MessageBoxButtons.OK, false);

            // ၄။ newly update table ပြန်ဆွဲတင်ပြီး အကွက်တွေ ပြန်ရှင်းမယ်
            LoadExpenses();
            txtExpDesc.Text = "";
            txtExpAmount.Text = "";
        }

        private void cmbExpType_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Staff Salary & Bonus ရွေးထားပြီး ဝန်ထမ်းတစ်ယောက်ယောက်ကို ရွေးလိုက်ရင် သူ့လစာကို အလိုအလျောက် ဖြည့်ပေးမယ်
            if (cmbExpType.Text == "Staff Salary & Bonus" && cmbExpStaff.SelectedValue != null)
            {
                txtExpAmount.Text = cmbExpStaff.SelectedValue.ToString();
                txtExpDesc.Text = cmbExpStaff.Text + " - Monthly Salary";
            }
        }

        private void btnBackupDB_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog fbd = new FolderBrowserDialog();
            fbd.Description = "Select a folder to save Database Backup (.bak) and Excel Report (.csv)";

            if (fbd.ShowDialog() == DialogResult.OK)
            {
                string folder = fbd.SelectedPath;
                string dateTag = DateTime.Now.ToString("yyyyMMdd_HHmm");

                // ၁။ SQL Database (.bak) ဖိုင် ထုတ်ခြင်း
                string bakPath = folder + @"\MotoPartsDB_" + dateTag + ".bak";
                string bakQuery = "DECLARE @dbName NVARCHAR(128) = DB_NAME(); EXEC('BACKUP DATABASE [' + @dbName + '] TO DISK = ''" + bakPath + "'' WITH INIT')";
                db.ExecuteQuery(bakQuery);

                // ၂။ ဖုန်းထဲကနေ အချိန်မရွေး ဖွင့်ကြည့်လို့ရမည့် Excel (.csv) ဖိုင် အပြည့်အစုံ ထုတ်ခြင်း
                string csvPath = folder + @"\MotoParts_FullBackup_" + dateTag + ".csv";
                using (System.IO.StreamWriter sw = new System.IO.StreamWriter(csvPath, false, System.Text.Encoding.UTF8))
                {
                    WriteTableToCsv(sw, "PRODUCTS (လက်ကျန်ပစ္စည်း)", db.GetData("SELECT * FROM Products"));
                    WriteTableToCsv(sw, "SALES (အရောင်းစာရင်း)", db.GetData("SELECT * FROM Sales"));
                    WriteTableToCsv(sw, "PURCHASES (အဝယ်စာရင်း)", db.GetData("SELECT * FROM Purchases"));
                    WriteTableToCsv(sw, "CAPITAL (ရင်းနှီးငွေ)", db.GetData("SELECT * FROM Capital"));
                    WriteTableToCsv(sw, "EXPENSES (ကုန်ကျစရိတ်)", db.GetData("SELECT * FROM Expenses"));
                }

                MaterialMessageBox.Show("Backup completed!\nSaved both (.bak) and Excel (.csv) files.", "Backup Success", MessageBoxButtons.OK, false);
            }
        }

        // ဇယားတစ်ခုချင်းစီကို CSV ထဲ ရေးထည့်ပေးမည့် Helper Function
        private void WriteTableToCsv(System.IO.StreamWriter sw, string title, DataTable dt)
        {
            sw.WriteLine("=== " + title + " ===");
            for (int i = 0; i < dt.Columns.Count; i++)
                sw.Write(dt.Columns[i].ColumnName + (i < dt.Columns.Count - 1 ? "," : ""));
            sw.WriteLine();

            foreach (DataRow row in dt.Rows)
            {
                for (int i = 0; i < dt.Columns.Count; i++)
                    sw.Write((row[i]?.ToString().Replace(",", " ") ?? "") + (i < dt.Columns.Count - 1 ? "," : ""));
                sw.WriteLine();
            }
            sw.WriteLine();
        }

        private void btnRestoreDB_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "SQL Backup File (*.bak)|*.bak";
            ofd.Title = "Select Backup File (.bak) to Restore";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                DialogResult confirm = MaterialMessageBox.Show("Restoring will overwrite current data with the backup file. Continue?", "Confirm Restore", MessageBoxButtons.YesNo, false);
                if (confirm == DialogResult.Yes)
                {
                    string bakPath = ofd.FileName;
                    // လက်ရှိ Database ကို ခဏဖြတ်ချပြီး Backup ဖိုင်ထဲမှ ဒေတာအားလုံးကို ပြန်အစားထိုးသွင်းမယ်
                    string restoreQuery = @"
                        USE master;
                        DECLARE @dbName NVARCHAR(128) = 'MotoPartsDB';
                        EXEC('ALTER DATABASE [' + @dbName + '] SET SINGLE_USER WITH ROLLBACK IMMEDIATE');
                        EXEC('RESTORE DATABASE [' + @dbName + '] FROM DISK = ''' + @bakPath + ''' WITH REPLACE');
                        EXEC('ALTER DATABASE [' + @dbName + '] SET MULTI_USER');";

                    // @bakPath ကို Parameter အဖြစ် ပို့ပေးမယ်
                    SqlParameter[] p = { new SqlParameter("@bakPath", bakPath) };
                    db.ExecuteQuery(restoreQuery, p);

                    MaterialMessageBox.Show("Database restored successfully! The app will now restart.", "Restore Complete", MessageBoxButtons.OK, false);
                    Application.Restart(); // ဒေတာအသစ်တွေ အကုန် ပြန်ပေါ်လာစေရန် ဆော့ဖ်ဝဲကို အလိုအလျောက် ပြန်ဖွင့်ပေးမယ်
                }
            }
        }

        private void cmbCapType_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdatePayoutAmountBox();
        }

        private void txtPartnerName_TextChanged(object sender, EventArgs e)
        {
            UpdatePayoutAmountBox();
        }
    }
}
