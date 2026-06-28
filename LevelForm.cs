using System;
using System.Drawing;
using System.Windows.Forms;

namespace ObscuraForms
{
    public partial class LevelForm : Form
    {
        private Player _player;
        private int _category;

        public LevelForm(Player player, int category)
        {
            InitializeComponent();
            _player = player;
            _category = category;
            ApplyTheme();
            SetupButtons();
        }

        private void SetupButtons()
        {
            bool medUnlocked = _category == 1 ? _player.PhysicalMediumUnlocked
                             : _category == 2 ? _player.DigitalMediumUnlocked
                             : _player.PsychMediumUnlocked;

            bool hardUnlocked = _category == 1 ? _player.PhysicalHardUnlocked
                              : _category == 2 ? _player.DigitalHardUnlocked
                              : _player.PsychHardUnlocked;

            btnMedium.Enabled = medUnlocked;
            btnHard.Enabled = hardUnlocked;

            if (!medUnlocked)
            {
                btnMedium.Text = "Medium  [LOCKED]";
                btnMedium.BackColor = Color.FromArgb(50, 50, 50);
                btnMedium.ForeColor = Color.FromArgb(100, 100, 100);
            }

            if (!hardUnlocked)
            {
                btnHard.Text = "Hard  [LOCKED]";
                btnHard.BackColor = Color.FromArgb(50, 50, 50);
                btnHard.ForeColor = Color.FromArgb(100, 100, 100);
            }
        }

        private void ApplyTheme()
        {
            ThemeHelper.ApplyFormTheme(this);
            ThemeHelper.StyleTitleLabel(lblTitle, 20f);
            lblSubtitle.ForeColor = ThemeHelper.TextMuted;
            lblSubtitle.Font = new Font("Segoe UI", 10f, FontStyle.Italic);
            StyleLevelButton(btnBasic, Color.FromArgb(20, 100, 50));
            StyleLevelButton(btnMedium, Color.FromArgb(140, 100, 10));
            StyleLevelButton(btnHard, Color.FromArgb(140, 30, 30));
            ThemeHelper.StyleSecondaryButton(btnBack);
            btnBack.ForeColor = ThemeHelper.TextMuted;
        }

        private void StyleLevelButton(Button btn, Color accent)
        {
            btn.BackColor = accent;
            btn.ForeColor = ThemeHelper.TextLight;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(15, 0, 0, 0);
        }

        private void btnBasic_Click(object sender, EventArgs e)
        {
            new GameForm(_player, _category, 1).Show();
            this.Hide();
        }

        private void btnMedium_Click(object sender, EventArgs e)
        {
            new GameForm(_player, _category, 2).Show();
            this.Hide();
        }

        private void btnHard_Click(object sender, EventArgs e)
        {
            new GameForm(_player, _category, 3).Show();
            this.Hide();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            new CategoryForm(_player).Show();
            this.Close();
        }
    }
}