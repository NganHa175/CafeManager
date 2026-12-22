using System;
using System.Windows.Forms;
using CafeManagement.Models;
using CafeManagement.Repositories;

namespace CafeManagement.Forms.Users
{
    public partial class UserForm : Form
    {
        private const string RoleAdmin = "Admin";
        private const string RoleStaff = "Staff";

        private readonly UserRepository _userRepository = new UserRepository();
        private readonly string _currentUserRole;
        private readonly int _currentUserId;
        private readonly Action<string, string>? _onCurrentUserUpdated;
        private int _selectedUserId = 0;
        private string _selectedUserRole = "";

        private bool IsAdmin => string.Equals(_currentUserRole, RoleAdmin, StringComparison.OrdinalIgnoreCase);

        public UserForm(string currentUserRole = RoleStaff, int currentUserId = 0, Action<string, string>? onCurrentUserUpdated = null)
        {
            InitializeComponent();
            _currentUserRole = currentUserRole;
            _currentUserId = currentUserId;
            _onCurrentUserUpdated = onCurrentUserUpdated;
            UserData.AutoGenerateColumns = false;
        }

        private void UserForm_Load_1(object sender, EventArgs e)
        {
            if (!IsAdmin)
            {
                ShowWarning("Chỉ có tài khoản quyền Admin mới được phép truy cập vào tính năng này!");
                SetManagementEnabled(false);
                return;
            }

            LoadRoleComboBox();
            LoadUserList();
        }

        private void SetManagementEnabled(bool enabled)
        {
            UserData.Enabled = enabled;
            AccountNameTB.Enabled = enabled;
            PasswordTB.Enabled = enabled;
            UsernameDisplayTB.Enabled = enabled;
            UsernameCB.Enabled = enabled;
            AddButton.Enabled = enabled;
            ChangeButton.Enabled = enabled;
            ChangePasswordButton.Enabled = enabled;
            DeleteButton.Enabled = enabled;
        }

        // ===================== HÀM TIỆN ÍCH HIỂN THỊ THÔNG BÁO =====================

        private static void ShowInfo(string message) =>
            MessageBox.Show(message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

        private static void ShowWarning(string message) =>
            MessageBox.Show(message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        private static void ShowError(string message) =>
            MessageBox.Show(message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

        // ===================== PHÂN QUYỀN =====================

        private bool CheckAdminPermission()
        {
            if (!IsAdmin)
            {
                ShowWarning("Chỉ có tài khoản quyền Admin mới được phép truy cập vào tính năng này!");
                return false;
            }
            return true;
        }

        // ===================== TẢI DỮ LIỆU =====================

        private void LoadUserList()
        {
            try
            {
                var users = _userRepository.GetAllUsers();
                UserData.DataSource = users;
                UserData.ClearSelection();
                lblUserCount.Text = $"{users.Count} users";
            }
            catch (Exception ex)
            {
                ShowError("Lỗi tải danh sách tài khoản: " + ex.Message);
            }
        }

        private void LoadRoleComboBox()
        {
            UsernameCB.DropDownStyle = ComboBoxStyle.DropDownList; // chỉ cho chọn, không cho gõ tay
            UsernameCB.Items.Clear();
            UsernameCB.Items.Add(RoleAdmin);
            UsernameCB.Items.Add(RoleStaff);
            UsernameCB.SelectedIndex = 0;
        }

        // ===================== CHỌN DÒNG TRÊN BẢNG =====================

        private void UserData_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (UserData.Columns[e.ColumnIndex].Name == "Password" && e.Value != null)
            {
                e.Value = "••••••••";
                e.FormattingApplied = true;
            }
        }

        private void UserData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && UserData.Rows[e.RowIndex].DataBoundItem is User selectedUser)
            {
                _selectedUserId = selectedUser.Id;
                _selectedUserRole = selectedUser.Role;
                AccountNameTB.Text = selectedUser.Username;
                PasswordTB.Text = "";
                UsernameDisplayTB.Text = selectedUser.FullName;
                UsernameCB.SelectedItem = selectedUser.Role;
            }
            else
            {
                ClearFields();
            }
        }

        // ===================== CÁC NÚT CHỨC NĂNG =====================

        // NÚT THÊM
        private void AddButton_Click(object sender, EventArgs e)
        {
            if (!CheckAdminPermission()) return;

            if (string.IsNullOrWhiteSpace(AccountNameTB.Text) || string.IsNullOrWhiteSpace(PasswordTB.Text))
            {
                ShowWarning("Vui lòng nhập đầy đủ Tài khoản và Mật khẩu!");
                return;
            }

            if (_userRepository.AddUser(BuildUserFromInputs()))
            {
                ShowInfo("Thêm tài khoản thành công!");
                RefreshAfterChange();
            }
            else
            {
                ShowError("Thêm thất bại! Tên tài khoản đã tồn tại.");
            }
        }

