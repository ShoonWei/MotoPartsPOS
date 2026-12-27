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

            //Owner name and partner nameတွေကို combobox ထဲထည့်ဖို့ form ပေါ်ကို အရင်တင်ပေးဖို့လိုတယ် 
            LoadUserNames();
        }

        //Users Table ထဲမှာရှိတဲ့ Owner name နဲ့ Partner Name တွေကို Combo Box ထဲမှာ သွားထည့်ပေးမဲ့ functon
        private void LoadUserNames()
        {
            //We only want Owner and Partner's names, not Staff 
            string query = "SELECT UserID, FullName FROM Users WHERE Role = 'Owner' OR Role = 'Partner'";
            DataTable dt = db.GetData(query);

            cmbUserName.DataSource = dt;
            cmbUserName.DisplayMember = "FullName"; //Form UI မှာ မြင်ရမဲ့ နာမည် 
            cmbUserName.ValueMember = "UserID"; //တကယ်ကုတ်အလုပ်လုပ်ဖို့ မှတ်ထားမှာက ID 
        }
        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        //staff don't need password, they can directly enter to system (only to those allow them) 
        private void btnStaffLogin_Click(object sender, EventArgs e)
        {
            MainPosForm pos = new MainPosForm("Staff");
            pos.Show();
            this.Hide();
        }

        //Owner needs password. So check password? 
        private void btnOwnerLogin_Click(object sender, EventArgs e)
        {
            //Check the combox box items selected or not
            if (cmbUserName.SelectedIndex == -1)
            {
                MaterialMessageBox.Show("Please select your name first!", "Warning", MessageBoxButtons.OK, false);
                return;
            }

            //Check the password textbox field empty
            if (txtOwnerPass.Text == "")
            {
                MaterialMessageBox.Show("Please enter the Owner Password!", "Warning", MessageBoxButtons.OK, false);
                return;
            }

            //‌ေရွေးထားတဲံ နာမည်ရော password ရော နှစ်ခုလုံး ကိုက်ညီမှ သူ့ရဲ့ Role ကို ဆွဲထုတ်မယ်
            string query = "SELECT Role FROM Users WHERE FullNAME = @name AND Password =@pass";

            SqlParameter[] parameters =
            {
                new SqlParameter("@name",cmbUserName.Text),
                new SqlParameter("@pass",txtOwnerPass.Text)
            };

            //dbHandler class ထဲမှာ ရေးခဲ့တဲ့ GetData Function ကိုသုံးပြီး ထွက်လာမဲ့ ဒေတာတွေကို  DataTable ပုံစံနဲ့  လက်ခံမယ် 
            DataTable dt = db.GetData(query, parameters);

            if (dt.Rows.Count > 0)
            {
                //We got text from First Row's "Role" Column's
                string userRole = dt.Rows[0]["Role"].ToString();

                if (userRole == "Owner")
                {
                    MaterialMessageBox.Show("Welcome back, " + cmbUserName.Text + "!", "Owner Login", MessageBoxButtons.OK, false);

                    //Let's go to Main POS Form 
                    MainPosForm pos = new MainPosForm();
                    pos.Show();
                }
                else if (userRole == "Partner")
                {
                    MaterialMessageBox.Show("Welcomd, " + cmbUserName.Text + "! (View Only Mode)", "Partner Login", MessageBoxButtons.OK, false);

                    //Send the user to Report Form directly
                    ReportForm rf = new ReportForm("Partner");
                    rf.Show();
                }
                this.Hide();
            }
            else
            {
                MaterialMessageBox.Show("Incorrect Password for " + cmbUserName.Text + "!", "Access Denied", MessageBoxButtons.OK, false);
                txtOwnerPass.Text = "";
                txtOwnerPass.Focus();
            }

        }

        private void lblOwner_Click(object sender, EventArgs e)
        {

        }

        private void LoginForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();

        }
    }
}
