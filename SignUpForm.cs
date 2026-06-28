using System;
using System.Windows.Forms;

namespace ObscuraForms
{
    public partial class SignUpForm : Form
    {
        public SignUpForm()
        {
            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            ThemeHelper.ApplyFormTheme(this);
            ThemeHelper.StyleTitleLabel(lblTitle, 28f);
            lblSubtitle.ForeColor = ThemeHelper.TextMuted;
            lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 11f, System.Drawing.FontStyle.Italic);
            ThemeHelper.StyleLabel(lblUsername);
            ThemeHelper.StyleLabel(lblEmail);
            ThemeHelper.StyleLabel(lblPassword);
            ThemeHelper.StyleTextBox(txtUsername);
            ThemeHelper.StyleTextBox(txtEmail);
            ThemeHelper.StyleTextBox(txtPassword);
            ThemeHelper.StylePrimaryButton(btnCreate);
            ThemeHelper.StyleSecondaryButton(btnBack);
            chkShowPassword.ForeColor = ThemeHelper.TextMuted;
            chkShowPassword.BackColor = ThemeHelper.DarkBg;
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please fill in all fields.", "Error");
                return;
            }

            if (password.Length < 8)
            {
                MessageBox.Show("Password must be at least 8 characters.", "Error");
                return;
            }

            bool hasLetter = false, hasDigit = false;
            foreach (char c in password)
            {
                if (char.IsLetter(c)) hasLetter = true;
                if (char.IsDigit(c)) hasDigit = true;
            }
            if (!hasLetter || !hasDigit)
            {
                MessageBox.Show("Password must contain letters and digits.", "Error");
                return;
            }

            if (DatabaseHelper.EmailExists(email))
            {
                MessageBox.Show("Email already registered.", "Error");
                return;
            }

            Player newPlayer = new Player(0, username, email, password);
            int newId = DatabaseHelper.SavePlayer(newPlayer);
            newPlayer.UserId = newId;

            MessageBox.Show("Account created! Please log in.", "Success");
            new LoginForm().Show();
            this.Close();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            new LoginForm().Show();
            this.Close();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = chkShowPassword.Checked ? '\0' : '*';
        }

    }
}