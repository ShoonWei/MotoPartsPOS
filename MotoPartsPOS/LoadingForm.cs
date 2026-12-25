using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MotoPartsPOS
{
    public partial class LoadingForm : Form
    {
        //0 to 100 အထိ ပြည့်အောင် ရေတွက်မဲ့ Integer
        int startPoint = 0;
        DbHandler db = new DbHandler();
        public LoadingForm()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            startPoint += 2;
            progressBar1.Value = startPoint;
            lblPercent.Text = "Loading..." + startPoint + "%";

            if (startPoint >= 100)
            {
                timer1.Stop();

                //User table ထဲမှာ Owner ရှိမရှိ အရင်စစ်မယ် 
                decimal ownerCount = db.GetTotalAmount("SELECT COUNT(*) FROM Users WHERE Role = 'Owner'");

                if (ownerCount == 0) 
                {
                    //If There is no Owner, Open Register Form first
                    OwnerRegiserForm reg = new OwnerRegiserForm();
                    reg.Show();
                }
                else
                {
                    //If owner exist, open ogin form
                    LoginForm login = new LoginForm();
                    login.Show();
                }

                this.Hide();//ဒီဖောင်ကို ဖျောက်ထားမယ် 
            }
        }

        private void LoadingForm_Load(object sender, EventArgs e)
        {

        }
    }
}
