using System;
using System.Windows.Forms;

namespace ObscuraForms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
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

            ThemeHelper.StyleLabel(lblEmail);
            ThemeHelper.StyleLabel(lblPassword);
            ThemeHelper.StyleTextBox(txtEmail);
            ThemeHelper.StyleTextBox(txtPassword);
            ThemeHelper.StylePrimaryButton(btnLogin);
            ThemeHelper.StyleSecondaryButton(btnSignUp);
            chkShowPassword.ForeColor = ThemeHelper.TextMuted;
            chkShowPassword.BackColor = ThemeHelper.DarkBg;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            UserManager um = new UserManager();
            Player p = um.Login(txtEmail.Text, txtPassword.Text);
            if (p != null)
            {
                new MainMenuForm(p).Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid email or password.", "Login Failed");
            }
        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            new SignUpForm().Show();
            this.Hide();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = chkShowPassword.Checked ? '\0' : '*';
        }
    }
}