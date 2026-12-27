using ReaLTaiizor.Forms;
using Microsoft.Data.SqlClient;
using ReaLTaiizor.Controls;

namespace MotoPartsPOS
{
    public partial class InventoryForm : MaterialForm
    {
        DbHandler db = new DbHandler(); //Database နဲ့ချိတ်
        int selectedProductID = 0; //CellClick,update,delete function မှာသုံး 
        int oldStockQty = 0;

        public InventoryForm()
        {
            InitializeComponent(); // form ပွင့်တာနဲ့ ဒီစာကြောင်းက အရင်အလုပ်လုပ် 
            LoadInventoryData();
        }

        private void LoadInventoryData()
        {
            string query = "SELECT ProductID AS [ID], PartName AS [Part Name], Category, CostPrice As [Cost (Ks)], SellingPrice AS [Sell (Ks)], StockQty AS [Stock] FROM Products ORDER BY ProductID ASC";
            dgvInventory.DataSource = db.GetData(query);
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //textbox တွေ အလွတ်ဖြစ်နေလားစစ်မယ် 
            if (txtPartName.Text == "" || txtCostPrice.Text == "" || txtSellPrice.Text == "" || txtQty.Text == "")
            {
                MaterialMessageBox.Show("Please fill in all fields!", "Warning", MessageBoxButtons.OK, false);
                return;
            }

            //Price and Qty နေရာတွေမှာ ကိန်းဂဏန်းအစစ် ဟုတ်လား  မဟုတ်ဘူးလားစစ်
            if (!decimal.TryParse(txtCostPrice.Text, out decimal cost) || !decimal.TryParse(txtSellPrice.Text, out decimal sell) || !int.TryParse(txtQty.Text, out int qty))
            {
                MaterialMessageBox.Show("Cost Price, Selling Price, and Stock must be Numbers!", "Error", MessageBoxButtons.OK, false);
                return;
            }

            //Category ရွေးထားတာ ရှိမရှိ စစ်မယ် မရွေးထားရင် "General" လို့ သတ်မှတ် 
            string category = cmbCategory.SelectedItem != null ? cmbCategory.SelectedItem.ToString() : "General";

            //Database ထဲ ထည့်မဲ့ Sql commands quaries and values.
            string query = "INSERT INTO Products (PartName, Category, CostPrice, SellingPrice, StockQty) VALUES (@name,@catego,@cost,@sell,@qty)";

            SqlParameter[] parameters =
            {
                new SqlParameter("@name",txtPartName.Text.Trim()), //string ရဲ့ ရှေ့နဲ့နောက်မှာ space တွေ ပိုရိုက်မိရင် အလိုလျောက် ဖြတ်ထုတ်ပေး
                new SqlParameter("@catego",category),
                new SqlParameter("@cost",cost),
                new SqlParameter("@sell",sell),
                new SqlParameter("@qty",qty)
            };//ExecuteQuery(string query, SqlParameter[] parameters=null) ဒီ functionမှာ parameter ကို  arrayနဲ့လက်ခံထားလို့ 

            //DbHandeler ကိုသုံးပြီး Database ထဲ သိမ်းမယ် 
            if (db.ExecuteQuery(query, parameters))
            {
                //- Purchases (ကုန်ဝယ်စာရင်း) ဇယားထဲသို့ပါ တစ်ပြိုင်တည်း မှတ်တမ်းသွင်းမယ်
                if (qty > 0)
                {
                    string purQuery = "INSERT INTO Purchases (PartName, CostPrice, Qty, TotalCost, PurchaseDate) VALUES (@pname, @pcost, @pqty, @ptotal, @pdate)";
                    SqlParameter[] purParams = {
                        new SqlParameter("@pname", txtPartName.Text.Trim()),
                        new SqlParameter("@pcost", cost),
                        new SqlParameter("@pqty", qty),
                        new SqlParameter("@ptotal", cost * qty),
                        new SqlParameter("@pdate", DateTime.Now)
                    };
                    db.ExecuteQuery(purQuery, purParams);
                }
                MaterialMessageBox.Show("Part saved successfully!", "Success", MessageBoxButtons.OK, false);
                LoadInventoryData(); //ညာဘက်က data grid view (data table) ထဲမှာ အသစ်ထည့်လိုက်တဲံ ပစ္စည်း အသစ်ကို  ပြန်ဆွဲထုတ်ပြတာ

                //save နှိပ် ပြီးတာနဲ့ Text boxတွေ ထဲက စာတွေကို တန်းဖျောက်လိုက်မယ် (Clear လုပ်လိုက်မယ်)
                txtPartName.Text = "";
                txtCostPrice.Text = "";
                txtSellPrice.Text = "";
                txtQty.Text = "";
                cmbCategory.SelectedIndex = -1;//index သည် အမြဲတမ်း zero ကစတာဖြစ်ပြီး အခုက ဘာကိုမှ မရွေးထားတဲ့ အနေအထားကို လိုချင်တာဖြစ်တယ် ဒါကြောင့် -1 ပေးလိုက်ရင် zero ရဲ့ရှေ့မှာ ဘာမှမရှိတဲ့အတွက် "ဘယ်တစ်ခုကိုမှ မရွေးထားတဲ့ အခြေအနေ (Blank/Reset ပြန်ဖြစ်သွားပါတယ်  
                txtPartName.Focus();//save နှိပ် ပြီးတာနဲ့ (Cursor) ကို txtPartName အကွက်ထဲ အလိုအလျောက် ပြန်ရောက်သွားအောင် လုပ်ပေး
            }

            

        }


