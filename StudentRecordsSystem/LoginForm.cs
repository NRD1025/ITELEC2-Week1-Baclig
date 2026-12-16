using Microsoft.Data.SqlClient;

namespace StudentRecordsSystem;

internal sealed partial class LoginForm : Form
{
    private readonly StudentRepository _repository = new();

    public string Username { get; private set; } = string.Empty;

    public LoginForm()
    {
        InitializeComponent();
    }

    private void SignInButton_Click(object? sender, EventArgs e)
    {
        string username = _usernameTextBox.Text.Trim();
        string password = _passwordTextBox.Text;

        try
        {
            UserCredentials? credentials = _repository.GetUserCredentials(username);
            if (credentials is null || !PasswordHasher.VerifyPassword(password, credentials.Salt, credentials.Hash))
            {
                _statusLabel.Text = "Invalid username or password";
                return;
            }

            Username = username;
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (SqlException)
        {
            _statusLabel.Text = "Unable to access the user database. Check the database setup and try again.";
        }
        catch (InvalidOperationException)
        {
            _statusLabel.Text = "Unable to access the user database. Check the database setup and try again.";
        }
    }

    private void CreateAccountButton_Click(object? sender, EventArgs e)
    {
        string username = _usernameTextBox.Text.Trim();
        string password = _passwordTextBox.Text;

        if (string.IsNullOrWhiteSpace(username))
        {
            _statusLabel.Text = "Enter a username to create an account.";
            _usernameTextBox.Focus();
            return;
        }

        if (password.Length < 8)
        {
            _statusLabel.Text = "Use a password with at least 8 characters.";
            _passwordTextBox.Focus();
            return;
        }

        if (password != _confirmPasswordTextBox.Text)
        {
            _statusLabel.Text = "The passwords do not match.";
            _confirmPasswordTextBox.Focus();
            return;
        }

        try
        {
            _repository.AddUser(username, password);
            _passwordTextBox.Clear();
            _confirmPasswordTextBox.Clear();
            _statusLabel.ForeColor = Color.DarkGreen;
            _statusLabel.Text = "Account created. Sign in with your new account.";
        }
        catch (SqlException)
        {
            _statusLabel.ForeColor = Color.DarkRed;
            _statusLabel.Text = "Unable to create the account. Check the database or choose another username.";
        }
        catch (InvalidOperationException)
        {
            _statusLabel.ForeColor = Color.DarkRed;
            _statusLabel.Text = "Unable to access the user database. Check the database setup and try again.";
        }
    }
}
