#nullable enable

namespace StudentRecordsSystem;

partial class LoginForm
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblUsername = null!;
    private TextBox _usernameTextBox = null!;
    private Label lblPassword = null!;
    private TextBox _passwordTextBox = null!;
    private Label lblConfirmPassword = null!;
    private TextBox _confirmPasswordTextBox = null!;
    private Button btnSignIn = null!;
    private Button btnCreateAccount = null!;
    private Label _statusLabel = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblUsername = new Label();
        _usernameTextBox = new TextBox();
        lblPassword = new Label();
        _passwordTextBox = new TextBox();
        lblConfirmPassword = new Label();
        _confirmPasswordTextBox = new TextBox();
        btnSignIn = new Button();
        btnCreateAccount = new Button();
        _statusLabel = new Label();
        SuspendLayout();
        //
        // lblUsername
        //
        lblUsername.AutoSize = true;
        lblUsername.Location = new Point(24, 24);
        lblUsername.Name = "lblUsername";
        lblUsername.Size = new Size(60, 15);
        lblUsername.TabIndex = 0;
        lblUsername.Text = "Username";
        //
        // _usernameTextBox
        //
        _usernameTextBox.Location = new Point(24, 46);
        _usernameTextBox.Name = "txtUsername";
        _usernameTextBox.Size = new Size(332, 23);
        _usernameTextBox.TabIndex = 0;
        //
        // lblPassword
        //
        lblPassword.AutoSize = true;
        lblPassword.Location = new Point(24, 82);
        lblPassword.Name = "lblPassword";
        lblPassword.Size = new Size(57, 15);
        lblPassword.TabIndex = 1;
        lblPassword.Text = "Password";
        //
        // _passwordTextBox
        //
        _passwordTextBox.Location = new Point(24, 104);
        _passwordTextBox.Name = "txtPassword";
        _passwordTextBox.Size = new Size(332, 23);
        _passwordTextBox.TabIndex = 1;
        _passwordTextBox.UseSystemPasswordChar = true;
        //
        // lblConfirmPassword
        //
        lblConfirmPassword.AutoSize = true;
        lblConfirmPassword.Location = new Point(24, 140);
        lblConfirmPassword.Name = "lblConfirmPassword";
        lblConfirmPassword.Size = new Size(216, 15);
        lblConfirmPassword.TabIndex = 2;
        lblConfirmPassword.Text = "Confirm password (for new accounts)";
        //
        // _confirmPasswordTextBox
        //
        _confirmPasswordTextBox.Location = new Point(24, 162);
        _confirmPasswordTextBox.Name = "txtConfirmPassword";
        _confirmPasswordTextBox.Size = new Size(332, 23);
        _confirmPasswordTextBox.TabIndex = 2;
        _confirmPasswordTextBox.UseSystemPasswordChar = true;
        //
        // btnSignIn
        //
        btnSignIn.Location = new Point(24, 204);
        btnSignIn.Name = "btnSignIn";
        btnSignIn.Size = new Size(150, 32);
        btnSignIn.TabIndex = 3;
        btnSignIn.Text = "Sign in";
        btnSignIn.UseVisualStyleBackColor = true;
        btnSignIn.Click += SignInButton_Click;
        //
        // btnCreateAccount
        //
        btnCreateAccount.Location = new Point(206, 204);
        btnCreateAccount.Name = "btnCreateAccount";
        btnCreateAccount.Size = new Size(150, 32);
        btnCreateAccount.TabIndex = 4;
        btnCreateAccount.Text = "Create account";
        btnCreateAccount.UseVisualStyleBackColor = true;
        btnCreateAccount.Click += CreateAccountButton_Click;
        //
        // _statusLabel
        //
        _statusLabel.Location = new Point(24, 248);
        _statusLabel.Name = "lblStatus";
        _statusLabel.Size = new Size(332, 42);
        _statusLabel.TabIndex = 5;
        _statusLabel.ForeColor = Color.DarkRed;
        //
        // LoginForm
        //
        AcceptButton = btnSignIn;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(380, 310);
        Controls.Add(lblUsername);
        Controls.Add(_usernameTextBox);
        Controls.Add(lblPassword);
        Controls.Add(_passwordTextBox);
        Controls.Add(lblConfirmPassword);
        Controls.Add(_confirmPasswordTextBox);
        Controls.Add(btnSignIn);
        Controls.Add(btnCreateAccount);
        Controls.Add(_statusLabel);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "LoginForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Student Records System - Sign in";
        ResumeLayout(false);
        PerformLayout();
    }
}