        // NÚT SỬA
        private void ChangeButton_Click(object sender, EventArgs e)
        {
            if (!CheckAdminPermission()) return;

            if (_selectedUserId == 0 || string.IsNullOrWhiteSpace(AccountNameTB.Text))
            {
                ShowWarning("Vui lòng chọn một tài khoản trên bảng trước khi sửa!");
                return;
            }

            if (_userRepository.IsUsernameTakenByOther(AccountNameTB.Text, _selectedUserId))
            {
                ShowError("Tên tài khoản đã tồn tại! Vui lòng chọn tên khác.");
                return;
            }

            string newRole = UsernameCB.SelectedItem?.ToString() ?? RoleStaff;
            if (string.Equals(_selectedUserRole, RoleAdmin, StringComparison.OrdinalIgnoreCase)
                && !string.Equals(newRole, RoleAdmin, StringComparison.OrdinalIgnoreCase)
                && _userRepository.CountAdmins() <= 1)
            {
                ShowError("Không thể hạ quyền tài khoản Admin cuối cùng của hệ thống!");
                return;
            }

            var updated = BuildUserFromInputs(_selectedUserId);
            if (_userRepository.UpdateUser(updated))
            {
                if (_selectedUserId == _currentUserId)
                    _onCurrentUserUpdated?.Invoke(updated.FullName, updated.Role);

                ShowInfo("Cập nhật tài khoản thành công!");
                RefreshAfterChange();
            }
            else
            {
                ShowError("Cập nhật thất bại!");
            }
        }

        // NÚT ĐỔI MẬT KHẨU
        private void ChangePasswordButton_Click(object sender, EventArgs e)
        {
            if (!CheckAdminPermission()) return;

            if (string.IsNullOrWhiteSpace(AccountNameTB.Text) || string.IsNullOrWhiteSpace(PasswordTB.Text))
            {
                ShowWarning("Vui lòng nhập tài khoản và mật khẩu mới!");
                return;
            }

            if (_userRepository.ChangePassword(AccountNameTB.Text, PasswordTB.Text))
            {
                ShowInfo("Đổi mật khẩu thành công!");
                RefreshAfterChange();
            }
            else
            {
                ShowError("Đổi mật khẩu thất bại! Kiểm tra lại tên tài khoản.");
            }
        }

        // NÚT XÓA
        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (!CheckAdminPermission()) return;

            if (_selectedUserId == 0)
            {
                ShowWarning("Vui lòng chọn tài khoản cần xóa trên bảng!");
                return;
            }

            if (string.Equals(_selectedUserRole, RoleAdmin, StringComparison.OrdinalIgnoreCase))
            {
                ShowError("Không được phép xóa tài khoản thuộc nhóm quyền Admin!");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa tài khoản {AccountNameTB.Text}?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            if (_userRepository.DeleteUser(_selectedUserId))
            {
                ShowInfo("Xóa tài khoản thành công!");
                RefreshAfterChange();
            }
            else
            {
                ShowError("Xóa tài khoản thất bại!");
            }
        }

        // ===================== HÀM HỖ TRỢ =====================

        // Tạo đối tượng User từ các ô nhập liệu (id = 0 khi thêm mới)
        private User BuildUserFromInputs(int id = 0)
        {
            return new User
            {
                Id = id,
                Username = AccountNameTB.Text.Trim(),
                Password = PasswordTB.Text,
                FullName = UsernameDisplayTB.Text.Trim(),
                Role = UsernameCB.SelectedItem?.ToString() ?? RoleStaff
            };
        }

        // Tải lại bảng và xóa trắng ô nhập sau khi thêm/sửa/xóa thành công
        private void RefreshAfterChange()
        {
            LoadUserList();
            ClearFields();
        }

        private void ClearFields()
        {
            _selectedUserId = 0;
            _selectedUserRole = "";
            AccountNameTB.Text = "";
            PasswordTB.Text = "";
            UsernameDisplayTB.Text = "";
            UsernameCB.SelectedIndex = 0;
        }

        // Giữ nguyên các hàm sự kiện trống tránh lỗi liên kết Designer
        private void AccountLabel_Click(object sender, EventArgs e) { }
        private void PasswordLabel_Click(object sender, EventArgs e) { }
        private void UsernameDisplayLabel_Click(object sender, EventArgs e) { }
        private void AuthorityLabel_Click(object sender, EventArgs e) { }
        private void AccountNameTB_TextChanged(object sender, EventArgs e) { }
        private void PasswordTB_TextChanged(object sender, EventArgs e) { }
        private void UsernameDisplayTB_TextChanged(object sender, EventArgs e) { }
        private void UsernameCB_SelectedIndexChanged(object sender, EventArgs e) { }
        private void CoffeeLabel_Click(object sender, EventArgs e) { }
        private void UserData_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}