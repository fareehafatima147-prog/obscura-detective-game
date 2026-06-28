using System.Drawing;
using System.Windows.Forms;

namespace ObscuraForms
{
    partial class MainMenuForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblWelcome = new Label();
            lblScore = new Label();
            btnPlay = new Button();
            btnScore = new Button();
            btnLogout = new Button();
            SuspendLayout();

            // ── Form ──────────────────────────────────────
            ClientSize = new Size(520, 420);
            Name = "MainMenuForm";
            Text = "Obscura — Main Menu";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            // ── Title ─────────────────────────────────────
            lblTitle.Text = "OBSCURA";
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(160, 40);

            // ── Welcome ───────────────────────────────────
            lblWelcome.Text = "Welcome, Detective!";
            lblWelcome.AutoSize = true;
            lblWelcome.Location = new Point(155, 100);

            // ── Score ─────────────────────────────────────
            lblScore.Text = "Total Score: 0";
            lblScore.AutoSize = true;
            lblScore.Location = new Point(195, 140);

            // ── Play button (primary/gold) ─────────────────
            btnPlay.Text = "▶  Start Investigation";
            btnPlay.Location = new Point(135, 200);
            btnPlay.Size = new Size(250, 48);
            btnPlay.Click += btnPlay_Click;

            // ── Score button (secondary) ───────────────────
            btnScore.Text = "★  View Leaderboard";
            btnScore.Location = new Point(135, 263);
            btnScore.Size = new Size(250, 42);
            btnScore.Click += btnScore_Click;

            // ── Logout button (danger) ────────────────────
            btnLogout.Text = "← Logout";
            btnLogout.Location = new Point(135, 320);
            btnLogout.Size = new Size(250, 38);
            btnLogout.Click += btnLogout_Click;

            // ── Add controls ──────────────────────────────
            Controls.Add(lblTitle);
            Controls.Add(lblWelcome);
            Controls.Add(lblScore);
            Controls.Add(btnPlay);
            Controls.Add(btnScore);
            Controls.Add(btnLogout);
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle;
        private Label lblWelcome;
        private Label lblScore;
        private Button btnPlay;
        private Button btnScore;
        private Button btnLogout;
    }
}