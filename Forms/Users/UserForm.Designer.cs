using CafeManagement.Helpers;

namespace CafeManagement.Forms.Users
{
    partial class UserForm
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle = null!;
        private Label lblUserCount = null!;
        private Label AccountLabel = null!;
        private Label PasswordLabel = null!;
        private Label UsernameDisplayLabel = null!;
        private Label AuthorityLabel = null!;
        private TextBox AccountNameTB = null!;
        private TextBox PasswordTB = null!;
        private TextBox UsernameDisplayTB = null!;
        private ComboBox UsernameCB = null!;
        private Button AddButton = null!;
        private Button DeleteButton = null!;
        private Button ChangeButton = null!;
        private Button ChangePasswordButton = null!;
        private DataGridView UserData = null!;
        private DataGridViewTextBoxColumn Id = null!;
        private DataGridViewTextBoxColumn Username = null!;
        private DataGridViewTextBoxColumn Password = null!;
        private DataGridViewTextBoxColumn FullName = null!;
        private DataGridViewTextBoxColumn Role = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.Text = "User Management";
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Theme.Cream;
            this.Padding = new Padding(28, 20, 28, 20);

            lblTitle = new Label
            {
                Text = "Users",
                Font = Theme.MakeFont(20, FontStyle.Bold),
                ForeColor = Theme.TextDark,
                Dock = DockStyle.Top,
                Height = 44,
                TextAlign = ContentAlignment.MiddleLeft,
            };

            var pnlTopSpacer = new Panel
            {
                Dock = DockStyle.Top,
                Height = 14,
                BackColor = Theme.Cream,
            };

