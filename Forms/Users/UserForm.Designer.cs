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
            AccountLabel = new Label();
            PasswordLabel = new Label();
            UsernameDisplayLabel = new Label();
            AccountNameTB = new TextBox();
            PasswordTB = new TextBox();
            UsernameDisplayTB = new TextBox();
            UsernameCB = new ComboBox();
            AddButton = new Button();
            DeleteButton = new Button();
            ChangeButton = new Button();
            ChangePasswordButton = new Button();
            UserData = new DataGridView();
            Id = new DataGridViewTextBoxColumn();
            Username = new DataGridViewTextBoxColumn();
            Password = new DataGridViewTextBoxColumn();
            FullName = new DataGridViewTextBoxColumn();
            Role = new DataGridViewTextBoxColumn();
            AuthorityLabel = new Label();
            CoffeeLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)UserData).BeginInit();
            SuspendLayout();
            // 
            // AccountLabel
            // 
            AccountLabel.AutoSize = true;
            AccountLabel.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            AccountLabel.Location = new Point(513, 11);
            AccountLabel.Name = "AccountLabel";
            AccountLabel.Size = new Size(104, 28);
            AccountLabel.TabIndex = 0;
            AccountLabel.Text = "Username";
            AccountLabel.Click += AccountLabel_Click;
            // 
            // PasswordLabel
            // 
            PasswordLabel.AutoSize = true;
            PasswordLabel.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            PasswordLabel.Location = new Point(520, 66);
            PasswordLabel.Name = "PasswordLabel";
            PasswordLabel.Size = new Size(97, 28);
            PasswordLabel.TabIndex = 1;
            PasswordLabel.Text = "Password";
            PasswordLabel.Click += PasswordLabel_Click;
            // 
            // UsernameDisplayLabel
            // 
            UsernameDisplayLabel.AutoSize = true;
            UsernameDisplayLabel.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            UsernameDisplayLabel.Location = new Point(519, 121);
            UsernameDisplayLabel.Name = "UsernameDisplayLabel";
            UsernameDisplayLabel.Size = new Size(98, 28);
            UsernameDisplayLabel.TabIndex = 2;
            UsernameDisplayLabel.Text = "FullName";
            UsernameDisplayLabel.Click += UsernameDisplayLabel_Click;
            // 
            // AccountNameTB
            // 
            AccountNameTB.BackColor = SystemColors.Info;
            AccountNameTB.BorderStyle = BorderStyle.FixedSingle;
            AccountNameTB.Location = new Point(623, 12);
            AccountNameTB.Name = "AccountNameTB";
            AccountNameTB.Size = new Size(238, 31);
            AccountNameTB.TabIndex = 3;
            AccountNameTB.TextChanged += AccountNameTB_TextChanged;
            // 
            // PasswordTB
            // 
            PasswordTB.BackColor = SystemColors.Info;
            PasswordTB.BorderStyle = BorderStyle.FixedSingle;
            PasswordTB.Location = new Point(623, 67);
            PasswordTB.Name = "PasswordTB";
            PasswordTB.Size = new Size(238, 31);
            PasswordTB.TabIndex = 4;
            PasswordTB.TextChanged += PasswordTB_TextChanged;
            // 
            // UsernameDisplayTB
            // 
            UsernameDisplayTB.BackColor = SystemColors.Info;
            UsernameDisplayTB.BorderStyle = BorderStyle.FixedSingle;
            UsernameDisplayTB.Location = new Point(623, 122);
            UsernameDisplayTB.Name = "UsernameDisplayTB";
            UsernameDisplayTB.Size = new Size(238, 31);
            UsernameDisplayTB.TabIndex = 5;
            UsernameDisplayTB.TextChanged += UsernameDisplayTB_TextChanged;
            // 
            // UsernameCB
            // 
            UsernameCB.BackColor = SystemColors.Info;
            UsernameCB.FormattingEnabled = true;
            UsernameCB.Location = new Point(623, 178);
            UsernameCB.Name = "UsernameCB";
            UsernameCB.Size = new Size(238, 33);
            UsernameCB.TabIndex = 6;
            UsernameCB.SelectedIndexChanged += UsernameCB_SelectedIndexChanged;
            // 
            // AddButton
            // 
            AddButton.BackColor = Color.FromArgb(101, 67, 33);
            AddButton.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            AddButton.ForeColor = Color.White;
            AddButton.Location = new Point(515, 418);
            AddButton.Name = "AddButton";
            AddButton.Size = new Size(156, 92);
            AddButton.TabIndex = 7;
            AddButton.Text = "Thêm";
            AddButton.UseVisualStyleBackColor = false;
            AddButton.Click += AddButton_Click;
            // 
            // DeleteButton
            // 
            DeleteButton.BackColor = Color.FromArgb(101, 67, 33);
            DeleteButton.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            DeleteButton.ForeColor = Color.White;
            DeleteButton.Location = new Point(696, 418);
            DeleteButton.Name = "DeleteButton";
            DeleteButton.Size = new Size(156, 92);
            DeleteButton.TabIndex = 8;
            DeleteButton.Text = "Xóa";
            DeleteButton.UseVisualStyleBackColor = false;
            DeleteButton.Click += DeleteButton_Click;
            // 
            // ChangeButton
            // 
            ChangeButton.BackColor = Color.FromArgb(101, 67, 33);
            ChangeButton.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ChangeButton.ForeColor = Color.White;
            ChangeButton.Location = new Point(515, 530);
            ChangeButton.Name = "ChangeButton";
            ChangeButton.Size = new Size(156, 92);
            ChangeButton.TabIndex = 9;
            ChangeButton.Text = "Sửa";
            ChangeButton.UseVisualStyleBackColor = false;
            ChangeButton.Click += ChangeButton_Click;
            // 
            // ChangePasswordButton
            // 
            ChangePasswordButton.BackColor = Color.FromArgb(101, 67, 33);
            ChangePasswordButton.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ChangePasswordButton.ForeColor = Color.White;
            ChangePasswordButton.Location = new Point(696, 530);
            ChangePasswordButton.Name = "ChangePasswordButton";
            ChangePasswordButton.Size = new Size(156, 92);
            ChangePasswordButton.TabIndex = 10;
            ChangePasswordButton.Text = "Đổi mật khẩu";
            ChangePasswordButton.UseVisualStyleBackColor = false;
            ChangePasswordButton.Click += ChangePasswordButton_Click;
            // 
            // UserData
            // 
            UserData.AllowUserToAddRows = false;
            UserData.AllowUserToDeleteRows = false;
            UserData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            UserData.BackgroundColor = SystemColors.Info;
            UserData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            UserData.Columns.AddRange(new DataGridViewColumn[] { Id, Username, Password, FullName, Role });
            UserData.GridColor = Color.Wheat;
            UserData.Location = new Point(12, 12);
            UserData.Name = "UserData";
            UserData.ReadOnly = true;
            UserData.RowHeadersVisible = false;
            UserData.RowHeadersWidth = 62;
            UserData.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            UserData.Size = new Size(482, 650);
            UserData.TabIndex = 11;
            UserData.CellClick += UserData_CellClick;
            UserData.CellContentClick += UserData_CellContentClick;
            // 
            // Id
            // 
            Id.DataPropertyName = "Id";
            Id.HeaderText = "ID";
            Id.MinimumWidth = 8;
            Id.Name = "Id";
            Id.ReadOnly = true;
            // 
            // Username
            // 
            Username.DataPropertyName = "Username";
            Username.HeaderText = "Username";
            Username.MinimumWidth = 8;
            Username.Name = "Username";
            Username.ReadOnly = true;
            // 
            // Password
            // 
            Password.DataPropertyName = "Password";
            Password.HeaderText = "Password";
            Password.MinimumWidth = 8;
            Password.Name = "Password";
            Password.ReadOnly = true;
            // 
            // FullName
            // 
            FullName.DataPropertyName = "FullName";
            FullName.HeaderText = "FullName";
            FullName.MinimumWidth = 8;
            FullName.Name = "FullName";
            FullName.ReadOnly = true;
            // 
            // Role
            // 
            Role.DataPropertyName = "Role";
            Role.HeaderText = "Role";
            Role.MinimumWidth = 8;
            Role.Name = "Role";
            Role.ReadOnly = true;
            // 
            // AuthorityLabel
            // 
            AuthorityLabel.AutoSize = true;
            AuthorityLabel.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            AuthorityLabel.Location = new Point(566, 178);
            AuthorityLabel.Name = "AuthorityLabel";
            AuthorityLabel.Size = new Size(51, 28);
            AuthorityLabel.TabIndex = 12;
            AuthorityLabel.Text = "Role";
            AuthorityLabel.Click += AuthorityLabel_Click;
            // 
            // CoffeeLabel
            // 
            CoffeeLabel.Font = new Font("Freestyle Script", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            CoffeeLabel.ForeColor = Color.FromArgb(101, 67, 33);
            CoffeeLabel.Location = new Point(500, 262);
            CoffeeLabel.Name = "CoffeeLabel";
            CoffeeLabel.Size = new Size(394, 115);
            CoffeeLabel.TabIndex = 13;
            CoffeeLabel.Text = "- Coffee☕-";
            CoffeeLabel.Click += CoffeeLabel_Click;
            // 
            // UserForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 240, 235);
            ClientSize = new Size(906, 674);
            Controls.Add(CoffeeLabel);
            Controls.Add(AuthorityLabel);
            Controls.Add(UserData);
            Controls.Add(ChangePasswordButton);
            Controls.Add(ChangeButton);
            Controls.Add(DeleteButton);
            Controls.Add(AddButton);
            Controls.Add(UsernameCB);
            Controls.Add(UsernameDisplayTB);
            Controls.Add(PasswordTB);
            Controls.Add(AccountNameTB);
            Controls.Add(UsernameDisplayLabel);
            Controls.Add(PasswordLabel);
            Controls.Add(AccountLabel);
            FormBorderStyle = FormBorderStyle.None;
            Name = "UserForm";
            Text = "UserForm";
            Load += UserForm_Load_1;
            ((System.ComponentModel.ISupportInitialize)UserData).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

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