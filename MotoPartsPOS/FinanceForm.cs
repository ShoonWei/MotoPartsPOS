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
        }

        private void FinanceForm_Load(object sender, EventArgs e)
        {

        }
    }
}
