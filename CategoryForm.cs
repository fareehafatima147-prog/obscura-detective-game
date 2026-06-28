using System;
using System.Drawing;
using System.Windows.Forms;

namespace ObscuraForms
{
    public partial class CategoryForm : Form
    {
        private Player _player;

        public CategoryForm(Player player)
        {
            InitializeComponent();
            _player = player;
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            ThemeHelper.ApplyFormTheme(this);

            ThemeHelper.StyleTitleLabel(lblTitle, 20f);

            lblSubtitle.ForeColor = ThemeHelper.TextMuted;
            lblSubtitle.Font = new Font("Segoe UI", 10f, FontStyle.Italic);

            // each category gets its own accent color
            StyleCategoryButton(btnPhysical, Color.FromArgb(140, 30, 30));   // red
            StyleCategoryButton(btnDigital, Color.FromArgb(20, 80, 140));   // blue
            StyleCategoryButton(btnPsych, Color.FromArgb(80, 30, 140));   // purple

            ThemeHelper.StyleDangerButton(btnBack);
            btnBack.BackColor = ThemeHelper.PanelBg;
            btnBack.ForeColor = ThemeHelper.TextMuted;
        }

        private void StyleCategoryButton(Button btn, Color accent)
        {
            btn.BackColor = accent;
            btn.ForeColor = ThemeHelper.TextLight;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(15, 0, 0, 0);
        }

        private void btnPhysical_Click(object sender, EventArgs e)
        {
            new LevelForm(_player, 1).Show();
            this.Hide();
        }

        private void btnDigital_Click(object sender, EventArgs e)
        {
            new LevelForm(_player, 2).Show();
            this.Hide();
        }

        private void btnPsych_Click(object sender, EventArgs e)
        {
            new LevelForm(_player, 3).Show();
            this.Hide();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            new MainMenuForm(_player).Show();
            this.Close();
        }
    }
}