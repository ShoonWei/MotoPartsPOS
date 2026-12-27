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
    public partial class StaffForm : MaterialForm
    {
        DbHandler db = new DbHandler();

        int selectedUserId = 0; //Table ထဲက အလုပ်လုပ်ချင်တဲ့ userရဲ့ id ကိုမှတ်မယ် 

        public StaffForm()
        {
            InitializeComponent();
            cmbRole.SelectedIndex = 0; // ဖောင်ပွင့်တာနဲ့ drop-down list ထဲက ပထမဆုံး "Staff"ကို အလိုလျောက် ရွေးထားမယ်
            LoadUsers();
        }


        //Data Grid View ထဲကို User table ထဲက ဒေတာတွေ အကုန်ထည့်ပေး 
        private void LoadUsers()
        {
            string query = "SELECT * FROM Users";
            dgvUsers.DataSource = db.GetData(query);
        }

        //ဒေတာတွေကို operate လုပ်ပြီးတိုင်း textbox တွေကို အကုန် ရှင်းပေးမဲ့ function
        private void ClearFields()
        {
            selectedUserId = 0;
            txtFullName.Text = "";
            cmbRole.SelectedIndex = 0;
            txtPassword.Text = "";
            txtSalary.Text = "0";
        }

        private void StaffForm_Load(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtFullName.Text.Trim() == "")
            {
                MaterialMessageBox.Show("Please enter Full Name!", "Warning", MessageBoxButtons.OK, false);
                return;
            }

            //If Role will be Owner or partner, we must ask for the password 
            if ((cmbRole.Text == "Owner" || cmbRole.Text == "Partner") && txtPassword.Text.Trim() == "")
            {
                MaterialMessageBox.Show("Password is required for Owner and Partner!", "Warning", MessageBoxButtons.OK, false);
                txtPassword.Focus();
                return;
            }

            //check the salary is the number or not (decimal.TryParse)
            decimal salary = 0;
            if (!decimal.TryParse(txtSalary.Text, out salary))
            {
                MaterialMessageBox.Show("Please enter a valid number for Salary!", "Warning", MessageBoxButtons.OK, false);
                return;
            }

            // ၄။ Users tableထဲသို့ data အသစ်ထည့်သွင်းမယ်
            string query = "INSERT INTO Users (FullName, Role, Password, BasicSalary) VALUES (@name, @role, @pass, @salary)";
            SqlParameter[] parameters = {
                new SqlParameter("@name", txtFullName.Text.Trim()),
                new SqlParameter("@role", cmbRole.Text),
                new SqlParameter("@pass", txtPassword.Text.Trim()),
                new SqlParameter("@salary", salary)
            };

            db.ExecuteQuery(query, parameters);
            MaterialMessageBox.Show("User added successfully!", "Success", MessageBoxButtons.OK, false);

            LoadUsers(); //the newely updated table to dataGridView 
            ClearFields();

        }

        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // ခေါင်းစဉ်ဘားတန်း နှိပ်မိရင် ရပ်မယ်

            DataGridViewRow row = dgvUsers.Rows[e.RowIndex];

            // ပြင်ဖို့/ဖျက်ဖို့ သူ့ရဲ့ UserID ကို Variable ထဲ မှတ်ထားလိုက်မယ်
            selectedUserId = Convert.ToInt32(row.Cells["UserID"].Value);

            // ဇယားထဲက အချက်အလက်တွေကို ဘယ်ဘက် TextBox နဲ့ ComboBox တွေထဲ ပြန်ဖြည့်ပြမယ်
            txtFullName.Text = row.Cells["FullName"].Value.ToString();
            cmbRole.Text = row.Cells["Role"].Value.ToString();
            txtPassword.Text = row.Cells["Password"].Value.ToString();
            txtSalary.Text = row.Cells["BasicSalary"].Value.ToString();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            //table လူတစ်ယောက်ကို ကလစ်နှိပ် ရွေးထားခြင်း ရှိ/မရှိ အရင်စစ်မယ်
            if (selectedUserId == 0)
            {
                MaterialMessageBox.Show("Please select a user from the table first!", "Warning", MessageBoxButtons.OK, false);
                return;
            }

            // ၂။ နာမည် အလွတ်ဖြစ်နေလား စစ်မယ်
            if (txtFullName.Text.Trim() == "")
            {
                MaterialMessageBox.Show("Please enter Full Name!", "Warning", MessageBoxButtons.OK, false);
                return;
            }

            // ၃။ လစာဂဏန်း မှန်/မမှန် စစ်မယ်
            decimal salary = 0;
            if (!decimal.TryParse(txtSalary.Text, out salary))
            {
                MaterialMessageBox.Show("Please enter a valid number for Salary!", "Warning", MessageBoxButtons.OK, false);
                return;
            }

            // ၄။ ရွေးထားတဲ့ selectedUserId အတိုင်း Users tableထဲမှာ ပြန်ပြင်သိမ်းမယ်
            string query = "UPDATE Users SET FullName = @name, Role = @role, Password = @pass, BasicSalary = @salary WHERE UserID = @id";
            SqlParameter[] parameters = {
                new SqlParameter("@name", txtFullName.Text.Trim()),
                new SqlParameter("@role", cmbRole.Text),
                new SqlParameter("@pass", txtPassword.Text.Trim()),
                new SqlParameter("@salary", salary),
                new SqlParameter("@id", selectedUserId)
            };

            db.ExecuteQuery(query, parameters);
            MaterialMessageBox.Show("User updated successfully!", "Success", MessageBoxButtons.OK, false);

            LoadUsers();
            ClearFields();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedUserId == 0)
            {
                MaterialMessageBox.Show("Please select a user to delete!", "Warning", MessageBoxButtons.OK, false);
                return;
            }

            // ပင်မပိုင်ရှင် (Owner) အကောင့်ကို ဖျက်လို့မရအောင် တားဆီးထားမယ်
            if (cmbRole.Text == "Owner")
            {
                MaterialMessageBox.Show("Cannot delete the Owner account!", "Access Denied", MessageBoxButtons.OK, false);
                return;
            }

            DialogResult confirm = MaterialMessageBox.Show("Are you sure you want to delete " + txtFullName.Text + "?", "Confirm Delete", MessageBoxButtons.YesNo, false);
            if (confirm == DialogResult.Yes)
            {
                string query = "DELETE FROM Users WHERE UserID = @id";
                SqlParameter[] parameters = {
                    new SqlParameter("@id", selectedUserId)
                };

                db.ExecuteQuery(query, parameters);
                MaterialMessageBox.Show("User deleted successfully!", "Deleted", MessageBoxButtons.OK, false);

                LoadUsers();
                ClearFields();
            }
        }
    }
}
