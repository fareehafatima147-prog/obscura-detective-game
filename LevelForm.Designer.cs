using System.Drawing;
using System.Windows.Forms;

namespace ObscuraForms
{
    partial class LevelForm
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
            lblSubtitle = new Label();
            btnBasic = new Button();
            btnMedium = new Button();
            btnHard = new Button();
            btnBack = new Button();
            SuspendLayout();

            // ── Form ──────────────────────────────────────
            ClientSize = new Size(520, 460);
            Name = "LevelForm";
            Text = "Obscura — Select Level";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            // ── Title ─────────────────────────────────────
            lblTitle.Text = "Select Difficulty";
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(145, 40);

            // ── Subtitle ──────────────────────────────────
            lblSubtitle.Text = "Higher difficulty = fewer attempts, bigger rewards";
            lblSubtitle.AutoSize = true;
            lblSubtitle.Location = new Point(75, 88);

            // ── Basic button ──────────────────────────────
            btnBasic.Text = "🟢  Basic  —  4 attempts · 3 hints";
            btnBasic.Location = new Point(110, 145);
            btnBasic.Size = new Size(300, 60);
            btnBasic.Click += btnBasic_Click;

            // ── Medium button ─────────────────────────────
            btnMedium.Text = "🟡  Medium  —  3 attempts · 3 hints";
            btnMedium.Location = new Point(110, 220);
            btnMedium.Size = new Size(300, 60);
            btnMedium.Click += btnMedium_Click;

            // ── Hard button ───────────────────────────────
            btnHard.Text = "🔴  Hard  —  2 attempts · 2 hints";
            btnHard.Location = new Point(110, 295);
            btnHard.Size = new Size(300, 60);
            btnHard.Click += btnHard_Click;

            // ── Back button ───────────────────────────────
            btnBack.Text = "← Back to Categories";
            btnBack.Location = new Point(110, 375);
            btnBack.Size = new Size(300, 38);
            btnBack.Click += btnBack_Click;

            // ── Add controls ──────────────────────────────
            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);
            Controls.Add(btnBasic);
            Controls.Add(btnMedium);
            Controls.Add(btnHard);
            Controls.Add(btnBack);
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle;
        private Label lblSubtitle;
        private Button btnBasic;
        private Button btnMedium;
        private Button btnHard;
        private Button btnBack;
    }
}