using CafeManagement.Helpers;
namespace CafeManagement.Forms.Users
{
    partial class UserForm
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
            pnlLeft = new Panel();
            UserData = new DataGridView();
            Id = new DataGridViewTextBoxColumn();
            Username = new DataGridViewTextBoxColumn();
            Password = new DataGridViewTextBoxColumn();
            FullName = new DataGridViewTextBoxColumn();
            Role = new DataGridViewTextBoxColumn();
            pnlBottom = new Panel();
            lblUserCount = new Label();
            pnlRight = new Panel();
            ChangePasswordButton = new Button();
            ChangeButton = new Button();
            DeleteButton = new Button();
            AddButton = new Button();
            AuthorityLabel = new Label();
            cbbRole = new ComboBox();
            UsernameDisplayTB = new TextBox();
            PasswordTB = new TextBox();
            AccountNameTB = new TextBox();
            UsernameDisplayLabel = new Label();
            PasswordLabel = new Label();
            AccountLabel = new Label();
            pnlLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)UserData).BeginInit();
            pnlBottom.SuspendLayout();
            pnlRight.SuspendLayout();
            SuspendLayout();
            // 
            // pnlLeft
            // 
            pnlLeft.BackColor = Color.FromArgb(250, 246, 240);
            pnlLeft.Controls.Add(UserData);
            pnlLeft.Controls.Add(pnlBottom);
            pnlLeft.Dock = DockStyle.Fill;
            pnlLeft.Location = new Point(0, 0);
            pnlLeft.Margin = new Padding(3, 2, 3, 2);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Padding = new Padding(14, 12, 7, 12);
            pnlLeft.Size = new Size(469, 465);
            pnlLeft.TabIndex = 0;
            // 
            // UserData
            // 
            UserData.AllowUserToAddRows = false;
            UserData.AllowUserToDeleteRows = false;
            UserData.AllowUserToResizeRows = false;
            UserData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            UserData.BackgroundColor = Color.White;
            UserData.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(246, 238, 228);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(125, 108, 96);
            dataGridViewCellStyle3.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(246, 238, 228);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(125, 108, 96);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            UserData.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            UserData.ColumnHeadersHeight = 40;
            UserData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            UserData.Columns.AddRange(new DataGridViewColumn[] { Id, Username, Password, FullName, Role });
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.White;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(52, 37, 30);
            dataGridViewCellStyle4.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(250, 235, 218);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(52, 37, 30);
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            UserData.DefaultCellStyle = dataGridViewCellStyle4;
            UserData.Dock = DockStyle.Fill;
            UserData.EnableHeadersVisualStyles = false;
            UserData.GridColor = Color.FromArgb(232, 223, 212);
            UserData.Location = new Point(14, 12);
            UserData.Margin = new Padding(3, 2, 3, 2);
            UserData.MultiSelect = false;
            UserData.Name = "UserData";
            UserData.ReadOnly = true;
            UserData.RowHeadersVisible = false;
            UserData.RowTemplate.Height = 36;
            UserData.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            UserData.Size = new Size(448, 417);
            UserData.TabIndex = 11;
            UserData.CellClick += UserData_CellClick;
            UserData.CellFormatting += UserData_CellFormatting;
            // 
            // Id
            // 
            Id.DataPropertyName = "Id";
            Id.FillWeight = 12F;
            Id.HeaderText = "Mã";
            Id.MinimumWidth = 8;
            Id.Name = "Id";
            Id.ReadOnly = true;
            // 
            // Username
            // 
            Username.DataPropertyName = "Username";
            Username.FillWeight = 24F;
            Username.HeaderText = "Tên đăng nhập";
            Username.MinimumWidth = 8;
            Username.Name = "Username";
            Username.ReadOnly = true;
            // 
            // Password
            // 
            Password.DataPropertyName = "Password";
            Password.FillWeight = 20F;
            Password.HeaderText = "Mật khẩu";
            Password.MinimumWidth = 8;
            Password.Name = "Password";
            Password.ReadOnly = true;
            // 
            // FullName
            // 
            FullName.DataPropertyName = "FullName";
            FullName.FillWeight = 28F;
            FullName.HeaderText = "Họ tên";
            FullName.MinimumWidth = 8;
            FullName.Name = "FullName";
            FullName.ReadOnly = true;
            // 
            // Role
            // 
            Role.DataPropertyName = "Role";
            Role.FillWeight = 16F;
            Role.HeaderText = "Vai trò";
            Role.MinimumWidth = 8;
            Role.Name = "Role";
            Role.ReadOnly = true;
            // 
            // pnlBottom
            // 
            pnlBottom.Controls.Add(lblUserCount);
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Location = new Point(14, 429);
            pnlBottom.Margin = new Padding(3, 2, 3, 2);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Size = new Size(448, 24);
            pnlBottom.TabIndex = 1;
            // 
            // lblUserCount
            // 
            lblUserCount.AutoSize = true;
            lblUserCount.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUserCount.ForeColor = Color.FromArgb(101, 67, 33);
            lblUserCount.Location = new Point(2, 6);
            lblUserCount.Name = "lblUserCount";
            lblUserCount.Size = new Size(65, 15);
            lblUserCount.TabIndex = 0;
            lblUserCount.Text = "0 tài khoản";
            // 
            // pnlRight
            // 
            pnlRight.BackColor = Color.FromArgb(250, 246, 240);
            pnlRight.Controls.Add(ChangePasswordButton);
            pnlRight.Controls.Add(ChangeButton);
            pnlRight.Controls.Add(DeleteButton);
            pnlRight.Controls.Add(AddButton);
            pnlRight.Controls.Add(AuthorityLabel);
            pnlRight.Controls.Add(cbbRole);
            pnlRight.Controls.Add(UsernameDisplayTB);
            pnlRight.Controls.Add(PasswordTB);
            pnlRight.Controls.Add(AccountNameTB);
            pnlRight.Controls.Add(UsernameDisplayLabel);
            pnlRight.Controls.Add(PasswordLabel);
            pnlRight.Controls.Add(AccountLabel);
            pnlRight.Dock = DockStyle.Right;
            pnlRight.Location = new Point(469, 0);
            pnlRight.Margin = new Padding(3, 2, 3, 2);
            pnlRight.Name = "pnlRight";
            pnlRight.Size = new Size(324, 465);
            pnlRight.TabIndex = 1;
            // 
            // ChangePasswordButton
            // 
            ChangePasswordButton.BackColor = Color.White;
            ChangePasswordButton.Cursor = Cursors.Hand;
            ChangePasswordButton.FlatAppearance.BorderColor = Color.FromArgb(160, 98, 42);
            ChangePasswordButton.FlatStyle = FlatStyle.Flat;
            ChangePasswordButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            ChangePasswordButton.ForeColor = Color.FromArgb(160, 98, 42);
            ChangePasswordButton.Location = new Point(168, 306);
            ChangePasswordButton.Margin = new Padding(3, 2, 3, 2);
            ChangePasswordButton.Name = "ChangePasswordButton";
            ChangePasswordButton.Size = new Size(140, 42);
            ChangePasswordButton.TabIndex = 10;
            ChangePasswordButton.Text = "Đổi mật khẩu";
            ChangePasswordButton.UseVisualStyleBackColor = false;
            ChangePasswordButton.Click += ChangePasswordButton_Click;
            // 
            // ChangeButton
            // 
            ChangeButton.BackColor = Color.White;
            ChangeButton.Cursor = Cursors.Hand;
            ChangeButton.FlatAppearance.BorderColor = Color.FromArgb(193, 125, 60);
            ChangeButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(250, 243, 236);
            ChangeButton.FlatStyle = FlatStyle.Flat;
            ChangeButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            ChangeButton.ForeColor = Color.FromArgb(193, 125, 60);
            ChangeButton.Location = new Point(14, 306);
            ChangeButton.Margin = new Padding(3, 2, 3, 2);
            ChangeButton.Name = "ChangeButton";
            ChangeButton.Size = new Size(140, 42);
            ChangeButton.TabIndex = 9;
            ChangeButton.Text = "Sửa";
            ChangeButton.UseVisualStyleBackColor = false;
            ChangeButton.Click += ChangeButton_Click;
            // 
            // DeleteButton
            // 
            DeleteButton.BackColor = Color.FromArgb(192, 57, 43);
            DeleteButton.Cursor = Cursors.Hand;
            DeleteButton.FlatAppearance.BorderSize = 0;
            DeleteButton.FlatStyle = FlatStyle.Flat;
            DeleteButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            DeleteButton.ForeColor = Color.White;
            DeleteButton.Location = new Point(168, 252);
            DeleteButton.Margin = new Padding(3, 2, 3, 2);
            DeleteButton.Name = "DeleteButton";
            DeleteButton.Size = new Size(140, 42);
            DeleteButton.TabIndex = 8;
            DeleteButton.Text = "Xóa";
            DeleteButton.UseVisualStyleBackColor = false;
            DeleteButton.Click += DeleteButton_Click;
            // 
            // AddButton
            // 
            AddButton.BackColor = Color.FromArgb(193, 125, 60);
            AddButton.Cursor = Cursors.Hand;
            AddButton.FlatAppearance.BorderSize = 0;
            AddButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(160, 98, 42);
            AddButton.FlatStyle = FlatStyle.Flat;
            AddButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            AddButton.ForeColor = Color.White;
            AddButton.Location = new Point(14, 252);
            AddButton.Margin = new Padding(3, 2, 3, 2);
            AddButton.Name = "AddButton";
            AddButton.Size = new Size(140, 42);
            AddButton.TabIndex = 7;
            AddButton.Text = "Thêm";
            AddButton.UseVisualStyleBackColor = false;
            AddButton.Click += AddButton_Click;
            // 
            // AuthorityLabel
            // 
            AuthorityLabel.AutoSize = true;
            AuthorityLabel.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            AuthorityLabel.ForeColor = Color.FromArgb(80, 50, 20);
            AuthorityLabel.Location = new Point(5, 130);
            AuthorityLabel.Name = "AuthorityLabel";
            AuthorityLabel.Size = new Size(50, 19);
            AuthorityLabel.TabIndex = 12;
            AuthorityLabel.Text = "Vai trò";
            // 
            // cbbRole
            // 
            cbbRole.BackColor = Color.White;
            cbbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cbbRole.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbbRole.FormattingEnabled = true;
            cbbRole.Location = new Point(108, 127);
            cbbRole.Margin = new Padding(3, 2, 3, 2);
            cbbRole.Name = "cbbRole";
            cbbRole.Size = new Size(200, 25);
            cbbRole.TabIndex = 6;
            // 
            // UsernameDisplayTB
            // 
            UsernameDisplayTB.BackColor = Color.White;
            UsernameDisplayTB.BorderStyle = BorderStyle.FixedSingle;
            UsernameDisplayTB.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            UsernameDisplayTB.Location = new Point(108, 89);
            UsernameDisplayTB.Margin = new Padding(3, 2, 3, 2);
            UsernameDisplayTB.Name = "UsernameDisplayTB";
            UsernameDisplayTB.Size = new Size(200, 25);
            UsernameDisplayTB.TabIndex = 5;
            // 
            // PasswordTB
            // 
            PasswordTB.BackColor = Color.White;
            PasswordTB.BorderStyle = BorderStyle.FixedSingle;
            PasswordTB.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            PasswordTB.Location = new Point(108, 52);
            PasswordTB.Margin = new Padding(3, 2, 3, 2);
            PasswordTB.Name = "PasswordTB";
            PasswordTB.PasswordChar = '●';
            PasswordTB.PlaceholderText = "Để trống nếu giữ mật khẩu cũ";
            PasswordTB.Size = new Size(200, 25);
            PasswordTB.TabIndex = 4;
            // 
            // AccountNameTB
            // 
            AccountNameTB.BackColor = Color.White;
            AccountNameTB.BorderStyle = BorderStyle.FixedSingle;
            AccountNameTB.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            AccountNameTB.Location = new Point(108, 14);
            AccountNameTB.Margin = new Padding(3, 2, 3, 2);
            AccountNameTB.Name = "AccountNameTB";
            AccountNameTB.Size = new Size(200, 25);
            AccountNameTB.TabIndex = 3;
            // 
            // UsernameDisplayLabel
            // 
            UsernameDisplayLabel.AutoSize = true;
            UsernameDisplayLabel.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            UsernameDisplayLabel.ForeColor = Color.FromArgb(80, 50, 20);
            UsernameDisplayLabel.Location = new Point(5, 91);
            UsernameDisplayLabel.Name = "UsernameDisplayLabel";
            UsernameDisplayLabel.Size = new Size(51, 19);
            UsernameDisplayLabel.TabIndex = 2;
            UsernameDisplayLabel.Text = "Họ tên";
            // 
            // PasswordLabel
            // 
            PasswordLabel.AutoSize = true;
            PasswordLabel.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            PasswordLabel.ForeColor = Color.FromArgb(80, 50, 20);
            PasswordLabel.Location = new Point(5, 54);
            PasswordLabel.Name = "PasswordLabel";
            PasswordLabel.Size = new Size(68, 19);
            PasswordLabel.TabIndex = 1;
            PasswordLabel.Text = "Mật khẩu";
            // 
            // AccountLabel
            // 
            AccountLabel.AutoSize = true;
            AccountLabel.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            AccountLabel.ForeColor = Color.FromArgb(80, 50, 20);
            AccountLabel.Location = new Point(5, 16);
            AccountLabel.Name = "AccountLabel";
            AccountLabel.Size = new Size(102, 19);
            AccountLabel.TabIndex = 0;
            AccountLabel.Text = "Tên đăng nhập";
            // 
            // UserForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 246, 240);
            ClientSize = new Size(793, 465);
            Controls.Add(pnlLeft);
            Controls.Add(pnlRight);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(3, 2, 3, 2);
            Name = "UserForm";
            Text = "Quản lý tài khoản";
            Load += UserForm_Load_1;
            pnlLeft.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)UserData).EndInit();
            pnlBottom.ResumeLayout(false);
            pnlBottom.PerformLayout();
            pnlRight.ResumeLayout(false);
            pnlRight.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlLeft;
        private Panel pnlBottom;
        private Label lblUserCount;
        private Panel pnlRight;
        private Label AccountLabel;
        private Label PasswordLabel;
        private Label UsernameDisplayLabel;
        private TextBox AccountNameTB;
        private TextBox PasswordTB;
        private TextBox UsernameDisplayTB;
        private ComboBox cbbRole;
        private Button AddButton;
        private Button DeleteButton;
        private Button ChangeButton;
        private Button ChangePasswordButton;
        private DataGridView UserData;
        private Label AuthorityLabel;
        private DataGridViewTextBoxColumn Id;
        private DataGridViewTextBoxColumn Username;
        private DataGridViewTextBoxColumn Password;
        private DataGridViewTextBoxColumn FullName;
        private DataGridViewTextBoxColumn Role;
    }
}
