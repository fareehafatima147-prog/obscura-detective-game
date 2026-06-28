using System.Drawing;
using System.Windows.Forms;

namespace ObscuraForms
{
    public static class ThemeHelper
    {
        // ── Core Colors ──────────────────────────────────
        public static readonly Color DarkBg = Color.FromArgb(15, 15, 30);
        public static readonly Color PanelBg = Color.FromArgb(25, 25, 50);
        public static readonly Color AccentGold = Color.FromArgb(212, 175, 55);
        public static readonly Color AccentPurple = Color.FromArgb(138, 43, 226);
        public static readonly Color TextLight = Color.FromArgb(220, 220, 240);
        public static readonly Color TextMuted = Color.FromArgb(140, 140, 170);
        public static readonly Color InputBg = Color.FromArgb(35, 35, 65);
        public static readonly Color BorderColor = Color.FromArgb(80, 80, 130);

        // ── Apply background to any form ─────────────────
        public static void ApplyFormTheme(Form form)
        {
            form.BackColor = DarkBg;
            form.ForeColor = TextLight;
            form.Font = new Font("Segoe UI", 10f);
        }

        // ── Style a primary button (gold) ─────────────────
        public static void StylePrimaryButton(Button btn)
        {
            btn.BackColor = AccentGold;
            btn.ForeColor = Color.FromArgb(15, 15, 30);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
        }

        // ── Style a secondary button (outline purple) ─────
        public static void StyleSecondaryButton(Button btn)
        {
            btn.BackColor = PanelBg;
            btn.ForeColor = TextLight;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderColor = BorderColor;
            btn.FlatAppearance.BorderSize = 1;
            btn.Font = new Font("Segoe UI", 10f);
            btn.Cursor = Cursors.Hand;
        }

        // ── Style a danger button (quit/logout) ───────────
        public static void StyleDangerButton(Button btn)
        {
            btn.BackColor = Color.FromArgb(140, 30, 30);
            btn.ForeColor = TextLight;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
        }

        // ── Style a text input ────────────────────────────
        public static void StyleTextBox(TextBox txt)
        {
            txt.BackColor = InputBg;
            txt.ForeColor = TextLight;
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.Font = new Font("Segoe UI", 10f);
        }

        // ── Style a label as a section title ──────────────
        public static void StyleTitleLabel(Label lbl, float size = 20f)
        {
            lbl.ForeColor = AccentGold;
            lbl.Font = new Font("Segoe UI", size, FontStyle.Bold);
        }

        // ── Style a regular label ─────────────────────────
        public static void StyleLabel(Label lbl)
        {
            lbl.ForeColor = TextMuted;
            lbl.Font = new Font("Segoe UI", 10f);
        }
    }
}