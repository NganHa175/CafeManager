using CafeManagement.Data;
using CafeManagement.Forms.Auth;
using CafeManagement.Forms.Dashboard;

namespace CafeManagement
{
    internal static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            ApplicationConfiguration.Initialize();
            Database.Initialize();

            if (args.Any(a => string.Equals(a, "--reset-admin", StringComparison.OrdinalIgnoreCase)))
            {
                Database.ResetDefaultAdmin();
                MessageBox.Show(
                    "Đã khôi phục tài khoản quản trị mặc định:\nUsername: admin\nPassword: admin123",
                    "Khôi phục Admin",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            while (true)
            {
                int userId;
                string fullName;
                string role;

                using (var login = new LoginForm())
                {
                    if (login.ShowDialog() != DialogResult.OK)
                        break;

                    userId = login.LoggedInUserId;
                    fullName = login.LoggedInFullName;
                    role = login.LoggedInRole;
                }

                using var main = new MainForm(fullName, role, userId);
                Application.Run(main);

                if (!main.IsLogout)
                    break;
            }
        }
    }
}
