using CafeManagement.Data;
using CafeManagement.Forms.Auth;
using CafeManagement.Forms.Dashboard;

namespace CafeManagement
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Database.Initialize();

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
