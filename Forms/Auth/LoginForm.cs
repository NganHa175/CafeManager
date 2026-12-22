using CafeManagement.Data;
using CafeManagement.Helpers;
using Microsoft.Data.Sqlite;

namespace CafeManagement.Forms.Auth
{
    public partial class LoginForm : Form
    {
        public int LoggedInUserId { get; private set; }
        public string LoggedInFullName { get; private set; } = "";
        public string LoggedInRole { get; private set; } = "";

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
                WHERE Username = @username
                LIMIT 1
            ";
            cmd.Parameters.AddWithValue("@username", username);

            using var reader = cmd.ExecuteReader();
            if (reader.Read() && PasswordHelper.Verify(password, reader.GetString(3)))
            {
                LoggedInUserId = reader.GetInt32(0);
                LoggedInFullName = reader.GetString(1);
                LoggedInRole = reader.GetString(2);
                reader.Close();

                this.DialogResult = DialogResult.OK;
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