        private void btnClear_Click(object sender, EventArgs e)
        {
            txtPartName.Text = "";
            txtCostPrice.Text = "";
            txtSellPrice.Text = "";
            txtQty.Text = "";

            txtSearch.Text = "";

            cmbCategory.SelectedIndex = -1;//index သည် အမြဲတမ်း zero ကစတာဖြစ်ပြီး အခုက ဘာကိုမှ မရွေးထားတဲ့ အနေအထားကို လိုချင်တာဖြစ်တယ် ဒါကြောင့် -1 ပေးလိုက်ရင် zero ရဲ့ရှေ့မှာ ဘာမှမရှိတဲ့အတွက် "ဘယ်တစ်ခုကိုမှ မရွေးထားတဲ့ အခြေအနေ (Blank/Reset ပြန်ဖြစ်သွားပါတယ်  
            txtPartName.Focus();//save နှိပ် ပြီးတာနဲ့ (Cursor) ကို txtPartName အကွက်ထဲ အလိုအလျောက် ပြန်ရောက်သွားအောင် လုပ်ပေး


        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            //PartName သို့မဟုတ် Category ထဲမှာ အခုရေးလိုက်တဲံ စာလုံး ပါ/မပါ စစ်မဲ့ sqlCommand 
            string query = "SELECT ProductID AS [ID], PartName AS [Part Name],Category, CostPrice AS [Cost (Ks)], SellingPrice AS [Sell (Ks)],StockQty AS [Stock] FROM Products WHERE PartName LIKE @search ORDER BY ProductID ASC";

            //"%" sign က  "အရှေ့မှာ ဘာစာလုံးပဲ ရှိရှိ၊ အနောက်မှာ ဘာစာလုံးပဲ ရှိရှိ" ဥပမာ စာလုံးတစ်လုံး ရိုက်လိုက်တာနဲ့ အဲဒီစာလုံးပါတဲ့ ဒေတာတွေ အကုန်ထုတ်ပေးမှာ
            SqlParameter[] parameters =
            {
                new SqlParameter("@search", "%"+ txtSearch.Text.Trim()+"%")
            };

            //LIKE နဲ့ % နှစ်ခုက အတွဲလိုက်သုံး C# က အဲဒီ ၂ ခုကို ပေါင်းစပ်ပြီး SQL Server ဆီ ပို့လိုက်တဲ့အခါ- WHERE PartName LIKE '%Brake%' ဒီလိုမျိုးဖြစ်သွားပြီး ရှာတဲ့ အလုပ်ကိုလုပ်ပါတယ် 

            //ဒီကနေရလာတဲ့ data table  ကို ညာဘက်က  data grid view ထဲ မှာ ထည့်ပြမယ်
            dgvInventory.DataSource = db.GetData(query, parameters);

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            //If we didn't click the table, then selectedProductID will be zero
            if (selectedProductID == 0)
            {
                MaterialMessageBox.Show("Please Choose Item that you want to update!", "Warning", MessageBoxButtons.OK, false);
                return;
            }

            if (!decimal.TryParse(txtCostPrice.Text, out decimal cost) || !decimal.TryParse(txtSellPrice.Text, out decimal sell) || !int.TryParse(txtQty.Text, out int qty))
            {
                MaterialMessageBox.Show("Please Only enter numeric value for Price textboxes and Quantity textbox!", "Error", MessageBoxButtons.OK, false);
                return;
            }

            string category = cmbCategory.SelectedItem != null ? cmbCategory.SelectedItem.ToString() : "General";

            string query = "UPDATE Products SET PartName=@name,Category=@catego, CostPrice=@cost, SellingPrice=@sell, StockQty=@qty WHERE ProductID=@id";

            SqlParameter[] parameters = {
            new SqlParameter("@name", txtPartName.Text.Trim()),
            new SqlParameter("@catego", category),
            new SqlParameter("@cost", cost),
            new SqlParameter("@sell", sell),
            new SqlParameter("@qty", qty),
            new SqlParameter("@id", selectedProductID)
            };

            if (db.ExecuteQuery(query, parameters))
            {
                //အရင်လက်ကျန် (oldStockQty) ထက် ပိုတိုးဝယ်ထားရင် တိုးလာသလောက်ကို Purchases ထဲ ထည့်မယ်
                int addedQty = qty - oldStockQty;
                if (addedQty > 0)
                {
                    string purQuery = "INSERT INTO Purchases (PartName, CostPrice, Qty, TotalCost, PurchaseDate) VALUES (@pname, @pcost, @pqty, @ptotal, @pdate)";
                    SqlParameter[] purParams = {
                    new SqlParameter("@pname", txtPartName.Text.Trim()),
                    new SqlParameter("@pcost", cost),
                    new SqlParameter("@pqty", addedQty),
                    new SqlParameter("@ptotal", cost * addedQty),
                    new SqlParameter("@pdate", DateTime.Now)
                    };
                    db.ExecuteQuery(purQuery, purParams);
                }
                MaterialMessageBox.Show("Updated Successfully!", "Success", MessageBoxButtons.OK, false);
                LoadInventoryData();

                //after update the selectedProductID will be zero again to avoid repeated updating.
                //We can accidentely click the update button again and again.

                selectedProductID = 0; //update လုပ်ပြီးတာနဲ့ ID ကို 0 ပြန်ထားမယ် 
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedProductID == 0)
            {
                MaterialMessageBox.Show("Please Choose Item that you want to delete!", "Warning", MessageBoxButtons.OK, false);
                return;
            }

            //ဒီဒေတာကို တကယ်ဖျက်မှာ သေချာလားဆိုတဲ့ dialog box နဲ့ပြပြီး တကယ်ဖျက် မဖျက် confirm ခိုင်းမယ် 
            DialogResult confirm = MaterialMessageBox.Show("Are you sure to delete this data?", "Confirm Delete", MessageBoxButtons.YesNo, false);

            // confirm variable ထဲကို ရောက်မဲ့ value က DialogResult ဆိုတဲ့ MessageBox click ကရလာမဲ့ Yes/No 

            if (confirm == DialogResult.Yes)
            {
                string query = "DELETE FROM Products WHERE ProductID=@id";

                SqlParameter[] parameters = { new SqlParameter("@id", selectedProductID) };

                if (db.ExecuteQuery(query, parameters))
                {
                    MaterialMessageBox.Show("Deleted Successfully!", "Success", MessageBoxButtons.OK, false);
                    LoadInventoryData();

                    //after delete the selectedProductID will be zero again to avoid repeated deleting.
                    //We can accidentely click the delete button again and again.
                    selectedProductID = 0;
                }
            }

        }

