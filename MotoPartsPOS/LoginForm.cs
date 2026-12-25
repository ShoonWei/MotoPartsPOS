using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using ReaLTaiizor.Forms;
using Microsoft.Data.SqlClient;
using ReaLTaiizor.Controls;

namespace MotoPartsPOS
{
    public partial class LoginForm : MaterialForm
    {
        DbHandler db = new DbHandler();
        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        //staff don't need password, they can directly enter to system (only to those allow them) 
        private void btnStaffLogin_Click(object sender, EventArgs e)
        {
            InventoryForm inv = new InventoryForm();
            inv.Show();
            this.Hide();
        }

        //Owner needs password. So check password? 
        private void btnOwnerLogin_Click(object sender, EventArgs e)
        {
            //First the password textbox field empty
            if (txtOwnerPass.Text == "")
            {
                MaterialMessageBox.Show("Please enter the Owner Password!", "Warning", MessageBoxButtons.OK, false);
                return;
            }

            //User table ထဲမှာ role က owner ဖြစ်တဲ့အတွက် password တူတဲ့သူ ရှိမရှိ စစ်မယ်
            //COUNT(*) function က ကိုက်ညီတဲ့ အရေအတွက် decimal number ထုတ်ပေး
            string query = "SELECT COUNT(*) FROM Users WHERE Role = 'Owner' AND Password = @pass";

            SqlParameter[] parameters =
            {
                new SqlParameter("@pass",txtOwnerPass.Text)
            };

            //dbHandler class ထဲမှာ ရေးခဲ့တဲ့ GetTotalAmount Function ကိုသုံးပြီး အရေအတွက်စစ်မယ် 1 ထွက်ရင် password မှန်တယ် 
            decimal count = db.GetTotalAmount(query, parameters);

            if (count > 0)
            {
                MaterialMessageBox.Show("Owner login successful! Welcome back.", "Welcome Owner", MessageBoxButtons.OK, false);
                InventoryForm inv = new InventoryForm();
                inv.Show();
                this.Hide();
            }
            else
            {
                MaterialMessageBox.Show("Password do not match! Please check again.", "Access Denied", MessageBoxButtons.OK, false);
                txtOwnerPass.Text = "";
                txtOwnerPass.Focus();
            }

        }

        private void lblOwner_Click(object sender, EventArgs e)
        {

        }
    }
}
