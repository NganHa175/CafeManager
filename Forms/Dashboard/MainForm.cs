using CafeManagement.Forms.Auth;
using CafeManagement.Helpers;

namespace CafeManagement.Forms.Dashboard
{
    public partial class MainForm : Form
    {
        private readonly int _currentUserId;
        private string _currentUserName;
        private string _currentUserRole;
        private bool IsAdmin => string.Equals(_currentUserRole, "Admin", StringComparison.OrdinalIgnoreCase);
        public bool IsLogout { get; private set; }

        public MainForm() : this("", "Staff", 0)
        {
        }

        public MainForm(string fullName, string role, int userId = 0)
        {
            InitializeComponent();
            _currentUserId = userId;
            _currentUserName = fullName;
            _currentUserRole = role;
        }

        private void RefreshUserHeader()
        {
            string roleDisplay = IsAdmin ? "Quản trị viên" : "Nhân viên";
            lblCurrentUser.Text = $"{roleDisplay}\n{_currentUserName}";
            btnUsers.Visible = IsAdmin;
            btnTables.Visible = IsAdmin;
            btnStatistics.Visible = IsAdmin;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            RefreshUserHeader();
            ToastForm.Success($"Xin chào, {_currentUserName}!");
            NavigateTo(IsAdmin ? "menu" : "orders");
        }

        private void ClearContent()
        {
            foreach (var c in pnlContent.Controls.Cast<Control>().ToList())
            {
                pnlContent.Controls.Remove(c);
                c.Dispose();
            }
        }

        private void ShowChildForm(Form form, Button activeBtn)
        {
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(form);
            form.Show();
            SetActiveButton(activeBtn);
        }

        private void NavigateTo(string section)
        {
            if ((section == "users" || section == "tables" || section == "statistics") && !IsAdmin)
            {
                ToastForm.Warning("Chỉ Quản trị viên mới có quyền truy cập mục này!");
                return;
            }

            ClearContent();

            switch (section)
            {
                case "menu":
                    ShowChildForm(new CafeManagement.Forms.Menu.MenuForm(IsAdmin), btnMenu);
                    break;

                case "tables":
                    ShowChildForm(new CafeManagement.Forms.Tables.TableForm(), btnTables);
                    break;

                case "orders":
                    ShowChildForm(new CafeManagement.Forms.Orders.OrderForm(_currentUserId, _currentUserName, IsAdmin), btnOrders);
                    break;

                case "statistics":
                    ShowChildForm(new CafeManagement.Forms.Statistics.StatisticsForm(), btnStatistics);
                    break;

                case "users":
                    ShowChildForm(new CafeManagement.Forms.Users.UserForm(
                        _currentUserRole,
                        _currentUserId,
                        (fullName, role) =>
                        {
                            _currentUserName = fullName;
                            _currentUserRole = role;
                            RefreshUserHeader();
                            if (!IsAdmin)
                                NavigateTo("orders");
                        }), btnUsers);
                    break;
            }
        }

        private void SetActiveButton(Button activeBtn)
        {
            var sidebarButtons = new[] { btnMenu, btnTables, btnOrders, btnStatistics, btnUsers };
            foreach (var btn in sidebarButtons)
            {
                btn.BackColor = Theme.Espresso;
                btn.ForeColor = Color.FromArgb(225, 210, 198);
                btn.Tag = null;
                btn.Invalidate();
            }
            activeBtn.BackColor = Theme.EspressoLight;
            activeBtn.ForeColor = Color.White;
            activeBtn.Tag = "active";
            activeBtn.Invalidate();
        }

        private void btnMenu_Click(object? sender, EventArgs e) => NavigateTo("menu");
        private void btnTables_Click(object? sender, EventArgs e) => NavigateTo("tables");
        private void btnOrders_Click(object? sender, EventArgs e) => NavigateTo("orders");
        private void btnStatistics_Click(object? sender, EventArgs e) => NavigateTo("statistics");
        private void btnUsers_Click(object? sender, EventArgs e) => NavigateTo("users");

        private void SidebarButton_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is Button btn && btn.Tag as string == "active")
            {
                using var brush = new SolidBrush(Theme.Caramel);
                e.Graphics.FillRectangle(brush, 0, 0, 4, btn.Height);
            }
        }

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            var confirm = MessageBox.Show(
                "Bạn có chắc chắn muốn đăng xuất?",
                "Đăng xuất",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm == DialogResult.Yes)
            {
                IsLogout = true;
                this.Close();
            }
        }
    }
}