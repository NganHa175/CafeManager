using CafeManagement.Helpers;
using CafeManagement.Repositories;

namespace CafeManagement.Forms.Auth
{
    public partial class LoginForm : Form
    {
        private readonly UserRepository _userRepo = new();

        public int LoggedInUserId { get; private set; }
        public string LoggedInFullName { get; private set; } = "";
        public string LoggedInRole { get; private set; } = "";

        public LoginForm()
        {
            InitializeComponent();
            this.ActiveControl = txtUsername;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblError.Text = "Vui lòng nhập tên đăng nhập và mật khẩu.";
                return;
            }

            var user = _userRepo.Authenticate(username, password);
            if (user != null)
            {
                LoggedInUserId = user.Id;
                LoggedInFullName = user.FullName;
                LoggedInRole = user.Role;

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                lblError.Text = "Tên đăng nhập hoặc mật khẩu không đúng.";
                ToastForm.Error("Đăng nhập thất bại. Vui lòng thử lại.");
            }
        }
    }
}
