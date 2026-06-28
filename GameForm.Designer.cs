using System;
using System.Drawing;
using System.Windows.Forms;

namespace ObscuraForms
{
    partial class GameForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblCaseTitle = new Label();
            rtbStatement = new RichTextBox();
            lblSuspects = new Label();
            listSuspects = new ListBox();
            lblAttempts = new Label();
            lblHints = new Label();
            lblScore = new Label();
            btnAccuse = new Button();
            btnHint = new Button();
            btnQuit = new Button();

            SuspendLayout();

            lblCaseTitle.Location = new Point(25, 20);
            lblCaseTitle.Size = new Size(820, 40);

            rtbStatement.Location = new Point(25, 70);
            rtbStatement.Size = new Size(820, 180);
            rtbStatement.ReadOnly = true;
            rtbStatement.Name = "rtbStatement";

            lblSuspects.Text = "Suspects";
            lblSuspects.Location = new Point(25, 270);
            lblSuspects.AutoSize = true;

            listSuspects.Location = new Point(25, 300);
            listSuspects.Size = new Size(350, 180);
            listSuspects.Name = "listSuspects";

            lblAttempts.Location = new Point(420, 310);
            lblAttempts.AutoSize = true;

            lblHints.Location = new Point(420, 350);
            lblHints.AutoSize = true;

            lblScore.Location = new Point(420, 390);
            lblScore.AutoSize = true;

            btnAccuse.Text = "Accuse";
            btnAccuse.Location = new Point(25, 510);
            btnAccuse.Size = new Size(180, 45);
            btnAccuse.Click += new EventHandler(btnAccuse_Click);

            btnHint.Text = "Get Hint";
            btnHint.Location = new Point(225, 510);
            btnHint.Size = new Size(180, 45);
            btnHint.Click += new EventHandler(btnHint_Click);

            btnQuit.Text = "Quit Case";
            btnQuit.Location = new Point(425, 510);
            btnQuit.Size = new Size(180, 45);
            btnQuit.Click += new EventHandler(btnQuit_Click);

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;

            ClientSize = new Size(900, 600);

            Controls.Add(lblCaseTitle);
            Controls.Add(rtbStatement);
            Controls.Add(lblSuspects);
            Controls.Add(listSuspects);
            Controls.Add(lblAttempts);
            Controls.Add(lblHints);
            Controls.Add(lblScore);
            Controls.Add(btnAccuse);
            Controls.Add(btnHint);
            Controls.Add(btnQuit);

            Name = "GameForm";
            Text = "Obscura Investigation";

            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblCaseTitle;
        private RichTextBox rtbStatement;
        private Label lblSuspects;
        private ListBox listSuspects;
        private Label lblAttempts;
        private Label lblHints;
        private Label lblScore;
        private Button btnAccuse;
        private Button btnHint;
        private Button btnQuit;
    }
}