            var pnlMain = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Cream,
            };

            UserData = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AutoGenerateColumns = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                MultiSelect = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                Font = Theme.MakeFont(10),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                EnableHeadersVisualStyles = false,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = Theme.Border,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 42,
            };
            UserData.RowTemplate.Height = 40;

            Id = new DataGridViewTextBoxColumn
            {
                Name = "Id",
                HeaderText = "ID",
                DataPropertyName = "Id",
                FillWeight = 10,
                ReadOnly = true,
            };
            Username = new DataGridViewTextBoxColumn
            {
                Name = "Username",
                HeaderText = "Username",
                DataPropertyName = "Username",
                FillWeight = 24,
                ReadOnly = true,
            };
            Password = new DataGridViewTextBoxColumn
            {
                Name = "Password",
                HeaderText = "Password",
                DataPropertyName = "Password",
                FillWeight = 22,
                ReadOnly = true,
            };
            FullName = new DataGridViewTextBoxColumn
            {
                Name = "FullName",
                HeaderText = "Full Name",
                DataPropertyName = "FullName",
                FillWeight = 28,
                ReadOnly = true,
            };
            Role = new DataGridViewTextBoxColumn
            {
                Name = "Role",
                HeaderText = "Role",
                DataPropertyName = "Role",
                FillWeight = 16,
                ReadOnly = true,
            };
            UserData.Columns.AddRange(new DataGridViewColumn[] { Id, Username, Password, FullName, Role });

            UserData.ColumnHeadersDefaultCellStyle.BackColor = Theme.HeaderBack;
            UserData.ColumnHeadersDefaultCellStyle.ForeColor = Theme.TextMuted;
            UserData.ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.HeaderBack;
            UserData.ColumnHeadersDefaultCellStyle.SelectionForeColor = Theme.TextMuted;
            UserData.ColumnHeadersDefaultCellStyle.Font = Theme.MakeFont(9.5f, FontStyle.Bold);
            UserData.ColumnHeadersDefaultCellStyle.Padding = new Padding(12, 0, 12, 0);
            UserData.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            UserData.DefaultCellStyle.ForeColor = Theme.TextDark;
            UserData.DefaultCellStyle.SelectionBackColor = Theme.SelectedRow;
            UserData.DefaultCellStyle.SelectionForeColor = Theme.TextDark;
            UserData.DefaultCellStyle.Padding = new Padding(12, 0, 12, 0);

            UserData.CellClick += UserData_CellClick;
            UserData.CellContentClick += UserData_CellContentClick;

            var pnlBottom = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 40,
                BackColor = Color.White,
            };

            lblUserCount = new Label
            {
                Text = "0 users",
                Font = Theme.MakeFont(9),
                ForeColor = Theme.TextMuted,
                Location = new Point(14, 12),
                AutoSize = true,
            };
            pnlBottom.Controls.Add(lblUserCount);

            var pnlLeft = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Border,
                Padding = new Padding(1),
            };
            pnlLeft.Controls.Add(UserData);
            pnlLeft.Controls.Add(pnlBottom);

            var spacer = new Panel
            {
                Dock = DockStyle.Right,
                Width = 18,
                BackColor = Theme.Cream,
            };

            var pnlRight = new Panel
            {
                Dock = DockStyle.Right,
                Width = 310,
                BackColor = Theme.Border,
                Padding = new Padding(1),
            };

            var pnlForm = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
            };

            var lblForm = new Label
            {
                Text = "Account details",
                Font = Theme.MakeFont(12, FontStyle.Bold),
                ForeColor = Theme.TextDark,
                Location = new Point(24, 20),
                AutoSize = true,
            };

            AccountLabel = new Label
            {
                Text = "Username",
                Font = Theme.MakeFont(9),
                ForeColor = Theme.TextMuted,
                Location = new Point(24, 62),
                AutoSize = true,
            };
            AccountNameTB = new TextBox
            {
                Font = Theme.MakeFont(10.5f),
                Location = new Point(24, 84),
                Width = 260,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
            };

            PasswordLabel = new Label
            {
                Text = "Password",
                Font = Theme.MakeFont(9),
                ForeColor = Theme.TextMuted,
                Location = new Point(24, 126),
                AutoSize = true,
            };
            PasswordTB = new TextBox
            {
                Font = Theme.MakeFont(10.5f),
                Location = new Point(24, 148),
                Width = 260,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
            };

            UsernameDisplayLabel = new Label
            {
                Text = "Full Name",
                Font = Theme.MakeFont(9),
                ForeColor = Theme.TextMuted,
                Location = new Point(24, 190),
                AutoSize = true,
            };
            UsernameDisplayTB = new TextBox
            {
                Font = Theme.MakeFont(10.5f),
                Location = new Point(24, 212),
                Width = 260,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
            };

            AuthorityLabel = new Label
            {
                Text = "Role",
                Font = Theme.MakeFont(9),
                ForeColor = Theme.TextMuted,
                Location = new Point(24, 254),
                AutoSize = true,
            };
            UsernameCB = new ComboBox
            {
                Font = Theme.MakeFont(10.5f),
                Location = new Point(24, 276),
                Width = 260,
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = Theme.TextDark,
            };

            AddButton = new Button { Text = "Thêm", Location = new Point(24, 330), Size = new Size(125, 38) };
            Theme.Primary(AddButton);
            AddButton.Click += AddButton_Click;

            ChangeButton = new Button { Text = "Sửa", Location = new Point(159, 330), Size = new Size(125, 38) };
            Theme.Outline(ChangeButton, Theme.Caramel);
            ChangeButton.Click += ChangeButton_Click;

            ChangePasswordButton = new Button { Text = "Đổi mật khẩu", Location = new Point(24, 376), Size = new Size(125, 38) };
            Theme.Outline(ChangePasswordButton, Theme.TextMuted);
            ChangePasswordButton.Font = Theme.MakeFont(9.5f, FontStyle.Bold);
            ChangePasswordButton.Click += ChangePasswordButton_Click;

            DeleteButton = new Button { Text = "Xóa", Location = new Point(159, 376), Size = new Size(125, 38) };
            Theme.Outline(DeleteButton, Theme.Danger);
            DeleteButton.Click += DeleteButton_Click;

            pnlForm.Controls.AddRange(new Control[]
            {
                lblForm,
                AccountLabel, AccountNameTB,
                PasswordLabel, PasswordTB,
                UsernameDisplayLabel, UsernameDisplayTB,
                AuthorityLabel, UsernameCB,
                AddButton, ChangeButton, ChangePasswordButton, DeleteButton,
            });
            pnlRight.Controls.Add(pnlForm);

            pnlMain.Controls.Add(pnlLeft);
            pnlMain.Controls.Add(spacer);
            pnlMain.Controls.Add(pnlRight);

            this.Controls.Add(pnlMain);
            this.Controls.Add(pnlTopSpacer);
            this.Controls.Add(lblTitle);

            this.Load += UserForm_Load_1;
        }
    }
}
