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
                string fullName;
                string role;

                using (var login = new LoginForm())
                {
                    if (login.ShowDialog() != DialogResult.OK)
                        break;

                    fullName = login.LoggedInFullName;
                    role = login.LoggedInRole;
                }

                using var main = new MainForm(fullName, role);
                Application.Run(main);

                if (!main.IsLogout)
                    break;
            }
        }
    }
}
