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
            DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle cellStyle = new DataGridViewCellStyle();
            pnlLeft = new Panel();
            pnlBottom = new Panel();
            lblUserCount = new Label();
            UserData = new DataGridView();
            Id = new DataGridViewTextBoxColumn();
            Username = new DataGridViewTextBoxColumn();
            Password = new DataGridViewTextBoxColumn();
            FullName = new DataGridViewTextBoxColumn();
            Role = new DataGridViewTextBoxColumn();
            pnlRight = new Panel();
            AccountLabel = new Label();
            PasswordLabel = new Label();
            UsernameDisplayLabel = new Label();
            AuthorityLabel = new Label();
            AccountNameTB = new TextBox();
            PasswordTB = new TextBox();
            UsernameDisplayTB = new TextBox();
            UsernameCB = new ComboBox();
            CoffeeLabel = new Label();
            AddButton = new Button();
            DeleteButton = new Button();
            ChangeButton = new Button();
            ChangePasswordButton = new Button();
            pnlLeft.SuspendLayout();
            pnlBottom.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)UserData).BeginInit();
            pnlRight.SuspendLayout();
            SuspendLayout();
            // 
            // pnlLeft
            // 
            pnlLeft.BackColor = Color.FromArgb(245, 240, 235);
            pnlLeft.Controls.Add(UserData);
            pnlLeft.Controls.Add(pnlBottom);
            pnlLeft.Dock = DockStyle.Fill;
            pnlLeft.Location = new Point(0, 0);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Padding = new Padding(16, 16, 8, 16);
            pnlLeft.Size = new Size(536, 620);
            pnlLeft.TabIndex = 0;
            // 
            // pnlBottom
            // 
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Height = 32;
            pnlBottom.Location = new Point(16, 572);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Controls.Add(lblUserCount);
            pnlBottom.TabIndex = 1;
            // 
            // lblUserCount
            // 
            lblUserCount.AutoSize = true;
            lblUserCount.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUserCount.ForeColor = Color.FromArgb(101, 67, 33);
            lblUserCount.Location = new Point(2, 8);
            lblUserCount.Name = "lblUserCount";
            lblUserCount.Size = new Size(56, 20);
            lblUserCount.TabIndex = 0;
            lblUserCount.Text = "0 users";
            // 
            // UserData
            // 
            UserData.AllowUserToAddRows = false;
            UserData.AllowUserToDeleteRows = false;
            UserData.AllowUserToResizeRows = false;
            UserData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            UserData.BackgroundColor = Color.White;
            UserData.BorderStyle = BorderStyle.FixedSingle;
            UserData.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            headerStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = Color.FromArgb(101, 67, 33);
            headerStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            headerStyle.ForeColor = Color.White;
            headerStyle.Padding = new Padding(8, 0, 8, 0);
            headerStyle.SelectionBackColor = Color.FromArgb(101, 67, 33);
            headerStyle.SelectionForeColor = Color.White;
            headerStyle.WrapMode = DataGridViewTriState.False;
            UserData.ColumnHeadersDefaultCellStyle = headerStyle;
            UserData.ColumnHeadersHeight = 40;
            UserData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            UserData.Columns.AddRange(new DataGridViewColumn[] { Id, Username, Password, FullName, Role });
            cellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            cellStyle.BackColor = Color.White;
            cellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cellStyle.ForeColor = Color.FromArgb(52, 37, 30);
            cellStyle.Padding = new Padding(8, 0, 8, 0);
            cellStyle.SelectionBackColor = Color.FromArgb(245, 232, 215);
            cellStyle.SelectionForeColor = Color.FromArgb(52, 37, 30);
            cellStyle.WrapMode = DataGridViewTriState.False;
            UserData.DefaultCellStyle = cellStyle;
            UserData.Dock = DockStyle.Fill;
            UserData.EnableHeadersVisualStyles = false;
            UserData.GridColor = Color.FromArgb(232, 223, 212);
            UserData.Location = new Point(16, 16);
            UserData.MultiSelect = false;
            UserData.Name = "UserData";
            UserData.ReadOnly = true;
            UserData.RowHeadersVisible = false;
            UserData.RowTemplate.Height = 36;
            UserData.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            UserData.Size = new Size(512, 556);
            UserData.TabIndex = 11;
            UserData.CellClick += UserData_CellClick;
            UserData.CellContentClick += UserData_CellContentClick;
            UserData.CellFormatting += UserData_CellFormatting;
            // 
            // Id
            // 
            Id.DataPropertyName = "Id";
            Id.FillWeight = 12F;
            Id.HeaderText = "ID";
            Id.MinimumWidth = 8;
            Id.Name = "Id";
            Id.ReadOnly = true;
            // 
            // Username
            // 
            Username.DataPropertyName = "Username";
            Username.FillWeight = 24F;
            Username.HeaderText = "Username";
            Username.MinimumWidth = 8;
            Username.Name = "Username";
            Username.ReadOnly = true;
            // 
            // Password
            // 
            Password.DataPropertyName = "Password";
            Password.FillWeight = 20F;
            Password.HeaderText = "Password";
            Password.MinimumWidth = 8;
            Password.Name = "Password";
            Password.ReadOnly = true;
            // 
            // FullName
            // 
            FullName.DataPropertyName = "FullName";
            FullName.FillWeight = 28F;
            FullName.HeaderText = "FullName";
            FullName.MinimumWidth = 8;
            FullName.Name = "FullName";
            FullName.ReadOnly = true;
            // 
            // Role
            // 
            Role.DataPropertyName = "Role";
            Role.FillWeight = 16F;
            Role.HeaderText = "Role";
            Role.MinimumWidth = 8;
            Role.Name = "Role";
            Role.ReadOnly = true;
            // 
            // pnlRight
            // 
            pnlRight.BackColor = Color.FromArgb(245, 240, 235);
            pnlRight.Controls.Add(CoffeeLabel);
            pnlRight.Controls.Add(ChangePasswordButton);
            pnlRight.Controls.Add(ChangeButton);
            pnlRight.Controls.Add(DeleteButton);
            pnlRight.Controls.Add(AddButton);
            pnlRight.Controls.Add(AuthorityLabel);
            pnlRight.Controls.Add(UsernameCB);
            pnlRight.Controls.Add(UsernameDisplayTB);
            pnlRight.Controls.Add(PasswordTB);
            pnlRight.Controls.Add(AccountNameTB);
            pnlRight.Controls.Add(UsernameDisplayLabel);
            pnlRight.Controls.Add(PasswordLabel);
            pnlRight.Controls.Add(AccountLabel);
            pnlRight.Dock = DockStyle.Right;
            pnlRight.Location = new Point(536, 0);
            pnlRight.Name = "pnlRight";
            pnlRight.Size = new Size(370, 620);
            pnlRight.TabIndex = 1;
            // 
            // AccountLabel
            // 
            AccountLabel.AutoSize = true;
            AccountLabel.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            AccountLabel.ForeColor = Color.FromArgb(80, 50, 20);
            AccountLabel.Location = new Point(16, 22);
            AccountLabel.Name = "AccountLabel";
            AccountLabel.Size = new Size(92, 23);
            AccountLabel.TabIndex = 0;
            AccountLabel.Text = "Username";
            AccountLabel.Click += AccountLabel_Click;
            // 
            // PasswordLabel
            // 
            PasswordLabel.AutoSize = true;
            PasswordLabel.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            PasswordLabel.ForeColor = Color.FromArgb(80, 50, 20);
            PasswordLabel.Location = new Point(16, 72);
            PasswordLabel.Name = "PasswordLabel";
            PasswordLabel.Size = new Size(86, 23);
            PasswordLabel.TabIndex = 1;
            PasswordLabel.Text = "Password";
            PasswordLabel.Click += PasswordLabel_Click;
            // 
            // UsernameDisplayLabel
            // 
            UsernameDisplayLabel.AutoSize = true;
            UsernameDisplayLabel.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            UsernameDisplayLabel.ForeColor = Color.FromArgb(80, 50, 20);
            UsernameDisplayLabel.Location = new Point(16, 122);
            UsernameDisplayLabel.Name = "UsernameDisplayLabel";
            UsernameDisplayLabel.Size = new Size(88, 23);
            UsernameDisplayLabel.TabIndex = 2;
            UsernameDisplayLabel.Text = "FullName";
            UsernameDisplayLabel.Click += UsernameDisplayLabel_Click;
            // 
            // AuthorityLabel
            // 
            AuthorityLabel.AutoSize = true;
            AuthorityLabel.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            AuthorityLabel.ForeColor = Color.FromArgb(80, 50, 20);
            AuthorityLabel.Location = new Point(16, 172);
            AuthorityLabel.Name = "AuthorityLabel";
            AuthorityLabel.Size = new Size(46, 23);
            AuthorityLabel.TabIndex = 12;
            AuthorityLabel.Text = "Role";
            AuthorityLabel.Click += AuthorityLabel_Click;
            // 
            // AccountNameTB
            // 
            AccountNameTB.BackColor = Color.White;
            AccountNameTB.BorderStyle = BorderStyle.FixedSingle;
            AccountNameTB.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            AccountNameTB.Location = new Point(124, 19);
            AccountNameTB.Name = "AccountNameTB";
            AccountNameTB.Size = new Size(228, 30);
            AccountNameTB.TabIndex = 3;
            AccountNameTB.TextChanged += AccountNameTB_TextChanged;
            // 
            // PasswordTB
            // 
            PasswordTB.BackColor = Color.White;
            PasswordTB.BorderStyle = BorderStyle.FixedSingle;
            PasswordTB.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            PasswordTB.Location = new Point(124, 69);
            PasswordTB.Name = "PasswordTB";
            PasswordTB.PasswordChar = '●';
            PasswordTB.PlaceholderText = "Để trống nếu giữ mật khẩu cũ";
            PasswordTB.Size = new Size(228, 30);
            PasswordTB.TabIndex = 4;
            PasswordTB.TextChanged += PasswordTB_TextChanged;
            // 
            // UsernameDisplayTB
            // 
            UsernameDisplayTB.BackColor = Color.White;
            UsernameDisplayTB.BorderStyle = BorderStyle.FixedSingle;
            UsernameDisplayTB.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            UsernameDisplayTB.Location = new Point(124, 119);
            UsernameDisplayTB.Name = "UsernameDisplayTB";
            UsernameDisplayTB.Size = new Size(228, 30);
            UsernameDisplayTB.TabIndex = 5;
            UsernameDisplayTB.TextChanged += UsernameDisplayTB_TextChanged;
            // 
            // UsernameCB
            // 
            UsernameCB.BackColor = Color.White;
            UsernameCB.DropDownStyle = ComboBoxStyle.DropDownList;
            UsernameCB.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            UsernameCB.FormattingEnabled = true;
            UsernameCB.Location = new Point(124, 169);
            UsernameCB.Name = "UsernameCB";
            UsernameCB.Size = new Size(228, 31);
            UsernameCB.TabIndex = 6;
            UsernameCB.SelectedIndexChanged += UsernameCB_SelectedIndexChanged;
            // 
            // CoffeeLabel
            // 
            CoffeeLabel.Font = new Font("Freestyle Script", 40F, FontStyle.Bold, GraphicsUnit.Point, 0);
            CoffeeLabel.ForeColor = Color.FromArgb(101, 67, 33);
            CoffeeLabel.Location = new Point(16, 224);
            CoffeeLabel.Name = "CoffeeLabel";
            CoffeeLabel.Size = new Size(336, 92);
            CoffeeLabel.TabIndex = 13;
            CoffeeLabel.Text = "- Coffee☕-";
            CoffeeLabel.TextAlign = ContentAlignment.MiddleCenter;
            CoffeeLabel.Click += CoffeeLabel_Click;
            // 
            // AddButton
            // 
            AddButton.BackColor = Color.FromArgb(101, 67, 33);
            AddButton.Cursor = Cursors.Hand;
            AddButton.FlatAppearance.BorderSize = 0;
            AddButton.FlatStyle = FlatStyle.Flat;
            AddButton.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            AddButton.ForeColor = Color.White;
            AddButton.Location = new Point(16, 336);
            AddButton.Name = "AddButton";
            AddButton.Size = new Size(160, 56);
            AddButton.TabIndex = 7;
            AddButton.Text = "Thêm";
            AddButton.UseVisualStyleBackColor = false;
            AddButton.Click += AddButton_Click;
            // 
            // DeleteButton
            // 
            DeleteButton.BackColor = Color.FromArgb(180, 50, 45);
            DeleteButton.Cursor = Cursors.Hand;
            DeleteButton.FlatAppearance.BorderSize = 0;
            DeleteButton.FlatStyle = FlatStyle.Flat;
            DeleteButton.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            DeleteButton.ForeColor = Color.White;
            DeleteButton.Location = new Point(192, 336);
            DeleteButton.Name = "DeleteButton";
            DeleteButton.Size = new Size(160, 56);
            DeleteButton.TabIndex = 8;
            DeleteButton.Text = "Xóa";
            DeleteButton.UseVisualStyleBackColor = false;
            DeleteButton.Click += DeleteButton_Click;
            // 
            // ChangeButton
            // 
            ChangeButton.BackColor = Color.FromArgb(101, 67, 33);
            ChangeButton.Cursor = Cursors.Hand;
            ChangeButton.FlatAppearance.BorderSize = 0;
            ChangeButton.FlatStyle = FlatStyle.Flat;
            ChangeButton.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ChangeButton.ForeColor = Color.White;
            ChangeButton.Location = new Point(16, 408);
            ChangeButton.Name = "ChangeButton";
            ChangeButton.Size = new Size(160, 56);
            ChangeButton.TabIndex = 9;
            ChangeButton.Text = "Sửa";
            ChangeButton.UseVisualStyleBackColor = false;
            ChangeButton.Click += ChangeButton_Click;
            // 
            // ChangePasswordButton
            // 
            ChangePasswordButton.BackColor = Color.FromArgb(101, 67, 33);
            ChangePasswordButton.Cursor = Cursors.Hand;
            ChangePasswordButton.FlatAppearance.BorderSize = 0;
            ChangePasswordButton.FlatStyle = FlatStyle.Flat;
            ChangePasswordButton.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ChangePasswordButton.ForeColor = Color.White;
            ChangePasswordButton.Location = new Point(192, 408);
            ChangePasswordButton.Name = "ChangePasswordButton";
            ChangePasswordButton.Size = new Size(160, 56);
            ChangePasswordButton.TabIndex = 10;
            ChangePasswordButton.Text = "Đổi mật khẩu";
            ChangePasswordButton.UseVisualStyleBackColor = false;
            ChangePasswordButton.Click += ChangePasswordButton_Click;
            // 
            // UserForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 240, 235);
            ClientSize = new Size(906, 620);
            Controls.Add(pnlLeft);
            Controls.Add(pnlRight);
            FormBorderStyle = FormBorderStyle.None;
            Name = "UserForm";
            Text = "UserForm";
            Load += UserForm_Load_1;
            pnlLeft.ResumeLayout(false);
            pnlBottom.ResumeLayout(false);
            pnlBottom.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)UserData).EndInit();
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
        private ComboBox UsernameCB;
        private Button AddButton;
        private Button DeleteButton;
        private Button ChangeButton;
        private Button ChangePasswordButton;
        private DataGridView UserData;
        private Label AuthorityLabel;
        private Label CoffeeLabel;
        private DataGridViewTextBoxColumn Id;
        private DataGridViewTextBoxColumn Username;
        private DataGridViewTextBoxColumn Password;
        private DataGridViewTextBoxColumn FullName;
        private DataGridViewTextBoxColumn Role;
    }
}
