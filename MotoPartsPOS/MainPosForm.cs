using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing; // for printDocument (ဘောက်ချာထုတ်)
using System.Text;
using System.Windows.Forms;
using ReaLTaiizor.Forms;
using ReaLTaiizor.Controls;
using Microsoft.Data.SqlClient;

namespace MotoPartsPOS
{
    public partial class MainPosForm : MaterialForm
    {
        DbHandler db = new DbHandler();

        //ဒီဖောင်ထဲကို ဝင်လာတဲ့သူကို မှတ်မယ် ဝင်လာတဲ့သူက Owner/Staff?
        string currentUserRole = "Owner"; //make default to "Owner"

        //ညာဘက်ဘောက်ချာ (dgvCart) ထဲက ပစ္စည်းတွေကို ယာယီမှတ်ထားပေးမဲ့ Table (DataTable)
        DataTable cartTable = new DataTable();

        //ဘောက်ချာကို print ထုတ်တဲ့အချိန် ပြန်သုံးဖို့ မှတ်ထားရမဲ့ ဒေတာတွေ 
        string lastReceiptNo = "";
        decimal grandTotal = 0;
        decimal cashPaid = 0;
        decimal changeAmount = 0;

        public MainPosForm(string role = "Owner")
        {
            InitializeComponent();
            currentUserRole = role;
            SetupPermissions(); // Owner and Staff လုပ်ပိုင်ခွင့်ခွဲမယ် 
            SetupCartTable(); //ဘောက်ချာအတွက် table ပြင်ဆင် 
            LoadProducts(); //ဘယ်ဘက်က DatagridView ထဲကို ကုန်ပစ္စည်းတွေ သွားထည့် 
            LoadStaffNames(); //Sold by Drop-down ထဲကို နာမည်တွေထည့်မယ် 
        }

        //Staff ဝင်လာရင် အပေါ်ဆုံးက Management button (4) ခုကို ဖျောက်ထားမယ် 
        private void SetupPermissions()
        {
            if (currentUserRole == "Staff")
            {
                btnNavInventory.Visible = false;
                btnNavStaff.Visible = false;
                btnNavAccounts.Visible = false;
                btnNavReports.Visible = false;
            }
        }

        //ညာဘက်က DataGridView (dgvCart) အတွက် Column တွေ ဆောက်မယ် 
        private void SetupCartTable()
        {
            //CartTableဆိုတဲ့  Datable (Temporary Memory fake table)ထဲမှာ  Column 8ခု သတ်မှတ်မယ်
            cartTable.Columns.Add("ProductID", typeof(int)); //ပစ္စည်းအိုင်ဒီ ကိန်းပြည့်
            cartTable.Columns.Add("PartName", typeof(string)); //ပစ္စည်းအမည် string
            cartTable.Columns.Add("SaleType", typeof(string)); //လက်လီလက်ကား 
            cartTable.Columns.Add("Qty", typeof(int)); //ပစ္စည်းအရေအတွက် 
            cartTable.Columns.Add("OriginalPrice", typeof(decimal)); //မူရင်း‌ေရာင်းဈေး
            cartTable.Columns.Add("UnitPrice", typeof(decimal)); //လျော့ဈေးနုတ်ပြီးနောက် တစ်ခုချင်းဈေး 
            cartTable.Columns.Add("CostPrice", typeof(decimal)); //အရင်းဈေး
            cartTable.Columns.Add("Total", typeof(decimal)); //စုစုပေါင်း ကျသင့်ငွေ 

            //Now Let's join the cartTable to dgvCart 
            dgvCart.DataSource = cartTable;

            //Sales counter မှာ မလိုအပ်တဲ့ ကော်လံတွေ (၃ခု) ကို ဖျောက်ထားမယ် 
            dgvCart.Columns["ProductID"].Visible = false;
            dgvCart.Columns["OriginalPrice"].Visible = false;
            dgvCart.Columns["CostPrice"].Visible = false;

            dgvCart.Columns["PartName"].ReadOnly = true;
            dgvCart.Columns["SaleType"].ReadOnly = true;
            dgvCart.Columns["UnitPrice"].ReadOnly = true;
            dgvCart.Columns["Total"].ReadOnly = true;
            dgvCart.Columns["Qty"].ReadOnly = false; // Qty တစ်ကော်လံတည်းကိုပဲ စာရိုက်ပြင်ခွင့် ပေးမယ်
        }