        //Table ထဲက row တစ်ခုကို နှိပ်လိုက်ရုံနဲ့ ဒေတာတွေ တန်းပြင်လို့ရမယ့် function 
        private void dgvInventory_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //Header RowIndex = -1 default thats why we use ">=0"
            if (e.RowIndex >= 0) //Row Heading ကိုနှိပ်ရင် အလုပ်မလုပ် ဒေတာတွေကို နှိပ်မှ ဒေတာပြင်လို့ရမယ် 
            {
                DataGridViewRow row = dgvInventory.Rows[e.RowIndex]; //user click လိုက်တဲ့ row ရဲ့ RowIndex ကို မှတ်လိုက်တာ 

                //ဒေတာ ပြင်မဲ့ row ရဲ့ ID ကိုမှတ်မယ်
                selectedProductID = Convert.ToInt32(row.Cells["ID"].Value);
                oldStockQty = Convert.ToInt32(row.Cells["Stock"].Value);

                //Table ထဲမှာ ရှိနေတဲ့ user clicked row က Part Name,Category,...,Stock ထဲက ဒေတာတွေကို သက်ဆိုင်ရာ textboxes တွေထဲမှာ String ပြောင်းပြီး သွားထည့်ပေးတာ 
                txtPartName.Text = row.Cells["Part Name"].Value.ToString();
                cmbCategory.SelectedItem = row.Cells["Category"].Value.ToString();
                txtCostPrice.Text = row.Cells["Cost (Ks)"].Value.ToString();
                txtSellPrice.Text = row.Cells["Sell (Ks)"].Value.ToString();
                txtQty.Text = row.Cells["Stock"].Value.ToString();

            }

        }

        private void InventoryForm_Load(object sender, EventArgs e)
        {

        }
    }
}
