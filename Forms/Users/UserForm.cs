using System;
using System.Windows.Forms;
using CafeManagement.Models;
using CafeManagement.Repositories;

namespace CafeManagement.Forms.Users
{
    public partial class UserForm : Form
    {
        private readonly UserRepository _userRepository = new UserRepository();
        private int _selectedUserId = 0;
        private string _selectedUserRole = "";

        public UserForm()
        {
            InitializeComponent();
            UserData.AutoGenerateColumns = false;
        }

        private void UserForm_Load_1(object sender, EventArgs e)
        {
            LoadRoleComboBox();
            LoadUserList();
        }

        // Quét tất cả các Form đang mở để kiểm tra xem người đăng nhập có phải Staff không
        private bool CheckAdminPermission()
        {
            foreach (Form f in Application.OpenForms)
            {
                if (f != this && HasStaffRoleLabel(f))
                {
                    MessageBox.Show("Chỉ có tài khoản quyền Admin mới được phép truy cập vào tính năng này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }
            return true;
        }

        // Tìm Label trên Form chính hiển thị đúng chữ "Staff" (hoặc kết thúc bằng "\nStaff" / "Staff")
        private bool HasStaffRoleLabel(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is Label lbl)
                {
                    string text = lbl.Text.Trim();
                    // Khớp nếu Label ghi đúng "Staff" hoặc dòng cuối của Label ghi "Staff"
                    if (string.Equals(text, "Staff", StringComparison.OrdinalIgnoreCase) ||
                        text.EndsWith("\nStaff", StringComparison.OrdinalIgnoreCase) ||
                        text.EndsWith("\r\nStaff", StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }
                }
                if (c.HasChildren && HasStaffRoleLabel(c))
                {
                    return true;
                }
            }
            return false;
        }

        private void LoadUserList()
        {
            try
            {
                UserData.DataSource = null;
                UserData.DataSource = _userRepository.GetAllUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadRoleComboBox()
        {
            UsernameCB.Items.Clear();
            UsernameCB.Items.Add("Admin");
            UsernameCB.Items.Add("Staff");
            if (UsernameCB.Items.Count > 0)
                UsernameCB.SelectedIndex = 0;
        }

        private void UserData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && UserData.Rows[e.RowIndex].DataBoundItem is User selectedUser)
            {
                _selectedUserId = selectedUser.Id;
                _selectedUserRole = selectedUser.Role;
                AccountNameTB.Text = selectedUser.Username;
                PasswordTB.Text = selectedUser.Password;
                UsernameDisplayTB.Text = selectedUser.FullName;
                UsernameCB.SelectedItem = selectedUser.Role;
                AccountNameTB.ReadOnly = false;
            }
            else
            {
                ClearFields();
            }
        }

        // NÚT THÊM
        private void AddButton_Click(object sender, EventArgs e)
        {
            if (!CheckAdminPermission()) return;

            if (string.IsNullOrWhiteSpace(AccountNameTB.Text) || string.IsNullOrWhiteSpace(PasswordTB.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Tài khoản và Mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var newUser = new User
            {
                Username = AccountNameTB.Text.Trim(),
                Password = PasswordTB.Text,
                FullName = UsernameDisplayTB.Text.Trim(),
                Role = UsernameCB.SelectedItem?.ToString() ?? "Staff"
            };

            if (_userRepository.AddUser(newUser))
            {
                MessageBox.Show("Thêm tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUserList();
                ClearFields();
            }
            else
            {
                MessageBox.Show("Thêm thất bại! Tên tài khoản đã tồn tại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // NÚT SỬA
        private void ChangeButton_Click(object sender, EventArgs e)
        {
            if (!CheckAdminPermission()) return;

            if (_selectedUserId == 0 || string.IsNullOrWhiteSpace(AccountNameTB.Text))
            {
                MessageBox.Show("Vui lòng chọn một tài khoản trên bảng trước khi sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var updatedUser = new User
            {
                Id = _selectedUserId,
                Username = AccountNameTB.Text.Trim(),
                Password = PasswordTB.Text,
                FullName = UsernameDisplayTB.Text.Trim(),
                Role = UsernameCB.SelectedItem?.ToString() ?? "Staff"
            };

            if (_userRepository.UpdateUser(updatedUser))
            {
                MessageBox.Show("Cập nhật tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUserList();
                ClearFields();
            }
            else
            {
                MessageBox.Show("Cập nhật thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // NÚT ĐỔI MẬT KHẨU
        private void ChangePasswordButton_Click(object sender, EventArgs e)
        {
            if (!CheckAdminPermission()) return;

            if (string.IsNullOrWhiteSpace(AccountNameTB.Text) || string.IsNullOrWhiteSpace(PasswordTB.Text))
            {
                MessageBox.Show("Vui lòng nhập tài khoản và mật khẩu mới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_userRepository.ChangePassword(AccountNameTB.Text, PasswordTB.Text))
            {
                MessageBox.Show("Đổi mật khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUserList();
                ClearFields();
            }
            else
            {
                MessageBox.Show("Đổi mật khẩu thất bại! Kiểm tra lại tên tài khoản.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // NÚT XÓA
        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (!CheckAdminPermission()) return;

            if (_selectedUserId == 0)
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần xóa trên bảng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.Equals(_selectedUserRole, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Không được phép xóa tài khoản thuộc nhóm quyền Admin!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult confirm = MessageBox.Show($"Bạn có chắc chắn muốn xóa tài khoản {AccountNameTB.Text}?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                if (_userRepository.DeleteUser(_selectedUserId))
                {
                    MessageBox.Show("Xóa tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadUserList();
                    ClearFields();
                }
                else
                {
                    MessageBox.Show("Xóa tài khoản thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ClearFields()
        {
            _selectedUserId = 0;
            _selectedUserRole = "";
            AccountNameTB.Text = "";
            PasswordTB.Text = "";
            UsernameDisplayTB.Text = "";
            if (UsernameCB.Items.Count > 0) UsernameCB.SelectedIndex = 0;
            AccountNameTB.ReadOnly = false;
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