        //ညာဘက်က DataGridView (dgvProducts) ထဲသို့ ကုန်ပစ္စည်းစာရင်း ဆွဲထည့်ခြင်း
        private void LoadProducts(string keyword = "")
        {
            //Search Box ထဲမှာ ရိုက်ထည့်လိုက်တဲ့ စာသား(keyword) တူတဲ့ ပစ္ဏည်းတွေကို ရှာမယ် 
            string query = "SELECT ProductID, PartName, Category, CostPrice, SellingPrice, StockQty FROM Products WHERE PartName LIKE @search";
            SqlParameter[] parameters =
            {
                new SqlParameter("@search", "%" + keyword + "%")
            };

            dgvProducts.DataSource = db.GetData(query, parameters);
            dgvProducts.Columns["CostPrice"].Visible = false; //ဝယ်သူမြင်မှာစိုးလို့ အရင်းဈေးကို ဖျောက်ထားမယ် 

        }


        //Sold By Drop-dowm (cmbSoldBy)ထဲကို Owner and Staff Name တွေထည့်မယ်
        private void LoadStaffNames()
        {
            //partner didn't have permission to sale, we only add owner and staffs to combo box
            string query = "SELECT FullName FROM Users WHERE Role = 'Owner' OR Role = 'Staff'";
            DataTable dt = db.GetData(query);

            cmbSoldBy.DataSource = dt;
            cmbSoldBy.DisplayMember = "FullName"; //Drop-down ထဲမှာ နာမည်ပြမယ်
        }

        //အ‌ေရအတွက်ပေါ် မူတည်ပြီး လက်လီ‌ဈေးနဲ့ လက်ကားဈေးတွက်ပေးမဲ့ function
        //Parameter အနေနဲ့ DataTable ထဲက DataRow တစ်ခုလုံးထည့်မယ် 
        private void RecalculateRow(DataRow row)
        {
            int qty = Convert.ToInt32(row["Qty"]);
            decimal origPrice = Convert.ToDecimal(row["OriginalPrice"]);

            if (qty >= 100)
            {
                //အခု ၁၀၀ နှင့်အထက်ဆို လက်ကား ရောင်းမယ် (၁၅ရာခိုင်နှုန်း ‌ေလျော့ပေးမယ်) 
                row["SaleType"] = "Wholesale (15% off)";
                row["UnitPrice"] = origPrice * 0.85m; // 15% off = 100% -15% =85% thats why 0.85
                //0.85m "m" means this number is decimal data type 
            }
            else if (qty >= 10)
            {
                //ဆယ်ခုကနေ ကိုးဆယ့်ကိုးခု အတွ်ငးဆို လက်ကားရောင်းပေးမယ် (၁၀ရာခိုင်နှုန်းလျော့)
                row["SaleType"] = "Wholesale (10% off)";
                row["UnitPrice"] = origPrice * 0.9m; // 10% off = 100% -10% =90% thats why 0.9
                //0.9m "m" means this number is decimal data type 
            }
            else
            {
                // ၁ မှ ၉ ခု အတွင်းဆိုလျှင် ပုံမှန် Retail (လက်လီဈေး)
                row["SaleType"] = "Retail";
                row["UnitPrice"] = origPrice;
            }

            //စုစုပေါင်း ကျသင့်ငွေ = လျှော့ဈေးနုတ်ပြီး တစ်ခုဈေး × အရေအတွက်
            row["Total"] = Convert.ToDecimal(row["UnitPrice"]) * qty;
        }

