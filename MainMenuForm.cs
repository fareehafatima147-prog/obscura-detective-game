using System;
using System.Windows.Forms;

namespace ObscuraForms
{
    public partial class MainMenuForm : Form
    {
        private Player _player;

        public MainMenuForm(Player player)
        {
            InitializeComponent();
            _player = player;
            ApplyTheme();
            lblWelcome.Text = "Welcome, Detective " + _player.Username + "!";
            lblScore.Text = "Total Score:  " + _player.TotalScore + " pts";
        }

        private void ApplyTheme()
        {
            ThemeHelper.ApplyFormTheme(this);

            ThemeHelper.StyleTitleLabel(lblTitle, 28f);

            lblWelcome.ForeColor = ThemeHelper.TextLight;
            lblWelcome.Font = new System.Drawing.Font("Segoe UI", 13f, System.Drawing.FontStyle.Bold);

            lblScore.ForeColor = ThemeHelper.AccentGold;
            lblScore.Font = new System.Drawing.Font("Segoe UI", 11f);

            ThemeHelper.StylePrimaryButton(btnPlay);
            ThemeHelper.StyleSecondaryButton(btnScore);
            ThemeHelper.StyleDangerButton(btnLogout);
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            new CategoryForm(_player).Show();
            this.Hide();
        }

        private void btnScore_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Total Score: " + _player.TotalScore + " pts", "Your Score");
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            new LoginForm().Show();
            this.Close();
        }
    }
}