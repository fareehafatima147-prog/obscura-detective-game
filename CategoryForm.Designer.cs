using System.Drawing;
using System.Windows.Forms;

namespace ObscuraForms
{
    partial class CategoryForm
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
            btnPhysical = new Button();
            btnDigital = new Button();
            btnPsych = new Button();
            btnBack = new Button();
            SuspendLayout();

            // ── Form ──────────────────────────────────────
            ClientSize = new Size(520, 460);
            Name = "CategoryForm";
            Text = "Obscura — Select Category";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            // ── Title ─────────────────────────────────────
            lblTitle.Text = "Choose Your Case";
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(135, 40);

            // ── Subtitle ──────────────────────────────────
            lblSubtitle.Text = "Select a crime category to investigate";
            lblSubtitle.AutoSize = true;
            lblSubtitle.Location = new Point(110, 88);

            // ── Physical button ───────────────────────────
            btnPhysical.Text = "🔪  Physical Crimes";
            btnPhysical.Location = new Point(110, 145);
            btnPhysical.Size = new Size(300, 60);
            btnPhysical.Click += btnPhysical_Click;

            // ── Digital button ────────────────────────────
            btnDigital.Text = "💻  Digital Crimes";
            btnDigital.Location = new Point(110, 220);
            btnDigital.Size = new Size(300, 60);
            btnDigital.Click += btnDigital_Click;

            // ── Psychological button ──────────────────────
            btnPsych.Text = "🧠  Psychological Crimes";
            btnPsych.Location = new Point(110, 295);
            btnPsych.Size = new Size(300, 60);
            btnPsych.Click += btnPsych_Click;

            // ── Back button ───────────────────────────────
            btnBack.Text = "← Back to Menu";
            btnBack.Location = new Point(110, 375);
            btnBack.Size = new Size(300, 38);
            btnBack.Click += btnBack_Click;

            // ── Add controls ──────────────────────────────
            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);
            Controls.Add(btnPhysical);
            Controls.Add(btnDigital);
            Controls.Add(btnPsych);
            Controls.Add(btnBack);
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle;
        private Label lblSubtitle;
        private Button btnPhysical;
        private Button btnDigital;
        private Button btnPsych;
        private Button btnBack;
    }
}