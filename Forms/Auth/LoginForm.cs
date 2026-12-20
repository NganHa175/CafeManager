using CafeManagement.Data;
using CafeManagement.Forms.Dashboard;
using CafeManagement.Helpers;
using Microsoft.Data.Sqlite;

namespace CafeManagement.Forms.Auth
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblError.Text = "Please enter your username and password.";
                return;
            }

            using var connection = new SqliteConnection(Database.ConnectionString);
            connection.Open();
            var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                SELECT Id, FullName, Role, Password
                FROM Users
                WHERE LOWER(Username) = LOWER(@username)
                LIMIT 1
            ";
            cmd.Parameters.AddWithValue("@username", username);

            using var reader = cmd.ExecuteReader();
            if (reader.Read() && PasswordHelper.Verify(password, reader.GetString(3)))
            {
                string fullName = reader.GetString(1);
                string role = reader.GetString(2);
                reader.Close();

                this.Hide();
                new MainForm(fullName, role).ShowDialog();
                this.Close();
            }
            else
            {
                lblError.Text = "Invalid username or password.";
                ToastForm.Error("Login failed. Please try again.");
            }
        }
    }
}
