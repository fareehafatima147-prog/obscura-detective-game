using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ObscuraForms
{
    public partial class GameForm : Form
    {
        private Player _player;
        private int _category, _levelNum;
        private Level _level;
        private List<Crime> _cases;
        private int _currentCaseIndex = 0;
        private GameManager _gm;
        private int _casesCompleted = 0;
        private int _totalEarned = 0;
        private List<string> _caseResults = new List<string>();

        public GameForm(Player player, int category, int levelNum)
        {
            InitializeComponent();

            _player = player;
            _category = category;
            _levelNum = levelNum;

            _level = levelNum == 1
                ? Level.Basic
                : levelNum == 2
                    ? Level.Medium
                    : Level.Hard;

            _gm = new GameManager(_player);
            _cases = _gm.GetCases(_category, _levelNum);

            ApplyTheme();

            LoadCase(0);
        }

        private void ApplyTheme()
        {
            ThemeHelper.ApplyFormTheme(this);

            ThemeHelper.StyleTitleLabel(lblCaseTitle, 18f);

            ThemeHelper.StyleLabel(lblSuspects);
            ThemeHelper.StyleLabel(lblAttempts);
            ThemeHelper.StyleLabel(lblHints);
            ThemeHelper.StyleLabel(lblScore);

            ThemeHelper.StylePrimaryButton(btnAccuse);
            ThemeHelper.StyleSecondaryButton(btnHint);
            ThemeHelper.StyleDangerButton(btnQuit);

            rtbStatement.BackColor = ThemeHelper.PanelBg;
            rtbStatement.ForeColor = ThemeHelper.TextLight;
            rtbStatement.BorderStyle = BorderStyle.None;
            rtbStatement.Font = new Font("Segoe UI", 10);

            listSuspects.BackColor = ThemeHelper.InputBg;
            listSuspects.ForeColor = ThemeHelper.TextLight;
            listSuspects.BorderStyle = BorderStyle.None;
            listSuspects.Font = new Font("Segoe UI", 10);
        }

        private void LoadCase(int index)
        {
            if (index >= _cases.Count)
            {
                ShowLevelComplete();
                return;
            }

            Crime crime = _cases[index];

            _player.StartSession(_level);

            lblCaseTitle.Text =
                "CASE FILE: " +
                crime.CaseTitle.ToUpper() +
                "   [" +
                crime.Difficulty +
                "]";

            rtbStatement.Text =
                "CASE SUMMARY\r\n" +
                "────────────────────────\r\n\r\n" +
                crime.CaseStatement;

            listSuspects.Items.Clear();

            foreach (var s in crime.Suspects)
            {
                listSuspects.Items.Add("🕵 " + s);
            }

            UpdateLabels();
        }

        private void UpdateLabels()
        {
            lblAttempts.Text =
                "Attempts Remaining: " +
                (_level.MaxAttempts - _player.SessionAttemptsUsed);

            lblHints.Text =
                "Hints Available: " +
                (_level.MaxHints - _player.SessionHintsUsed);

            lblScore.Text =
                "Detective Score: " +
                _player.TotalScore +
                " pts";
        }

        private void btnAccuse_Click(object sender, EventArgs e)
        {
            if (listSuspects.SelectedItem == null)
            {
                MessageBox.Show("Select a suspect first!", "Error");
                return;
            }

            string chosen =
                listSuspects.SelectedItem.ToString().Replace("🕵 ", "");

            Crime crime = _cases[_currentCaseIndex];

            if (crime.SolveCase(chosen))
            {
                int earned = _player.CalculateCaseScore();

                _player.CommitScore(earned);

                _casesCompleted++;
                _totalEarned += earned;

                _caseResults.Add(
                    "✔ " + crime.CaseTitle +
                    "\n     Score: +" + earned + " pts" +
                    "\n     Attempts used: " + _player.SessionAttemptsUsed +
                    "\n     Hints used: " + _player.SessionHintsUsed
                );

                MessageBox.Show(
                    "Case Solved!\n\nScore earned: " +
                    earned +
                    "\nTotal Score: " +
                    _player.TotalScore,
                    "Success"
                );

                _currentCaseIndex++;

                LoadCase(_currentCaseIndex);
            }
            else
            {
                _player.UseAttempt();

                if (!_player.HasAttemptsLeft())
                {
                    _caseResults.Add(
                        "✘ " + crime.CaseTitle +
                        "\n     Score: 0 pts (failed)" +
                        "\n     Attempts used: " + _player.SessionAttemptsUsed +
                        "\n     Hints used: " + _player.SessionHintsUsed
                    );

                    MessageBox.Show(
                        "All attempts exhausted.\nCase Failed.",
                        "Failed"
                    );

                    _currentCaseIndex++;

                    LoadCase(_currentCaseIndex);
                }
                else
                {
                    MessageBox.Show(
                        "Wrong suspect.\nPenalty will apply if solved later.",
                        "Incorrect"
                    );

                    UpdateLabels();
                }
            }
        }

        private void btnHint_Click(object sender, EventArgs e)
        {
            Crime crime = _cases[_currentCaseIndex];

            if (_player.UseHint())
            {
                string hint =
                    crime.GetHint(_player.SessionHintsUsed - 1);

                MessageBox.Show(
                    hint,
                    "Investigation Hint"
                );

                UpdateLabels();
            }
            else
            {
                MessageBox.Show(
                    "No hints remaining!",
                    "Hint Limit Reached"
                );
            }
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            _player.QuitCase();

            new CategoryForm(_player).Show();

            Close();
        }

        private void ShowLevelComplete()
        {
            _gm.UnlockNextLevel(_category, _levelNum);
            DatabaseHelper.SaveProgress(_player);

            string summary = "=== LEVEL COMPLETE ===\n\n";
            foreach (string result in _caseResults)
                summary += result + "\n\n";
            summary += "──────────────────────";
            summary += "\nCases solved:     " + _casesCompleted + " / " + _cases.Count;
            summary += "\nScore this level: " + _totalEarned + " pts";
            summary += "\nTotal Score:      " + _player.TotalScore + " pts";
            summary += "\n──────────────────────";

            MessageBox.Show(summary, "Level Complete");

            // only prompt if there is a next level
            if (_levelNum < 3)
            {
                string nextLevelName = _levelNum == 1 ? "Medium" : "Hard";
                DialogResult result = MessageBox.Show(
                    "Would you like to play " + nextLevelName + " level now?",
                    "Next Level Unlocked!",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    new GameForm(_player, _category, _levelNum + 1).Show();
                    this.Close();
                }
                else
                {
                    new CategoryForm(_player).Show();
                    this.Close();
                }
            }
            else
            {
                MessageBox.Show(
                    "You completed ALL levels in this category!\nTotal Score: " + _player.TotalScore,
                    "Category Complete!"
                );
                new CategoryForm(_player).Show();
                this.Close();
            }
        }
    }
}