namespace MotoPartsPOS
{
    partial class OwnerRegiserForm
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
            lblFullName = new Label();
            lblCreatePw = new Label();
            lblConfirmPw = new Label();
            txtOwnerName = new TextBox();
            txtPassword = new TextBox();
            txtConfirmPass = new TextBox();
            btnRegister = new ReaLTaiizor.Controls.HopeButton();
            SuspendLayout();
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.BackColor = Color.FromArgb(248, 250, 252);
            lblFullName.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFullName.Location = new Point(50, 100);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(115, 17);
            lblFullName.TabIndex = 1;
            lblFullName.Text = "Owner Full Name";
            // 
            // lblCreatePw
            // 
            lblCreatePw.AutoSize = true;
            lblCreatePw.BackColor = Color.FromArgb(248, 250, 252);
            lblCreatePw.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCreatePw.Location = new Point(50, 175);
            lblCreatePw.Name = "lblCreatePw";
            lblCreatePw.Size = new Size(109, 17);
            lblCreatePw.TabIndex = 2;
            lblCreatePw.Text = "Create Password";
            // 
            // lblConfirmPw
            // 
            lblConfirmPw.AutoSize = true;
            lblConfirmPw.BackColor = Color.FromArgb(248, 250, 252);
            lblConfirmPw.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblConfirmPw.Location = new Point(50, 250);
            lblConfirmPw.Name = "lblConfirmPw";
            lblConfirmPw.Size = new Size(120, 17);
            lblConfirmPw.TabIndex = 3;
            lblConfirmPw.Text = "Confirm Password";
            // 
            // txtOwnerName
            // 
            txtOwnerName.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtOwnerName.Location = new Point(50, 125);
            txtOwnerName.Name = "txtOwnerName";
            txtOwnerName.Size = new Size(330, 27);
            txtOwnerName.TabIndex = 4;
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassword.Location = new Point(50, 200);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(330, 27);
            txtPassword.TabIndex = 5;
            // 
            // txtConfirmPass
            // 
            txtConfirmPass.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtConfirmPass.Location = new Point(50, 275);
            txtConfirmPass.Name = "txtConfirmPass";
            txtConfirmPass.PasswordChar = '*';
            txtConfirmPass.Size = new Size(330, 27);
            txtConfirmPass.TabIndex = 6;
            // 
            // btnRegister
            // 
            btnRegister.BorderColor = Color.FromArgb(220, 223, 230);
            btnRegister.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            btnRegister.DangerColor = Color.FromArgb(245, 108, 108);
            btnRegister.DefaultColor = Color.FromArgb(255, 255, 255);
            btnRegister.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegister.HoverTextColor = Color.FromArgb(48, 49, 51);
            btnRegister.InfoColor = Color.FromArgb(144, 147, 153);
            btnRegister.Location = new Point(50, 335);
            btnRegister.Name = "btnRegister";
            btnRegister.PrimaryColor = Color.FromArgb(30, 58, 138);
            btnRegister.Size = new Size(330, 42);
            btnRegister.SuccessColor = Color.FromArgb(103, 194, 58);
            btnRegister.TabIndex = 7;
            btnRegister.Text = "Register & Start";
            btnRegister.TextColor = Color.White;
            btnRegister.WarningColor = Color.FromArgb(230, 162, 60);
            btnRegister.Click += btnRegister_Click;
            // 
            // OwnerRegiserForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(498, 567);
            Controls.Add(btnRegister);
            Controls.Add(txtConfirmPass);
            Controls.Add(txtPassword);
            Controls.Add(txtOwnerName);
            Controls.Add(lblConfirmPw);
            Controls.Add(lblCreatePw);
            Controls.Add(lblFullName);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "OwnerRegiserForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Owner Registration - First Time Setup";
            Load += OwnerRegiserForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblFullName;
        private Label lblCreatePw;
        private Label lblConfirmPw;
        private TextBox txtOwnerName;
        private TextBox txtPassword;
        private TextBox txtConfirmPass;
        private ReaLTaiizor.Controls.HopeButton btnRegister;
    }
}