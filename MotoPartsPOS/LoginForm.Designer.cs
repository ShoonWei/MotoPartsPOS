namespace MotoPartsPOS
{
    partial class LoginForm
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
            lblOwner = new Label();
            lblPassword = new Label();
            txtOwnerPass = new TextBox();
            btnStaffLogin = new ReaLTaiizor.Controls.HopeButton();
            btnOwnerLogin = new ReaLTaiizor.Controls.HopeButton();
            lblSelectName = new Label();
            cmbUserName = new ComboBox();
            SuspendLayout();
            // 
            // lblOwner
            // 
            lblOwner.AutoSize = true;
            lblOwner.BackColor = Color.FromArgb(248, 250, 252);
            lblOwner.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOwner.ForeColor = Color.Gray;
            lblOwner.Location = new Point(105, 165);
            lblOwner.Name = "lblOwner";
            lblOwner.Size = new Size(217, 20);
            lblOwner.TabIndex = 0;
            lblOwner.Text = "--- OR OWNER / PARTNER ---";
            lblOwner.Click += lblOwner_Click;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.BackColor = Color.FromArgb(248, 250, 252);
            lblPassword.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPassword.Location = new Point(50, 265);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(66, 17);
            lblPassword.TabIndex = 1;
            lblPassword.Text = "Password";
            // 
            // txtOwnerPass
            // 
            txtOwnerPass.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtOwnerPass.Location = new Point(50, 290);
            txtOwnerPass.Name = "txtOwnerPass";
            txtOwnerPass.PasswordChar = '*';
            txtOwnerPass.Size = new Size(330, 27);
            txtOwnerPass.TabIndex = 2;
            // 
            // btnStaffLogin
            // 
            btnStaffLogin.BorderColor = Color.FromArgb(220, 223, 230);
            btnStaffLogin.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            btnStaffLogin.DangerColor = Color.FromArgb(245, 108, 108);
            btnStaffLogin.DefaultColor = Color.FromArgb(255, 255, 255);
            btnStaffLogin.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnStaffLogin.HoverTextColor = Color.FromArgb(48, 49, 51);
            btnStaffLogin.InfoColor = Color.FromArgb(144, 147, 153);
            btnStaffLogin.Location = new Point(50, 95);
            btnStaffLogin.Name = "btnStaffLogin";
            btnStaffLogin.PrimaryColor = Color.FromArgb(13, 148, 136);
            btnStaffLogin.Size = new Size(330, 48);
            btnStaffLogin.SuccessColor = Color.FromArgb(103, 194, 58);
            btnStaffLogin.TabIndex = 3;
            btnStaffLogin.Text = "STAFF LOGIN";
            btnStaffLogin.TextColor = Color.White;
            btnStaffLogin.WarningColor = Color.FromArgb(230, 162, 60);
            btnStaffLogin.Click += btnStaffLogin_Click;
            // 
            // btnOwnerLogin
            // 
            btnOwnerLogin.BorderColor = Color.FromArgb(220, 223, 230);
            btnOwnerLogin.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            btnOwnerLogin.DangerColor = Color.FromArgb(245, 108, 108);
            btnOwnerLogin.DefaultColor = Color.FromArgb(255, 255, 255);
            btnOwnerLogin.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnOwnerLogin.HoverTextColor = Color.FromArgb(48, 49, 51);
            btnOwnerLogin.InfoColor = Color.FromArgb(144, 147, 153);
            btnOwnerLogin.Location = new Point(50, 340);
            btnOwnerLogin.Name = "btnOwnerLogin";
            btnOwnerLogin.PrimaryColor = Color.FromArgb(30, 58, 138);
            btnOwnerLogin.Size = new Size(330, 48);
            btnOwnerLogin.SuccessColor = Color.FromArgb(103, 194, 58);
            btnOwnerLogin.TabIndex = 4;
            btnOwnerLogin.Text = "OWNER LOGIN";
            btnOwnerLogin.TextColor = Color.White;
            btnOwnerLogin.WarningColor = Color.FromArgb(230, 162, 60);
            btnOwnerLogin.Click += btnOwnerLogin_Click;
            // 
            // lblSelectName
            // 
            lblSelectName.AutoSize = true;
            lblSelectName.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSelectName.Location = new Point(50, 195);
            lblSelectName.Name = "lblSelectName";
            lblSelectName.Size = new Size(84, 17);
            lblSelectName.TabIndex = 5;
            lblSelectName.Text = "Select Name";
            // 
            // cmbUserName
            // 
            cmbUserName.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUserName.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbUserName.FormattingEnabled = true;
            cmbUserName.Location = new Point(50, 220);
            cmbUserName.Name = "cmbUserName";
            cmbUserName.Size = new Size(315, 28);
            cmbUserName.TabIndex = 6;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(430, 440);
            Controls.Add(cmbUserName);
            Controls.Add(lblSelectName);
            Controls.Add(btnOwnerLogin);
            Controls.Add(btnStaffLogin);
            Controls.Add(txtOwnerPass);
            Controls.Add(lblPassword);
            Controls.Add(lblOwner);
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Moto Parts POS - Login";
            FormClosing += LoginForm_FormClosing;
            Load += LoginForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblOwner;
        private Label lblPassword;
        private TextBox txtOwnerPass;
        private ReaLTaiizor.Controls.HopeButton btnStaffLogin;
        private ReaLTaiizor.Controls.HopeButton btnOwnerLogin;
        private Label lblSelectName;
        private ComboBox cmbUserName;
    }
}