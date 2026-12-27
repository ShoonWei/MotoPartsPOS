namespace MotoPartsPOS
{
    partial class StaffForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            lblFullName = new Label();
            lblRole = new Label();
            lblPassword = new Label();
            lblSalary = new Label();
            txtFullName = new TextBox();
            txtPassword = new TextBox();
            txtSalary = new TextBox();
            cmbRole = new ComboBox();
            btnSave = new ReaLTaiizor.Controls.HopeButton();
            btnUpdate = new ReaLTaiizor.Controls.HopeButton();
            btnDelete = new ReaLTaiizor.Controls.HopeButton();
            dgvUsers = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            SuspendLayout();
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.BackColor = Color.FromArgb(248, 250, 252);
            lblFullName.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblFullName.Location = new Point(30, 90);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(71, 17);
            lblFullName.TabIndex = 0;
            lblFullName.Text = "Full Name";
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.BackColor = Color.FromArgb(248, 250, 252);
            lblRole.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblRole.Location = new Point(30, 160);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(35, 17);
            lblRole.TabIndex = 1;
            lblRole.Text = "Role";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.BackColor = Color.FromArgb(248, 250, 252);
            lblPassword.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblPassword.Location = new Point(30, 230);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(179, 17);
            lblPassword.TabIndex = 2;
            lblPassword.Text = "Password (Owner / Partner)";
            // 
            // lblSalary
            // 
            lblSalary.AutoSize = true;
            lblSalary.BackColor = Color.FromArgb(248, 250, 252);
            lblSalary.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblSalary.Location = new Point(30, 300);
            lblSalary.Name = "lblSalary";
            lblSalary.Size = new Size(109, 17);
            lblSalary.TabIndex = 3;
            lblSalary.Text = "Basic Salary (Ks)";
            // 
            // txtFullName
            // 
            txtFullName.Font = new Font("Segoe UI", 11.25F);
            txtFullName.Location = new Point(30, 115);
            txtFullName.Margin = new Padding(3, 4, 3, 4);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(280, 27);
            txtFullName.TabIndex = 4;
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 11.25F);
            txtPassword.Location = new Point(30, 255);
            txtPassword.Margin = new Padding(3, 4, 3, 4);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(280, 27);
            txtPassword.TabIndex = 5;
            // 
            // txtSalary
            // 
            txtSalary.Font = new Font("Segoe UI", 11.25F);
            txtSalary.Location = new Point(30, 325);
            txtSalary.Margin = new Padding(3, 4, 3, 4);
            txtSalary.Name = "txtSalary";
            txtSalary.Size = new Size(280, 27);
            txtSalary.TabIndex = 6;
            // 
            // cmbRole
            // 
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbRole.FormattingEnabled = true;
            cmbRole.Items.AddRange(new object[] { "Staff", "Owner", "Partner" });
            cmbRole.Location = new Point(30, 185);
            cmbRole.Margin = new Padding(3, 4, 3, 4);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(280, 28);
            cmbRole.TabIndex = 7;
            // 
            // btnSave
            // 
            btnSave.BorderColor = Color.FromArgb(220, 223, 230);
            btnSave.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            btnSave.DangerColor = Color.FromArgb(245, 108, 108);
            btnSave.DefaultColor = Color.FromArgb(255, 255, 255);
            btnSave.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            btnSave.HoverTextColor = Color.FromArgb(48, 49, 51);
            btnSave.InfoColor = Color.FromArgb(144, 147, 153);
            btnSave.Location = new Point(38, 513);
            btnSave.Margin = new Padding(3, 4, 3, 4);
            btnSave.Name = "btnSave";
            btnSave.PrimaryColor = Color.FromArgb(13, 148, 136);
            btnSave.Size = new Size(85, 40);
            btnSave.SuccessColor = Color.FromArgb(103, 194, 58);
            btnSave.TabIndex = 8;
            btnSave.Text = "Save";
            btnSave.TextColor = Color.White;
            btnSave.WarningColor = Color.FromArgb(230, 162, 60);
            btnSave.Click += btnSave_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BorderColor = Color.FromArgb(220, 223, 230);
            btnUpdate.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            btnUpdate.DangerColor = Color.FromArgb(245, 108, 108);
            btnUpdate.DefaultColor = Color.FromArgb(255, 255, 255);
            btnUpdate.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            btnUpdate.HoverTextColor = Color.FromArgb(48, 49, 51);
            btnUpdate.InfoColor = Color.FromArgb(144, 147, 153);
            btnUpdate.Location = new Point(161, 513);
            btnUpdate.Margin = new Padding(3, 4, 3, 4);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.PrimaryColor = Color.FromArgb(30, 58, 138);
            btnUpdate.Size = new Size(85, 40);
            btnUpdate.SuccessColor = Color.FromArgb(103, 194, 58);
            btnUpdate.TabIndex = 9;
            btnUpdate.Text = "Update";
            btnUpdate.TextColor = Color.White;
            btnUpdate.WarningColor = Color.FromArgb(230, 162, 60);
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.BorderColor = Color.FromArgb(220, 223, 230);
            btnDelete.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            btnDelete.DangerColor = Color.FromArgb(245, 108, 108);
            btnDelete.DefaultColor = Color.FromArgb(255, 255, 255);
            btnDelete.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            btnDelete.HoverTextColor = Color.FromArgb(48, 49, 51);
            btnDelete.InfoColor = Color.FromArgb(144, 147, 153);
            btnDelete.Location = new Point(289, 513);
            btnDelete.Margin = new Padding(3, 4, 3, 4);
            btnDelete.Name = "btnDelete";
            btnDelete.PrimaryColor = Color.FromArgb(225, 29, 72);
            btnDelete.Size = new Size(90, 40);
            btnDelete.SuccessColor = Color.FromArgb(103, 194, 58);
            btnDelete.TabIndex = 10;
            btnDelete.Text = "Delete";
            btnDelete.TextColor = Color.White;
            btnDelete.WarningColor = Color.FromArgb(230, 162, 60);
            btnDelete.Click += btnDelete_Click;
            // 
            // dgvUsers
            // 
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.BackgroundColor = Color.White;
            dgvUsers.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(30, 58, 138);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(128, 128, 255);
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvUsers.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Window;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            dataGridViewCellStyle4.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle4.SelectionForeColor = Color.Black;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvUsers.DefaultCellStyle = dataGridViewCellStyle4;
            dgvUsers.EnableHeadersVisualStyles = false;
            dgvUsers.Location = new Point(438, 120);
            dgvUsers.Margin = new Padding(3, 4, 3, 4);
            dgvUsers.Name = "dgvUsers";
            dgvUsers.ReadOnly = true;
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.Size = new Size(668, 547);
            dgvUsers.TabIndex = 11;
            dgvUsers.CellClick += dgvUsers_CellClick;
            // 
            // StaffForm
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1158, 747);
            Controls.Add(dgvUsers);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnSave);
            Controls.Add(cmbRole);
            Controls.Add(txtSalary);
            Controls.Add(txtPassword);
            Controls.Add(txtFullName);
            Controls.Add(lblSalary);
            Controls.Add(lblPassword);
            Controls.Add(lblRole);
            Controls.Add(lblFullName);
            Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Margin = new Padding(3, 4, 3, 4);
            Name = "StaffForm";
            Padding = new Padding(3, 64, 3, 4);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Staff, Owner & Partner Management";
            Load += StaffForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFullName;
        private Label lblPassword;
        private Label lblRole;
        private Label lblSalary;
        private TextBox txtFullName;
        private TextBox txtPassword;
        private TextBox txtSalary;
        private ComboBox cmbRole;
        private ReaLTaiizor.Controls.HopeButton btnSave;
        private ReaLTaiizor.Controls.HopeButton btnUpdate;
        private ReaLTaiizor.Controls.HopeButton btnDelete;
        private DataGridView dgvUsers;
    }
}