        //cart ထဲထည့်လိုက်တဲံ ပစ္စည်းအားလုံး၏ စုစုပေါင်း ကျသင့်ငွေ 
        private void UpdateGrandTotal()
        {
            grandTotal = 0;
            //foreach loop သုံးပြီး cartTableထဲက  rowတိုင်းရဲ့  total တွေလိုက်ပေါင်းမယ် 
            foreach (DataRow row in cartTable.Rows)
            {
                grandTotal += Convert.ToDecimal(row["Total"]);
            }
            // "N0" ဆိုတာ ဂဏန်းတွေကို ကော်မာခံပြီး ဒသမဖြုတ်ပြခိုင်းတာပါ (Like This:  140,500 Ks)
            lblTotalAmount.Text = grandTotal.ToString("N0") + " Ks";
            CalculateChange(); //total ပြောင်းသွားတိုင်း ပြန်အမ်းငွေကို ပြန်တွက်မယ် 
        }

        //ဝယ်သူပေးတဲ့ ငွေထဲက စုစုပေါင်းကို နုတ်ပြီး ပြန်အမ်းငွေ တွက်မယ် 
        private void CalculateChange()
        {
            //textbox ထဲကို user ရိုက်ထည့်လိုက်တာက real number ဟုတ်မဟုတ် အရင်စစ်ရမယ် တွက်ချက်ဖို့ဆို ဂဏန်းဖြစ်ဖို့လို
            if (decimal.TryParse(txtCashPaid.Text, out cashPaid))
            {
                changeAmount = cashPaid - grandTotal;

                //user ပေးတဲ့ငွေက ကျသင့်ငွေထက် များနေမှ ပြန်အမ်းငွေပြမယ် နည်းနည်းနေရင် 0 ks  ပြမယ် 
                lblChange.Text = (changeAmount >= 0 ? changeAmount.ToString("N0") : "0") + " Ks";
            }
            else
            {
                cashPaid = 0;
                changeAmount = 0;
                lblChange.Text = "0 Ks";
            }

        }

        private void MainPosForm_Load(object sender, EventArgs e)
        {

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            // စာရိူက်လိုက်တိုင်း table ထဲမှာ ရှာမယ် 
            LoadProducts(txtSearch.Text.Trim());
        }

        private void dgvProducts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; //RowHeadingကို  click မိတာ ဟုတ်မဟုတ် အရင်စစ် 

            //e.RowIndex is the selected row's index 

            DataGridViewRow selectedRow = dgvProducts.Rows[e.RowIndex];
            int prodId = Convert.ToInt32(selectedRow.Cells["ProductID"].Value);
            string partName = selectedRow.Cells["PartName"].Value.ToString();
            decimal costPrice = Convert.ToDecimal(selectedRow.Cells["CostPrice"].Value);
            decimal sellPrice = Convert.ToDecimal(selectedRow.Cells["SellingPrice"].Value);
            int stockQty = Convert.ToInt32(selectedRow.Cells["StockQty"].Value);

            if (stockQty <= 0)
            {
                MaterialMessageBox.Show("This item is out of stock!", "Out of Stock", MessageBoxButtons.OK, false);
                return;
            }

            //ညာဘက်က dataGridView CartTable ထဲမှာ အခု နှိပ်လိုက်တဲံ ပစ္စည်း ရှိပြီးသားလား စစ်မယ်
            foreach (DataRow row in cartTable.Rows)
            {
                if (Convert.ToInt32(row["ProductID"]) == prodId)
                {
                    MaterialMessageBox.Show("This item is already in the receipt! You can edit the Qty directly.", "Already Added", MessageBoxButtons.OK, false);
                    return;
                }
            }

            //မရှိသေးရင် Default Qty = 1 နဲ့ အသစ်ထည့်မယ်
            DataRow newRow = cartTable.NewRow();
            newRow["ProductID"] = prodId;
            newRow["PartName"] = partName;
            newRow["Qty"] = 1; //Default 1 ပေးထားမယ် 
            newRow["OriginalPrice"] = sellPrice;
            newRow["CostPrice"] = costPrice;
            RecalculateRow(newRow);
            cartTable.Rows.Add(newRow);

            UpdateGrandTotal();


        }

        private void dgvCart_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataRow row = cartTable.Rows[e.RowIndex];
            int prodId = Convert.ToInt32(row["ProductID"]);

