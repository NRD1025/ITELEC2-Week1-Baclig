using Microsoft.Data.SqlClient;

namespace StudentRecordsSystem;

internal sealed class LoginForm : Form
{
    private readonly StudentRepository _repository = new();
    private readonly TextBox _usernameTextBox = new();
    private readonly TextBox _passwordTextBox = new();
    private readonly TextBox _confirmPasswordTextBox = new();
    private readonly Label _statusLabel = new();

    public string Username { get; private set; } = string.Empty;

    public LoginForm()
    {
        Text = "Student Records System - Sign in";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(380, 300);
        AcceptButton = null;
        CancelButton = null;

        var usernameLabel = new Label { Text = "Username", Left = 24, Top = 24, AutoSize = true };
        _usernameTextBox.SetBounds(24, 46, 332, 28);

        var passwordLabel = new Label { Text = "Password", Left = 24, Top = 82, AutoSize = true };
        _passwordTextBox.SetBounds(24, 104, 332, 28);
        _passwordTextBox.UseSystemPasswordChar = true;

        var confirmPasswordLabel = new Label { Text = "Confirm password (for new accounts)", Left = 24, Top = 140, AutoSize = true };
        _confirmPasswordTextBox.SetBounds(24, 162, 332, 28);
        _confirmPasswordTextBox.UseSystemPasswordChar = true;

        var signInButton = new Button { Text = "Sign in", Left = 24, Top = 204, Width = 150, Height = 32 };
        signInButton.Click += SignInButton_Click;

        var createAccountButton = new Button { Text = "Create account", Left = 206, Top = 204, Width = 150, Height = 32 };
        createAccountButton.Click += CreateAccountButton_Click;

        _statusLabel.SetBounds(24, 248, 332, 42);
        _statusLabel.ForeColor = Color.DarkRed;

        Controls.AddRange(
        [
            usernameLabel,
            _usernameTextBox,
            passwordLabel,
            _passwordTextBox,
            confirmPasswordLabel,
            _confirmPasswordTextBox,
            signInButton,
            createAccountButton,
            _statusLabel
        ]);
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
