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
    public partial class OwnerRegiserForm : MaterialForm
    {
        // DbHandler Class ကို db ဆိုတဲ့ နာမည်တိုလေးနဲ့ ခေါ်သုံးရန် Object တစ်ခုဆောက်
        DbHandler db = new DbHandler();

        public OwnerRegiserForm()
        {
            InitializeComponent();


        }

        private void OwnerRegiserForm_Load(object sender, EventArgs e)
        {

        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            //Check all three textboxes are empty?
            if (txtOwnerName.Text.Trim() == "" || txtPassword.Text == "" || txtConfirmPass.Text == "")
            {
                MaterialMessageBox.Show("Please fill all needed informations!", "Warning", MessageBoxButtons.OK, false);
                return;
            }

            //Check Password and Confirm Password the same?
            if (txtPassword.Text != txtConfirmPass.Text)
            {
                MaterialMessageBox.Show("Passwords do not match! Please check again.", "Error", MessageBoxButtons.OK, false);
                return;
            }

            //User Table ထဲမှာ Owner အနေနဲ့ သွားသိမ်းမယ်
            // ပိုင်ရှင်ဖြစ်တဲ့အတွက် Role နေရာမှာ 'Owner' နဲ့ BasicSalary နေရာမှာ 0 လို့ ပုံသေထည့်ထားပါတယ်
            string query = "INSERT INTO Users (FullName, Role, Password, BasicSalary) VALUES (@name, 'Owner', @pass, 0)";

            SqlParameter[] parameters =
            {
                new SqlParameter("@name",txtOwnerName.Text.Trim()),
                new SqlParameter("@pass",txtPassword.Text)
            };

            //DbHandler Class ထဲက ExecuteQuery function ကိုသုံးပြီး database ထဲမှာ သွားသိမ်းမယ်
            if(db.ExecuteQuery(query, parameters))
            {
                MaterialMessageBox.Show("Register Successfull! Ready to use.", "Success", MessageBoxButtons.OK, false);

                // နောက်တစ်ဖောင် (Login Form) ကို ဖွင့်ပြပြီး လက်ရှိ Register ဖောင်ကို ဖျောက်လိုက်မယ်
                LoginForm login = new LoginForm();
                login.Show();
                this.Hide();
            }
        }
    }
}