            //False number typing occur or not check (0,minus,empty) are false numbers in this data
            if (row["Qty"] == DBNull.Value || Convert.ToInt32(row["Qty"]) <= 0)
            {
                row["Qty"] = 1; //if false numbers occur, it change to 1 automatically.
            }

            int newQty = Convert.ToInt32(row["Qty"]);

            //Stock လက်ကျန်ထက်ကို ဖြည့်ထားတဲ့ အရေအတွက်က များနေလား စစ်ကြည့်မယ် 
            decimal stockQty = db.GetTotalAmount("SELECT StockQty FROM Products WHERE ProductID = " + prodId);
            if (newQty > stockQty)
            {
                MaterialMessageBox.Show("Not enough stock! Remaining: " + stockQty, "Stock Limit", MessageBoxButtons.OK, false);
                row["Qty"] = (int)stockQty; //အများဆုံးရနိုင်သလောက် လက်ကျန်ပြန်ညှိပေးမဘ် 
            }

            //လက်လီလက်ကားဈေးနှုန်းတွေတွက်မယ် စုစုပေါင်းကျသင့်ငွေ့ ပြန်တွက်မယ် 
            RecalculateRow(row);
            UpdateGrandTotal();
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            if (dgvCart.CurrentRow != null)
            {
                dgvCart.Rows.RemoveAt(dgvCart.CurrentRow.Index); //ဝယ်သူက မယူတော့ဘူးဆို အဲဒီမယူတော့တဲ့ row ကို နှိပ်ပြီဂ ဖျက်မယ် 
                UpdateGrandTotal();
            }
        }

        private void txtCashPaid_TextChanged(object sender, EventArgs e)
        {
            CalculateChange();
            //ပေးငွေ ရိုက်လိုက်တိုင်း ပြန်အမ်းငွေ ချက်ချင်း တွက်ပြမယ် 
        }

        private void btnCheckout_Click(object sender, EventArgs e)
        {
            //Cart အလွတ်ဖြစ်နေလား စစ်မယ် 
            if (cartTable.Rows.Count == 0)
            {
                MaterialMessageBox.Show("Cart is empty! Please add items first.", "Warning", MessageBoxButtons.OK, false);
                return;
            }

            //ဝယ်သူပေးတဲ့ ငွေက ကျသင့်ငွေထက် နည်းနေလား စစ်မယ် 
            if (cashPaid < grandTotal)
            {
                MaterialMessageBox.Show("Cash paid is less than Total Amount!", "Insufficient Cash", MessageBoxButtons.OK, false);
                txtCashPaid.Focus();
                return;
            }

            //ေဘောက်ချာနံပါတ် အသစ်ထုတ်မယ် (for example: INV-20261226-12345)
            lastReceiptNo = "INV-" + DateTime.Now.ToString("yyyyMMdd-HHmmss");
            string soldBy = cmbSoldBy.Text;
            DateTime saleDate = DateTime.Now;

            //cart ထဲက ပစ္စည်းတစ်ခုချင်းစီကို sale table ထဲ သွားသိမ်းပြီး product table ထဲက ုနုတ်မယ် 
            foreach (DataRow row in cartTable.Rows)
            {
                int prodId = Convert.ToInt32(row["ProductID"]);
                string partName = row["PartName"].ToString();

                //Database ထဲသိမ်းတဲ့အခါ Retail Or wholesale လို့ ရှင်းရှင်းလင်းလင်း သိမ်းမယ် 
                string saleType = row["SaleType"].ToString().StartsWith("Wholesale") ? "Wholesale" : "Retail";
                int qty = Convert.ToInt32(row["Qty"]);
                decimal unitPrice = Convert.ToDecimal(row["UnitPrice"]);
                decimal costPrice = Convert.ToDecimal(row["CostPrice"]);
                decimal total = Convert.ToDecimal(row["Total"]);

                //Sales Table ထဲကို အရောင်းမှတ်တမ်းတွေ သွားထည့်မယ် 
                string insertSale = "INSERT INTO Sales (ReceiptNo, PartName, SaleType, Qty, UnitPrice, CostPrice, TotalAmount, SoldBy, SaleDate) " +
                    "VALUES (@rec, @name, @type, @qty, @uprice, @cprice, @total, @soldby, @date)";
                SqlParameter[] saleParams =
                {
                    new SqlParameter("@rec", lastReceiptNo),
                    new SqlParameter("@name", partName),
                    new SqlParameter("@type", saleType),
                    new SqlParameter("@qty", qty),
                    new SqlParameter("@uprice", unitPrice),
                    new SqlParameter("@cprice", costPrice),
                    new SqlParameter("@total", total),
                    new SqlParameter("@soldby", soldBy),
                    new SqlParameter("@date", saleDate)
                };

                db.ExecuteQuery(insertSale, saleParams);

                //Product tableထဲက ကုန်လက်ကျန် (StockQty) ကို ရောင်းလိုက်သလောက် နှုတ်မယ် 
                string updateStock = "UPDATE Products SET StockQty = StockQty - @qty WHERE ProductID = @id";
                SqlParameter[] stockParams =
                {
                    new SqlParameter("@qty",qty),
                    new SqlParameter("id",prodId)
                };
                db.ExecuteQuery(updateStock, stockParams);
            }

            // ဘောက်ချာ Print ထုတ်မလား မေးမယ်(Yes နှိပ်မှ ဘောက်ချာ Preview ပေါ်လာမယ်)
            DialogResult printChoice = MaterialMessageBox.Show("Sale Complete! Do you want to print the receipt?", "Print Receipt", MessageBoxButtons.YesNo, false);
            if (printChoice == DialogResult.Yes)
            {
                PrintDocument pd = new PrintDocument();
                pd.PrintPage += new PrintPageEventHandler(PrintReceiptPage);
                PrintPreviewDialog preview = new PrintPreviewDialog();
                preview.Document = pd;
                preview.Width = 500;
                preview.Height = 650;
                preview.ShowDialog();

            }

            //Clear the cart for the next buyer
            cartTable.Rows.Clear();
            txtCashPaid.Text = "";
            UpdateGrandTotal();
            LoadProducts(); //ကုန်ပစ္စည်းစာရင်းက အသစ်ပြန်ဖြစ်သွားမှာ လက်ကျန်ဖြစ်သွားမှာ 

        }

        //ဘောက်ချာဖြတ်ပိုင်း UI
        private void PrintReceiptPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            Font titleFont = new Font("Consolas", 14, FontStyle.Bold);
            Font regularFont = new Font("Consolas", 9.5f, FontStyle.Regular);
            Font boldFont = new Font("Consolas", 9.5f, FontStyle.Bold);
            Font smallFont = new Font("Consolas", 8.5f, FontStyle.Italic);

            int y = 20;
            int leftMargin = 20;

            g.DrawString("         MOTO PARTS POS", titleFont, Brushes.Black, leftMargin, y); y += 25;
            g.DrawString("     Mandalay, Myanmar (Burma)", regularFont, Brushes.Black, leftMargin, y); y += 20;
            g.DrawString("---------------------------------------------", regularFont, Brushes.Black, leftMargin, y); y += 18;
            g.DrawString("Receipt No : " + lastReceiptNo, regularFont, Brushes.Black, leftMargin, y); y += 18;
            g.DrawString("Date       : " + DateTime.Now.ToString("dd/MM/yyyy hh:mm tt"), regularFont, Brushes.Black, leftMargin, y); y += 18;
            g.DrawString("Sold By    : " + cmbSoldBy.Text, regularFont, Brushes.Black, leftMargin, y); y += 18;
            g.DrawString("---------------------------------------------", regularFont, Brushes.Black, leftMargin, y); y += 18;
            g.DrawString("Item                 Price    Qty       Total", boldFont, Brushes.Black, leftMargin, y); y += 18;
            g.DrawString("---------------------------------------------", regularFont, Brushes.Black, leftMargin, y); y += 18;

            foreach (DataRow row in cartTable.Rows)
            {
                string name = row["PartName"].ToString();
                if (name.Length > 18) name = name.Substring(0, 18); // နာမည်ရှည်ရင် ဖြတ်ညှိမယ်
                decimal origPrice = Convert.ToDecimal(row["OriginalPrice"]);
                decimal unitPrice = Convert.ToDecimal(row["UnitPrice"]);
                int qty = Convert.ToInt32(row["Qty"]);
                decimal total = Convert.ToDecimal(row["Total"]);
                string saleType = row["SaleType"].ToString();

                string line = string.Format("{0,-18} {1,7:N0} {2,6} {3,11:N0}", name, origPrice, qty, total);
                g.DrawString(line, regularFont, Brushes.Black, leftMargin, y);
                y += 18;

                // လက်ကား (Wholesale) ဖြစ်နေရင် အောက်တစ်ကြောင်းမှာ လျှော့ဈေးနှုန်း ပြပေးမယ်
                if (saleType.StartsWith("Wholesale"))
                {
                    string discountLine = string.Format("  └─ [{0} @ {1:N0} Ks]", saleType, unitPrice);
                    g.DrawString(discountLine, smallFont, Brushes.Black, leftMargin, y);
                    y += 18;
                }
            }

            g.DrawString("---------------------------------------------", regularFont, Brushes.Black, leftMargin, y); y += 18;
            g.DrawString(string.Format("TOTAL AMOUNT : {0,27:N0} Ks", grandTotal), boldFont, Brushes.Black, leftMargin, y); y += 20;
            g.DrawString(string.Format("CASH PAID    : {0,27:N0} Ks", cashPaid), regularFont, Brushes.Black, leftMargin, y); y += 18;
            g.DrawString(string.Format("CHANGE       : {0,27:N0} Ks", changeAmount), regularFont, Brushes.Black, leftMargin, y); y += 20;
            g.DrawString("---------------------------------------------", regularFont, Brushes.Black, leftMargin, y); y += 20;
            g.DrawString("      Thank you for shopping with us!", regularFont, Brushes.Black, leftMargin, y);
        }

        private void btnNavInventory_Click(object sender, EventArgs e)
        {
            InventoryForm inv = new InventoryForm();
            inv.ShowDialog(); //MainPosForm ကို ခနလေး ရပ်ထားပြီး Inventory formကိုဖွင့်ပေးမယ် ဒီဟာကိုပိတ်လိုက်တာနဲ့  MainPoS form ပြန်ပြီး အလုပ်လုပ်မယ် 
            LoadProducts();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.Show();
            this.Hide();
        }

        private void btnNavStaff_Click(object sender, EventArgs e)
        {
            StaffForm sf = new StaffForm();
            sf.ShowDialog();
            LoadStaffNames(); // ဝန်ထမ်းအသစ် ထည့်ထားရင် Sold By Drop-down ထဲ ပြန်ပေါ်လာစေရန်
        }

        private void btnNavAccounts_Click(object sender, EventArgs e)
        {
            FinanceForm ff = new FinanceForm();
            ff.ShowDialog();
        }

        private void btnNavReports_Click(object sender, EventArgs e)
        {
            ReportForm rf = new ReportForm("Owner");
            rf.ShowDialog();

        }

        private void MainPosForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                // C:\MotoPartsBackups ဖိုလ်ဒါ မရှိသေးရင် အလိုအလျောက် ဆောက်ပေးမယ်
                string backupFolder = @"C:\MotoPartsBackups";
                if (!System.IO.Directory.Exists(backupFolder))
                {
                    System.IO.Directory.CreateDirectory(backupFolder);
                }

                // ဒီနေ့ရက်စွဲနဲ့ Backup ဖိုင်နာမည် ပေးမယ် (ဥပမာ: AutoBackup_20261227.bak)
                string filePath = backupFolder + @"\AutoBackup_" + DateTime.Now.ToString("yyyyMMdd") + ".bak";
                string query = "BACKUP DATABASE MotoPartsDB TO DISK = '" + filePath + "' WITH INIT";
                db.ExecuteQuery(query);
            }
            catch
            {
                // Backup တစ်ခုခု အဆင်မပြေရင်တောင် ပရိုဂရမ် ပိတ်လို့ရအောင် ကျော်သွားမယ်
            }

            Application.Exit(); // ပရိုဂရမ် တစ်ခုလုံးကို လုံးဝ ပိတ်လိုက်မယ်
        }
    }
}
