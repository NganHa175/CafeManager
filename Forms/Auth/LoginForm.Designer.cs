namespace CafeManagement.Forms.Auth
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
            pnlBrand = new Panel();
            lblTagline = new Label();
            lblBrand = new Label();
            lblCup = new Label();
            pnlLogin = new Panel();
            btnLogin = new Button();
            lblError = new Label();
            txtPassword = new TextBox();
            lblPassword = new Label();
            txtUsername = new TextBox();
            lblUsername = new Label();
            lblHint = new Label();
            lblWelcome = new Label();
            pnlBrand.SuspendLayout();
            pnlLogin.SuspendLayout();
            SuspendLayout();
            // 
            // pnlBrand
            // 
            pnlBrand.BackColor = Color.FromArgb(44, 30, 24);
            pnlBrand.Controls.Add(lblTagline);
            pnlBrand.Controls.Add(lblBrand);
            pnlBrand.Controls.Add(lblCup);
            pnlBrand.Dock = DockStyle.Left;
            pnlBrand.Location = new Point(0, 0);
            pnlBrand.Name = "pnlBrand";
            pnlBrand.Size = new Size(320, 440);
            pnlBrand.TabIndex = 0;
            // 
            // lblCup
            // 
            lblCup.AutoSize = true;
            lblCup.Font = new Font("Segoe UI Emoji", 36F, FontStyle.Regular, GraphicsUnit.Point);
            lblCup.ForeColor = Color.FromArgb(193, 125, 60);
            lblCup.Location = new Point(20, 60);
            lblCup.Name = "lblCup";
            lblCup.Size = new Size(92, 65);
            lblCup.TabIndex = 0;
            lblCup.Text = "☕";
            // 
            // lblBrand
            // 
            lblBrand.AutoSize = true;
            lblBrand.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point);
            lblBrand.ForeColor = Color.White;
            lblBrand.Location = new Point(36, 150);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(202, 37);
            lblBrand.TabIndex = 1;
            lblBrand.Text = "Cafe Manager";
            // 
            // lblTagline
            // 
            lblTagline.AutoSize = true;
            lblTagline.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblTagline.ForeColor = Color.FromArgb(200, 180, 165);
            lblTagline.Location = new Point(34, 215);
            lblTagline.MaximumSize = new Size(260, 0);
            lblTagline.Name = "lblTagline";
            lblTagline.Size = new Size(245, 38);
            lblTagline.TabIndex = 2;
            lblTagline.Text = "Quản lý thực đơn, bàn và đơn hàng trong một ứng dụng.";
            // 
            // pnlLogin
            // 
            pnlLogin.BackColor = Color.White;
            pnlLogin.Controls.Add(btnLogin);
            pnlLogin.Controls.Add(lblError);
            pnlLogin.Controls.Add(txtPassword);
            pnlLogin.Controls.Add(lblPassword);
            pnlLogin.Controls.Add(txtUsername);
            pnlLogin.Controls.Add(lblUsername);
            pnlLogin.Controls.Add(lblHint);
            pnlLogin.Controls.Add(lblWelcome);
            pnlLogin.Dock = DockStyle.Fill;
            pnlLogin.Location = new Point(320, 0);
            pnlLogin.Name = "pnlLogin";
            pnlLogin.Size = new Size(440, 440);
            pnlLogin.TabIndex = 1;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point);
            lblWelcome.ForeColor = Color.FromArgb(52, 37, 30);
            lblWelcome.Location = new Point(60, 60);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(206, 37);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Chào mừng trở lại";
            // 
            // lblHint
            // 
            lblHint.AutoSize = true;
            lblHint.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            lblHint.ForeColor = Color.FromArgb(125, 108, 96);
            lblHint.Location = new Point(62, 108);
            lblHint.Name = "lblHint";
            lblHint.Size = new Size(158, 19);
            lblHint.TabIndex = 1;
            lblHint.Text = "Đăng nhập vào tài khoản của bạn";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            lblUsername.ForeColor = Color.FromArgb(52, 37, 30);
            lblUsername.Location = new Point(60, 160);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(73, 17);
            lblUsername.TabIndex = 2;
            lblUsername.Text = "Tên đăng nhập";
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.FromArgb(250, 246, 240);
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            txtUsername.Location = new Point(60, 184);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(340, 27);
            txtUsername.TabIndex = 3;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            lblPassword.ForeColor = Color.FromArgb(52, 37, 30);
            lblPassword.Location = new Point(60, 232);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(70, 17);
            lblPassword.TabIndex = 4;
            lblPassword.Text = "Mật khẩu";
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.FromArgb(250, 246, 240);
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            txtPassword.Location = new Point(60, 256);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '●';
            txtPassword.Size = new Size(340, 27);
            txtPassword.TabIndex = 5;
            // 
            // lblError
            // 
            lblError.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblError.ForeColor = Color.FromArgb(192, 57, 43);
            lblError.Location = new Point(60, 298);
            lblError.Name = "lblError";
            lblError.Size = new Size(340, 22);
            lblError.TabIndex = 6;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(193, 125, 60);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(160, 98, 42);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(60, 328);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(340, 44);
            btnLogin.TabIndex = 7;
            btnLogin.Text = "Đăng nhập";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // LoginForm
            // 
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            ClientSize = new Size(760, 440);
            Controls.Add(pnlLogin);
            Controls.Add(pnlBrand);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cafe Manager - Đăng nhập";
            pnlBrand.ResumeLayout(false);
            pnlBrand.PerformLayout();
            pnlLogin.ResumeLayout(false);
            pnlLogin.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlBrand;
        private Label lblCup;
        private Label lblBrand;
        private Label lblTagline;
        private Panel pnlLogin;
        private Label lblWelcome;
        private Label lblHint;
        private Label lblUsername;
        private Label lblPassword;
        private Label lblError;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
    }
}
