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
                InventoryForm inv = new InventoryForm();
                inv.Show();
                this.Hide();//ဒီဖောင်ကို ဖျောက်ထားမယ် 
            }
        }
    }
}
