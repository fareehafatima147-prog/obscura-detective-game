using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
namespace obscura__crime_gamesystem_complete_code_
{
    // connection string for integration
    public static class AppConfig
    {
        public const string ConnectionString =
            @"Data Source=fareeha-fatima\SQLEXPRESS;" +
            "Initial Catalog=obscura;" +
            "Integrated Security=True;" +
            "TrustServerCertificate=True;";
    }
    // ─────────────────────────────────────────────────────
    // LEVEL
    // ─────────────────────────────────────────────────────
    public class Level
    {
        public int LevelId { get; set; }
        public string LevelName { get; set; }
        public int MaxAttempts { get; set; }
        public int MaxHints { get; set; }
        public int PenaltyPerWrongAttempt { get; set; }
        public int PenaltyPerHint { get; set; }

        public static Level Basic = new Level
        {
            LevelId = 1,
            LevelName = "Basic",
            MaxAttempts = 4,
            MaxHints = 3,
            PenaltyPerWrongAttempt = 15,
            PenaltyPerHint = 0
        };
        public static Level Medium = new Level
        {
            LevelId = 2,
            LevelName = "Medium",
            MaxAttempts = 3,
            MaxHints = 3,
            PenaltyPerWrongAttempt = 20,
            PenaltyPerHint = 5
        };
        public static Level Hard = new Level
        {
            LevelId = 3,
            LevelName = "Hard",
            MaxAttempts = 2,
            MaxHints = 2,
            PenaltyPerWrongAttempt = 25,
            PenaltyPerHint = 10
        };
    }

    // ─────────────────────────────────────────────────────
    // PLAYER
    // ─────────────────────────────────────────────────────
    public class Player
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public int TotalScore { get; set; } = 0;
        public Level CurrentLevel { get; set; }

        public int SessionAttemptsUsed { get; set; } = 0;
        public int SessionHintsUsed { get; set; } = 0;

        public bool PhysicalBasicDone { get; set; } = false;
        public bool PhysicalMediumUnlocked { get; set; } = false;
        public bool PhysicalMediumDone { get; set; } = false;
        public bool PhysicalHardUnlocked { get; set; } = false;
        public bool PhysicalHardDone { get; set; } = false;

        public bool DigitalBasicDone { get; set; } = false;
        public bool DigitalMediumUnlocked { get; set; } = false;
        public bool DigitalMediumDone { get; set; } = false;
        public bool DigitalHardUnlocked { get; set; } = false;
        public bool DigitalHardDone { get; set; } = false;

        public bool PsychBasicDone { get; set; } = false;
        public bool PsychMediumUnlocked { get; set; } = false;
        public bool PsychMediumDone { get; set; } = false;
        public bool PsychHardUnlocked { get; set; } = false;
        public bool PsychHardDone { get; set; } = false;

        public Player(int userId, string username, string email, string password)
        {
            UserId = userId;
            Username = username;
            Email = email;
            PasswordHash = password;
        }

        public void StartSession(Level level)
        {
            CurrentLevel = level;
            SessionAttemptsUsed = 0;
            SessionHintsUsed = 0;
        }

        public void CommitScore(int score)
        {
            TotalScore += Math.Max(0, score);
        }

        public void QuitCase()
        {
            SessionAttemptsUsed = 0;
            SessionHintsUsed = 0;
            Console.WriteLine("\n[!] You quit. No score earned. Case marked as Unplayed.");
        }

        public bool UseAttempt()
        {
            if (SessionAttemptsUsed < CurrentLevel.MaxAttempts)
            {
                SessionAttemptsUsed++;
                return true;
            }
            return false;
        }

        public bool UseHint()
        {
            if (SessionHintsUsed < CurrentLevel.MaxHints)
            {
                SessionHintsUsed++;
                return true;
            }
            return false;
        }

        public bool HasAttemptsLeft() => SessionAttemptsUsed < CurrentLevel.MaxAttempts;
        public bool HasHintsLeft() => SessionHintsUsed < CurrentLevel.MaxHints;

        public int CalculateCaseScore()
        {
            int score = 100
                - (SessionAttemptsUsed * CurrentLevel.PenaltyPerWrongAttempt)
                - (SessionHintsUsed * CurrentLevel.PenaltyPerHint);
            return Math.Max(0, score);
        }
    }

    // ─────────────────────────────────────────────────────
    // ABSTRACT CRIME BASE
    // ─────────────────────────────────────────────────────
    public abstract class Crime
    {
        public int CaseID { get; set; }
        public string CaseTitle { get; set; }
        public string Difficulty { get; set; }
        public string CaseStatement { get; set; }
        public int CategoryID { get; set; }
        public int LevelId { get; set; }
        public List<string> Suspects { get; set; }
        public List<string> Hints { get; set; }

        public abstract bool SolveCase(string chosenSuspect);
        public abstract string GetHint(int hintIndex);
    }

    public abstract class PhysicalCrime : Crime
    {
        public string WeaponUsed { get; set; }
        public string CrimeLocation { get; set; }
        public string TimeOfCrime { get; set; }
    }

    public abstract class DigitalCrime : Crime
    {
        public string IPAddress { get; set; }
        public string DeviceInvolved { get; set; }
        public string Platform { get; set; }
    }

    public abstract class PsychologicalCrime : Crime
    {
        public string Motive { get; set; }
        public string ManipulationTactic { get; set; }
        public string VictimProfile { get; set; }
    }

    // ─────────────────────────────────────────────────────
    // PHYSICAL CRIMES
    // ─────────────────────────────────────────────────────

    // BASIC 1
    public class TheftCase : PhysicalCrime
    {
        private string CorrectSuspect = "Gardener";
        public TheftCase()
        {
            CaseID = 101; CaseTitle = "Jewelry Theft"; Difficulty = "Basic";
            CategoryID = 1; LevelId = 1;
            CaseStatement = "A necklace was stolen from a house.\nThree people visited that day.";
            WeaponUsed = "None"; CrimeLocation = "Living Room"; TimeOfCrime = "3 PM";
            Suspects = new List<string> { "Maid", "Gardener", "Electrician" };
            Hints = new List<string>
                {
                    "The suspect had muddy shoes.",
                    "The suspect works outside.",
                    "He was seen near the window."
                };
        }
        public override bool SolveCase(string s) => s.Equals(CorrectSuspect, StringComparison.OrdinalIgnoreCase);
        public override string GetHint(int i) => (i >= 0 && i < Hints.Count) ? Hints[i] : "No more hints!";
    }

    // BASIC 2
    public class VandalismCase : PhysicalCrime
    {
        private string CorrectSuspect = "Teenager";
        public VandalismCase()
        {
            CaseID = 102; CaseTitle = "Park Vandalism"; Difficulty = "Basic";
            CategoryID = 1; LevelId = 1;
            CaseStatement = "Park benches were spray-painted overnight.\nCCTV captured three individuals nearby.";
            WeaponUsed = "Spray Paint"; CrimeLocation = "City Park"; TimeOfCrime = "11 PM";
            Suspects = new List<string> { "Security Guard", "Teenager", "Street Vendor" };
            Hints = new List<string>
                {
                    "The suspect had paint stains on their jacket.",
                    "The suspect was seen near the park at midnight.",
                    "The suspect had a backpack with art supplies."
                };
        }
        public override bool SolveCase(string s) => s.Equals(CorrectSuspect, StringComparison.OrdinalIgnoreCase);
        public override string GetHint(int i) => (i >= 0 && i < Hints.Count) ? Hints[i] : "No more hints!";
    }

    // MEDIUM 1
    public class RobberyCase : PhysicalCrime
    {
        private string CorrectSuspect = "Ex-Employee";
        public RobberyCase()
        {
            CaseID = 103; CaseTitle = "Bank Robbery"; Difficulty = "Medium";
            CategoryID = 1; LevelId = 2;
            CaseStatement = "A bank was robbed at gunpoint.\nThree suspects were identified near the scene.";
            WeaponUsed = "Pistol"; CrimeLocation = "Downtown Bank"; TimeOfCrime = "10 AM";
            Suspects = new List<string> { "Customer", "Ex-Employee", "Delivery Man" };
            Hints = new List<string>
                {
                    "The suspect knew the vault code.",
                    "The suspect had a grudge against the bank.",
                    "Security footage shows a familiar face."
                };
        }
        public override bool SolveCase(string s) => s.Equals(CorrectSuspect, StringComparison.OrdinalIgnoreCase);
        public override string GetHint(int i) => (i >= 0 && i < Hints.Count) ? Hints[i] : "No more hints!";
    }

    // MEDIUM 2
    public class AssaultCase : PhysicalCrime
    {
        private string CorrectSuspect = "Neighbor";
        public AssaultCase()
        {
            CaseID = 104; CaseTitle = "Street Assault"; Difficulty = "Medium";
            CategoryID = 1; LevelId = 2;
            CaseStatement = "A man was assaulted outside his apartment.\nThree people were seen in the area.";
            WeaponUsed = "Metal Rod"; CrimeLocation = "Apartment Alley"; TimeOfCrime = "9 PM";
            Suspects = new List<string> { "Neighbor", "Passerby", "Shopkeeper" };
            Hints = new List<string>
                {
                    "The suspect had a recent argument with the victim.",
                    "A witness heard shouting from the suspect's floor.",
                    "The suspect's alibi doesn't match CCTV timings."
                };
        }
        public override bool SolveCase(string s) => s.Equals(CorrectSuspect, StringComparison.OrdinalIgnoreCase);
        public override string GetHint(int i) => (i >= 0 && i < Hints.Count) ? Hints[i] : "No more hints!";
    }

    // HARD 1
    public class HitAndRunCase : PhysicalCrime
    {
        private string CorrectSuspect = "Businessman";
        public HitAndRunCase()
        {
            CaseID = 105; CaseTitle = "Hit and Run"; Difficulty = "Hard";
            CategoryID = 1; LevelId = 3;
            CaseStatement = "A pedestrian was hit by a speeding car that fled the scene.\nThree vehicle owners are suspects.";
            WeaponUsed = "Car"; CrimeLocation = "Main Boulevard"; TimeOfCrime = "1 AM";
            Suspects = new List<string> { "Taxi Driver", "Businessman", "College Student" };
            Hints = new List<string>
                {
                    "The suspect's car has a dent on the front bumper.",
                    "The suspect was seen speeding on traffic cam."
                };
        }
        public override bool SolveCase(string s) => s.Equals(CorrectSuspect, StringComparison.OrdinalIgnoreCase);
        public override string GetHint(int i) => (i >= 0 && i < Hints.Count) ? Hints[i] : "No more hints!";
    }

    // HARD 2
    public class MurderCase : PhysicalCrime
    {
        private string CorrectSuspect = "Butler";
        public MurderCase()
        {
            CaseID = 106; CaseTitle = "Mansion Murder"; Difficulty = "Hard";
            CategoryID = 1; LevelId = 3;
            CaseStatement = "A millionaire was found dead in his locked study.\nOnly three people had keys.";
            WeaponUsed = "Poison"; CrimeLocation = "Mansion Study"; TimeOfCrime = "Midnight";
            Suspects = new List<string> { "Butler", "Niece", "Chef" };
            Hints = new List<string>
                {
                    "The suspect served the victim his last drink.",
                    "Traces of poison were found in the tea set."
                };
        }
        public override bool SolveCase(string s) => s.Equals(CorrectSuspect, StringComparison.OrdinalIgnoreCase);
        public override string GetHint(int i) => (i >= 0 && i < Hints.Count) ? Hints[i] : "No more hints!";
    }

    // ─────────────────────────────────────────────────────
    // DIGITAL CRIMES
    // ─────────────────────────────────────────────────────

    // BASIC 1
    public class IdentityTheftCase : DigitalCrime
    {
        private string CorrectSuspect = "Freelancer";
        public IdentityTheftCase()
        {
            CaseID = 201; CaseTitle = "Identity Theft"; Difficulty = "Basic";
            CategoryID = 2; LevelId = 1;
            CaseStatement = "A person's identity was stolen to open fake bank accounts.\nThree people had access to their documents.";
            IPAddress = "10.0.0.5"; DeviceInvolved = "Personal Laptop"; Platform = "Online Banking";
            Suspects = new List<string> { "Freelancer", "Bank Clerk", "Relative" };
            Hints = new List<string>
                {
                    "The suspect recently asked for personal ID documents.",
                    "The suspect has knowledge of document forgery.",
                    "The suspect had financial troubles recently."
                };
        }
        public override bool SolveCase(string s) => s.Equals(CorrectSuspect, StringComparison.OrdinalIgnoreCase);
        public override string GetHint(int i) => (i >= 0 && i < Hints.Count) ? Hints[i] : "No more hints!";
    }

    // BASIC 2
    public class FakeNewsCase : DigitalCrime
    {
        private string CorrectSuspect = "Blogger";
        public FakeNewsCase()
        {
            CaseID = 202; CaseTitle = "Fake News Spread"; Difficulty = "Basic";
            CategoryID = 2; LevelId = 1;
            CaseStatement = "A false news article went viral causing public panic.\nThree people are traced as origin suspects.";
            IPAddress = "192.168.0.22"; DeviceInvolved = "Tablet"; Platform = "Social Media";
            Suspects = new List<string> { "Journalist", "Blogger", "Student" };
            Hints = new List<string>
                {
                    "The suspect runs an anonymous online account.",
                    "The IP traces to a home network registered to the suspect.",
                    "The suspect had previously spread misleading content."
                };
        }
        public override bool SolveCase(string s) => s.Equals(CorrectSuspect, StringComparison.OrdinalIgnoreCase);
        public override string GetHint(int i) => (i >= 0 && i < Hints.Count) ? Hints[i] : "No more hints!";
    }

    // MEDIUM 1
    public class CyberBullyingCase : DigitalCrime
    {
        private string CorrectSuspect = "Classmate";
        public CyberBullyingCase()
        {
            CaseID = 203; CaseTitle = "Cyberbullying"; Difficulty = "Medium";
            CategoryID = 2; LevelId = 2;
            CaseStatement = "A student received anonymous threatening messages online.\nThree people had motive and access.";
            IPAddress = "172.16.0.8"; DeviceInvolved = "Smartphone"; Platform = "Instagram";
            Suspects = new List<string> { "Classmate", "Online Stranger", "Ex-Friend" };
            Hints = new List<string>
                {
                    "The suspect used a fake account created recently.",
                    "The suspect had a public fight with the victim last week.",
                    "Device metadata matches the suspect's phone model."
                };
        }
        public override bool SolveCase(string s) => s.Equals(CorrectSuspect, StringComparison.OrdinalIgnoreCase);
        public override string GetHint(int i) => (i >= 0 && i < Hints.Count) ? Hints[i] : "No more hints!";
    }

    // MEDIUM 2
    public class PhishingCase : DigitalCrime
    {
        private string CorrectSuspect = "IT Contractor";
        public PhishingCase()
        {
            CaseID = 204; CaseTitle = "Phishing Attack"; Difficulty = "Medium";
            CategoryID = 2; LevelId = 2;
            CaseStatement = "Employees received fake emails stealing their credentials.\nThree people had access to company email lists.";
            IPAddress = "203.0.113.5"; DeviceInvolved = "Office PC"; Platform = "Email Server";
            Suspects = new List<string> { "HR Manager", "IT Contractor", "Intern" };
            Hints = new List<string>
                {
                    "The suspect had access to employee email lists.",
                    "The phishing domain was registered a week before the attack.",
                    "The suspect was seen accessing server logs after hours."
                };
        }
        public override bool SolveCase(string s) => s.Equals(CorrectSuspect, StringComparison.OrdinalIgnoreCase);
        public override string GetHint(int i) => (i >= 0 && i < Hints.Count) ? Hints[i] : "No more hints!";
    }

    // HARD 1
    public class HackingCase : DigitalCrime
    {
        private string CorrectSuspect = "IT Intern";
        public HackingCase()
        {
            CaseID = 205; CaseTitle = "Company Data Breach"; Difficulty = "Hard";
            CategoryID = 2; LevelId = 3;
            CaseStatement = "Sensitive company data was leaked online.\nOnly a few employees had admin access.";
            IPAddress = "192.168.1.10"; DeviceInvolved = "Office Laptop"; Platform = "Company Server";
            Suspects = new List<string> { "Receptionist", "IT Intern", "Accountant" };
            Hints = new List<string>
                {
                    "The suspect had admin-level server access.",
                    "Login logs show access at 2 AM from the suspect's credentials."
                };
        }
        public override bool SolveCase(string s) => s.Equals(CorrectSuspect, StringComparison.OrdinalIgnoreCase);
        public override string GetHint(int i) => (i >= 0 && i < Hints.Count) ? Hints[i] : "No more hints!";
    }

    // HARD 2
    public class FraudCase : DigitalCrime
    {
        private string CorrectSuspect = "Accountant";
        public FraudCase()
        {
            CaseID = 206; CaseTitle = "Financial Fraud"; Difficulty = "Hard";
            CategoryID = 2; LevelId = 3;
            CaseStatement = "Millions were siphoned from company accounts via fake transactions.\nThree employees had financial system access.";
            IPAddress = "10.10.10.1"; DeviceInvolved = "Work Laptop"; Platform = "ERP System";
            Suspects = new List<string> { "CEO", "Accountant", "Auditor" };
            Hints = new List<string>
                {
                    "The suspect modified transaction records last Tuesday.",
                    "A hidden offshore account traces back to the suspect."
                };
        }
        public override bool SolveCase(string s) => s.Equals(CorrectSuspect, StringComparison.OrdinalIgnoreCase);
        public override string GetHint(int i) => (i >= 0 && i < Hints.Count) ? Hints[i] : "No more hints!";
    }

    // ─────────────────────────────────────────────────────
    // PSYCHOLOGICAL CRIMES
    // ─────────────────────────────────────────────────────

    // BASIC 1
    public class HarassmentCase : PsychologicalCrime
    {
        private string CorrectSuspect = "Coworker";
        public HarassmentCase()
        {
            CaseID = 301; CaseTitle = "Workplace Harassment"; Difficulty = "Basic";
            CategoryID = 3; LevelId = 1;
            CaseStatement = "An employee filed a harassment complaint.\nThree colleagues are under investigation.";
            Motive = "Power"; ManipulationTactic = "Intimidation"; VictimProfile = "Junior Employee";
            Suspects = new List<string> { "Manager", "Coworker", "Security Guard" };
            Hints = new List<string>
                {
                    "The suspect was reported by two other employees before.",
                    "Emails show threatening language from the suspect.",
                    "The suspect followed the victim after work hours."
                };
        }
        public override bool SolveCase(string s) => s.Equals(CorrectSuspect, StringComparison.OrdinalIgnoreCase);
        public override string GetHint(int i) => (i >= 0 && i < Hints.Count) ? Hints[i] : "No more hints!";
    }

    // BASIC 2
    public class ManipulationCase : PsychologicalCrime
    {
        private string CorrectSuspect = "Friend";
        public ManipulationCase()
        {
            CaseID = 302; CaseTitle = "Manipulation Case"; Difficulty = "Basic";
            CategoryID = 3; LevelId = 1;
            CaseStatement = "A teenager was manipulated into stealing from their parents.\nThree people influenced them regularly.";
            Motive = "Greed"; ManipulationTactic = "Emotional Abuse"; VictimProfile = "Teenager";
            Suspects = new List<string> { "Friend", "Online Contact", "Cousin" };
            Hints = new List<string>
                {
                    "The suspect pressured the victim regularly.",
                    "Messages show the suspect planned this for weeks.",
                    "The suspect benefited financially from the victim."
                };
        }
        public override bool SolveCase(string s) => s.Equals(CorrectSuspect, StringComparison.OrdinalIgnoreCase);
        public override string GetHint(int i) => (i >= 0 && i < Hints.Count) ? Hints[i] : "No more hints!";
    }

    // MEDIUM 1
    public class FalseConfessionCase : PsychologicalCrime
    {
        private string CorrectSuspect = "Detective";
        public FalseConfessionCase()
        {
            CaseID = 303; CaseTitle = "False Confession"; Difficulty = "Medium";
            CategoryID = 3; LevelId = 2;
            CaseStatement = "An innocent person confessed to a crime they didn't commit.\nSomeone psychologically forced them.";
            Motive = "Cover-up"; ManipulationTactic = "Coercion"; VictimProfile = "Young Suspect";
            Suspects = new List<string> { "Detective", "Lawyer", "Witness" };
            Hints = new List<string>
                {
                    "The suspect had access to the victim during questioning.",
                    "The confession was made after 12 hours of isolated interrogation.",
                    "The suspect was known for using aggressive techniques."
                };
        }
        public override bool SolveCase(string s) => s.Equals(CorrectSuspect, StringComparison.OrdinalIgnoreCase);
        public override string GetHint(int i) => (i >= 0 && i < Hints.Count) ? Hints[i] : "No more hints!";
    }

    // MEDIUM 2
    public class ContradictionChainCase : PsychologicalCrime
    {
        private string CorrectSuspect = "Business Partner";
        public ContradictionChainCase()
        {
            CaseID = 304; CaseTitle = "Contradiction Chain"; Difficulty = "Medium";
            CategoryID = 3; LevelId = 2;
            CaseStatement = "A series of false statements were planted to frame an innocent man.\nThree people gave contradicting testimonies.";
            Motive = "Jealousy"; ManipulationTactic = "Gaslighting"; VictimProfile = "Businessman";
            Suspects = new List<string> { "Business Partner", "Secretary", "Rival" };
            Hints = new List<string>
                {
                    "One suspect's alibi changed three times.",
                    "The suspect had most to gain from the victim's downfall.",
                    "Financial records show suspicious transfers to the suspect."
                };
        }
        public override bool SolveCase(string s) => s.Equals(CorrectSuspect, StringComparison.OrdinalIgnoreCase);
        public override string GetHint(int i) => (i >= 0 && i < Hints.Count) ? Hints[i] : "No more hints!";
    }

    // HARD 1
    public class BlackmailCase : PsychologicalCrime
    {
        private string CorrectSuspect = "Business Partner";
        public BlackmailCase()
        {
            CaseID = 305; CaseTitle = "Blackmail Mystery"; Difficulty = "Hard";
            CategoryID = 3; LevelId = 3;
            CaseStatement = "A businessman was secretly blackmailed.\nOnly close colleagues knew his secrets.";
            Motive = "Money"; ManipulationTactic = "Fear"; VictimProfile = "Businessman";
            Suspects = new List<string> { "Assistant", "Business Partner", "Driver" };
            Hints = new List<string>
                {
                    "The suspect had access to the victim's financial records.",
                    "The suspect was present during private meetings."
                };
        }
        public override bool SolveCase(string s) => s.Equals(CorrectSuspect, StringComparison.OrdinalIgnoreCase);
        public override string GetHint(int i) => (i >= 0 && i < Hints.Count) ? Hints[i] : "No more hints!";
    }

    // HARD 2
    public class FalseAccusationCase : PsychologicalCrime
    {
        private string CorrectSuspect = "Ex-Partner";
        public FalseAccusationCase()
        {
            CaseID = 306; CaseTitle = "False Accusation"; Difficulty = "Hard";
            CategoryID = 3; LevelId = 3;
            CaseStatement = "A professor was falsely accused of misconduct.\nThe accusation was planted by someone close.";
            Motive = "Revenge"; ManipulationTactic = "Fabrication"; VictimProfile = "Professor";
            Suspects = new List<string> { "Student", "Ex-Partner", "Colleague" };
            Hints = new List<string>
                {
                    "The suspect had a bitter personal history with the victim.",
                    "Digital evidence was found planted on the suspect's device."
                };
        }
        public override bool SolveCase(string s) => s.Equals(CorrectSuspect, StringComparison.OrdinalIgnoreCase);
        public override string GetHint(int i) => (i >= 0 && i < Hints.Count) ? Hints[i] : "No more hints!";
    }

    // ─────────────────────────────────────────────────────
    // VALIDATION HELPER
    // ─────────────────────────────────────────────────────
    public static class ValidationHelper
    {
        public static int GetValidInt(int min, int max)
        {
            while (true)
            {
                try
                {
                    int value = Convert.ToInt32(Console.ReadLine());
                    if (value >= min && value <= max) return value;
                    Console.Write($"Enter a number between {min} and {max}: ");
                }
                catch
                {
                    Console.Write("Invalid input! Enter a number: ");
                }
            }
        }

        // ── NEW: resolves a suspect from either a number ("1","2","3")
        //         or a typed name against the suspects list.
        //         Returns the resolved suspect name, or null if invalid.
        public static string ResolveSuspect(string input, List<string> suspects)
        {
            if (string.IsNullOrWhiteSpace(input)) return null;

            input = input.Trim();

            // Try numeric selection first
            if (int.TryParse(input, out int index))
            {
                if (index >= 1 && index <= suspects.Count)
                    return suspects[index - 1];   // convert 1-based to 0-based
                return null;                       // number out of range
            }

            // Fall back to name match (case-insensitive)
            foreach (string s in suspects)
            {
                if (s.Equals(input, StringComparison.OrdinalIgnoreCase))
                    return s;
            }

            return null; // no match
        }
    }
    public static class DatabaseHelper
    {
        // ── Save new player, returns the DB-generated UserId ──
        public static int SavePlayer(Player player)
        {
            using (SqlConnection conn = new SqlConnection(AppConfig.ConnectionString))
            {
                conn.Open();

                // Insert into Players table
                string query = @"INSERT INTO Players (Username, Email, PasswordHash, TotalScore)
                             VALUES (@username, @email, @password, 0);
                             SELECT SCOPE_IDENTITY();";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@username", player.Username);
                cmd.Parameters.AddWithValue("@email", player.Email);
                cmd.Parameters.AddWithValue("@password", player.PasswordHash);
                int newId = Convert.ToInt32(cmd.ExecuteScalar());

                // Insert blank progress row for this player
                string progressQuery = "INSERT INTO PlayerProgress (UserId) VALUES (@userId)";
                SqlCommand cmd2 = new SqlCommand(progressQuery, conn);
                cmd2.Parameters.AddWithValue("@userId", newId);
                cmd2.ExecuteNonQuery();

                return newId;
            }
        }

        // ── Load player by email + password (Login) ──────────
        public static Player LoadPlayer(string email, string password)
        {
            using (SqlConnection conn = new SqlConnection(AppConfig.ConnectionString))
            {
                conn.Open();
                string query = @"
                SELECT p.UserId, p.Username, p.Email,
                       p.PasswordHash, p.TotalScore, pr.*
                FROM Players p
                JOIN PlayerProgress pr ON p.UserId = pr.UserId
                WHERE p.Email = @email AND p.PasswordHash = @password";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@password", password);
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    Player player = new Player(
                        Convert.ToInt32(reader["UserId"]),
                        reader["Username"].ToString(),
                        reader["Email"].ToString(),
                        reader["PasswordHash"].ToString()
                    );
                    player.TotalScore = Convert.ToInt32(reader["TotalScore"]);

                    // Load all 15 progress flags
                    player.PhysicalBasicDone = Convert.ToBoolean(reader["PhysicalBasicDone"]);
                    player.PhysicalMediumUnlocked = Convert.ToBoolean(reader["PhysicalMediumUnlocked"]);
                    player.PhysicalMediumDone = Convert.ToBoolean(reader["PhysicalMediumDone"]);
                    player.PhysicalHardUnlocked = Convert.ToBoolean(reader["PhysicalHardUnlocked"]);
                    player.PhysicalHardDone = Convert.ToBoolean(reader["PhysicalHardDone"]);

                    player.DigitalBasicDone = Convert.ToBoolean(reader["DigitalBasicDone"]);
                    player.DigitalMediumUnlocked = Convert.ToBoolean(reader["DigitalMediumUnlocked"]);
                    player.DigitalMediumDone = Convert.ToBoolean(reader["DigitalMediumDone"]);
                    player.DigitalHardUnlocked = Convert.ToBoolean(reader["DigitalHardUnlocked"]);
                    player.DigitalHardDone = Convert.ToBoolean(reader["DigitalHardDone"]);

                    player.PsychBasicDone = Convert.ToBoolean(reader["PsychBasicDone"]);
                    player.PsychMediumUnlocked = Convert.ToBoolean(reader["PsychMediumUnlocked"]);
                    player.PsychMediumDone = Convert.ToBoolean(reader["PsychMediumDone"]);
                    player.PsychHardUnlocked = Convert.ToBoolean(reader["PsychHardUnlocked"]);
                    player.PsychHardDone = Convert.ToBoolean(reader["PsychHardDone"]);

                    return player;
                }
                return null;
            }
        }

        // ── Save score + all 15 progress flags ───────────────
        public static void SaveProgress(Player player)
        {
            using (SqlConnection conn = new SqlConnection(AppConfig.ConnectionString))
            {
                conn.Open();
                string query = @"
                UPDATE Players SET TotalScore = @score
                WHERE UserId = @userId;

                UPDATE PlayerProgress SET
                    PhysicalBasicDone      = @pbd,
                    PhysicalMediumUnlocked = @pmu,
                    PhysicalMediumDone     = @pmd,
                    PhysicalHardUnlocked   = @phu,
                    PhysicalHardDone       = @phd,
                    DigitalBasicDone       = @dbd,
                    DigitalMediumUnlocked  = @dmu,
                    DigitalMediumDone      = @dmd,
                    DigitalHardUnlocked    = @dhu,
                    DigitalHardDone        = @dhd,
                    PsychBasicDone         = @psbd,
                    PsychMediumUnlocked    = @psmu,
                    PsychMediumDone        = @psmd,
                    PsychHardUnlocked      = @pshu,
                    PsychHardDone          = @pshd
                WHERE UserId = @userId;";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@userId", player.UserId);
                cmd.Parameters.AddWithValue("@score", player.TotalScore);
                cmd.Parameters.AddWithValue("@pbd", player.PhysicalBasicDone);
                cmd.Parameters.AddWithValue("@pmu", player.PhysicalMediumUnlocked);
                cmd.Parameters.AddWithValue("@pmd", player.PhysicalMediumDone);
                cmd.Parameters.AddWithValue("@phu", player.PhysicalHardUnlocked);
                cmd.Parameters.AddWithValue("@phd", player.PhysicalHardDone);
                cmd.Parameters.AddWithValue("@dbd", player.DigitalBasicDone);
                cmd.Parameters.AddWithValue("@dmu", player.DigitalMediumUnlocked);
                cmd.Parameters.AddWithValue("@dmd", player.DigitalMediumDone);
                cmd.Parameters.AddWithValue("@dhu", player.DigitalHardUnlocked);
                cmd.Parameters.AddWithValue("@dhd", player.DigitalHardDone);
                cmd.Parameters.AddWithValue("@psbd", player.PsychBasicDone);
                cmd.Parameters.AddWithValue("@psmu", player.PsychMediumUnlocked);
                cmd.Parameters.AddWithValue("@psmd", player.PsychMediumDone);
                cmd.Parameters.AddWithValue("@pshu", player.PsychHardUnlocked);
                cmd.Parameters.AddWithValue("@pshd", player.PsychHardDone);
                cmd.ExecuteNonQuery();
            }
        }

        // ── Check duplicate email ─────────────────────────────
        public static bool EmailExists(string email)
        {
            using (SqlConnection conn = new SqlConnection(AppConfig.ConnectionString))
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM Players WHERE Email = @email";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@email", email);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }
    }
    // ─────────────────────────────────────────────────────
    // USER MANAGER
    // ─────────────────────────────────────────────────────
    public class UserManager
    {
        //private List<Player> players = new List<Player>();

        public Player SignUp()
        {
            // ── Username ──────────────────────────────────────────────
            string username;
            while (true)
            {
                Console.Write("Enter Username: ");
                username = Console.ReadLine().Trim();
                if (!string.IsNullOrEmpty(username)) break;
                Console.WriteLine("[!] Username cannot be empty.");
            }

            // ── Email ─────────────────────────────────────────────────
            string email;
            while (true)
            {
                Console.Write("Enter Email: ");
                email = Console.ReadLine().Trim();

                if (string.IsNullOrEmpty(email))
                { Console.WriteLine("[!] Email cannot be empty."); continue; }

                int atIndex = email.IndexOf('@');
                bool hasAt = atIndex > 0;
                bool singleAt = email.IndexOf('@') == email.LastIndexOf('@');
                bool hasDotAfterAt = hasAt && email.LastIndexOf('.') > atIndex + 1;
                bool noSpaces = !email.Contains(' ');
                bool notEndDot = !email.EndsWith(".");

                if (hasAt && singleAt && hasDotAfterAt && noSpaces && notEndDot) break;

                Console.WriteLine("[!] Invalid email format. Example: user@example.com");
            }

            // ── Password ──────────────────────────────────────────────
            string password;
            while (true)
            {
                Console.Write("Enter Password (min 8 chars, letters + digits): ");
                password = Console.ReadLine();

                if (string.IsNullOrEmpty(password))
                { Console.WriteLine("[!] Password cannot be empty."); continue; }

                if (password.Length < 8)
                { Console.WriteLine("[!] Password must be at least 8 characters."); continue; }

                bool hasLetter = false, hasDigit = false;
                foreach (char c in password)
                {
                    if (char.IsLetter(c)) hasLetter = true;
                    if (char.IsDigit(c)) hasDigit = true;
                }
                if (!hasLetter)
                { Console.WriteLine("[!] Password must contain at least one letter."); continue; }
                if (!hasDigit)
                { Console.WriteLine("[!] Password must contain at least one digit."); continue; }

                break;
            }

            // ── Duplicate email check ─────────────────────────────────
            //
            if (DatabaseHelper.EmailExists(email))
            {
                Console.WriteLine("[!] Email already registered!");
                return null;
            }
            Player newPlayer = new Player(0, username, email, password);
            int newId = DatabaseHelper.SavePlayer(newPlayer);
            newPlayer.UserId = newId;
            Console.WriteLine("\nSignUp Successful! Welcome, " + username);
            return newPlayer;
        }

        public Player Login()
        {
            Console.Write("Enter Email: ");
            string email = Console.ReadLine();
            Console.Write("Enter Password: ");
            string password = Console.ReadLine();

            //foreach (Player p in players)
            //{
            //    if (p.Email == email && p.PasswordHash == password)
            //    {
            //        Console.WriteLine("\nLogin Successful! Welcome back, " + p.Username);
            //        return p;
            //    }
            //}
            Player p = DatabaseHelper.LoadPlayer(email, password);
            if (p != null)
            {
                Console.WriteLine("\nLogin Successful! Welcome back, " + p.Username);
                return p;
            }
            Console.WriteLine("\nInvalid Credentials!");
            return null;


        }
    }

    // ─────────────────────────────────────────────────────
    // GAME MANAGER
    // ─────────────────────────────────────────────────────
    public class GameManager
    {
        private Player _player;

        private List<Crime> PhysicalBasicCases;
        private List<Crime> PhysicalMediumCases;
        private List<Crime> PhysicalHardCases;

        private List<Crime> DigitalBasicCases;
        private List<Crime> DigitalMediumCases;
        private List<Crime> DigitalHardCases;

        private List<Crime> PsychBasicCases;
        private List<Crime> PsychMediumCases;
        private List<Crime> PsychHardCases;

        public GameManager(Player player)
        {
            _player = player;

            PhysicalBasicCases = new List<Crime> { new TheftCase(), new VandalismCase() };
            PhysicalMediumCases = new List<Crime> { new RobberyCase(), new AssaultCase() };
            PhysicalHardCases = new List<Crime> { new HitAndRunCase(), new MurderCase() };

            DigitalBasicCases = new List<Crime> { new IdentityTheftCase(), new FakeNewsCase() };
            DigitalMediumCases = new List<Crime> { new CyberBullyingCase(), new PhishingCase() };
            DigitalHardCases = new List<Crime> { new HackingCase(), new FraudCase() };

            PsychBasicCases = new List<Crime> { new HarassmentCase(), new ManipulationCase() };
            PsychMediumCases = new List<Crime> { new FalseConfessionCase(), new ContradictionChainCase() };
            PsychHardCases = new List<Crime> { new BlackmailCase(), new FalseAccusationCase() };
        }

        private string CategoryName(int category)
        {
            if (category == 1) return "Physical Crimes";
            if (category == 2) return "Digital Crimes";
            return "Psychological Crimes";
        }

        private string LevelStatus(bool done, bool unlocked)
        {
            if (done) return "[DONE]";
            if (unlocked) return "[OPEN]";
            return "[LOCKED]";
        }

        // ─────────────────────────────────────────────────────────────
        public void ShowMainMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("══════════════════════════════");
                Console.WriteLine("       OBSCURA - MAIN MENU    ");
                Console.WriteLine("══════════════════════════════");
                Console.WriteLine($" Player : {_player.Username}");
                Console.WriteLine($" Score  : {_player.TotalScore}");
                Console.WriteLine("──────────────────────────────");
                Console.WriteLine(" 1. Play Game");
                Console.WriteLine(" 2. View Score");
                Console.WriteLine(" 3. Logout");
                Console.WriteLine("══════════════════════════════");
                Console.Write("Choice: ");
                int choice = ValidationHelper.GetValidInt(1, 3);

                if (choice == 1) SelectCategoryMenu();
                else if (choice == 2) ShowScore();
                else break;
            }
        }

        private void ShowScore()
        {
            Console.Clear();
            Console.WriteLine($"\n Your Total Score: {_player.TotalScore}");
            Console.WriteLine(" Press any key to continue...");
            Console.ReadKey();
        }

        private void SelectCategoryMenu()
        {
            Console.Clear();
            Console.WriteLine("══════════════════════════════════════════════════");
            Console.WriteLine("             SELECT CRIME CATEGORY                ");
            Console.WriteLine("══════════════════════════════════════════════════");

            Console.WriteLine(
                $" 1. Physical Crimes      " +
                $"Basic:{(_player.PhysicalBasicDone ? "DONE" : "OPEN")}  " +
                $"Medium:{(_player.PhysicalMediumUnlocked ? (_player.PhysicalMediumDone ? "DONE" : "OPEN") : "LOCKED")}  " +
                $"Hard:{(_player.PhysicalHardUnlocked ? (_player.PhysicalHardDone ? "DONE" : "OPEN") : "LOCKED")}");

            Console.WriteLine(
                $" 2. Digital Crimes       " +
                $"Basic:{(_player.DigitalBasicDone ? "DONE" : "OPEN")}  " +
                $"Medium:{(_player.DigitalMediumUnlocked ? (_player.DigitalMediumDone ? "DONE" : "OPEN") : "LOCKED")}  " +
                $"Hard:{(_player.DigitalHardUnlocked ? (_player.DigitalHardDone ? "DONE" : "OPEN") : "LOCKED")}");

            Console.WriteLine(
                $" 3. Psychological Crimes " +
                $"Basic:{(_player.PsychBasicDone ? "DONE" : "OPEN")}  " +
                $"Medium:{(_player.PsychMediumUnlocked ? (_player.PsychMediumDone ? "DONE" : "OPEN") : "LOCKED")}  " +
                $"Hard:{(_player.PsychHardUnlocked ? (_player.PsychHardDone ? "DONE" : "OPEN") : "LOCKED")}");

            Console.WriteLine(" 4. Back");
            Console.WriteLine("══════════════════════════════════════════════════");
            Console.Write("Choice: ");
            int cat = ValidationHelper.GetValidInt(1, 4);
            if (cat == 4) return;
            SelectLevelMenu(cat);
        }

        private void SelectLevelMenu(int category)
        {
            Console.Clear();
            Console.WriteLine("══════════════════════════════════════════════════");
            Console.WriteLine($"   {CategoryName(category).ToUpper()} – SELECT LEVEL");
            Console.WriteLine("══════════════════════════════════════════════════");

            bool mediumUnlocked, hardUnlocked;
            bool basicDone, mediumDone, hardDone;

            if (category == 1)
            {
                basicDone = _player.PhysicalBasicDone;
                mediumUnlocked = _player.PhysicalMediumUnlocked;
                mediumDone = _player.PhysicalMediumDone;
                hardUnlocked = _player.PhysicalHardUnlocked;
                hardDone = _player.PhysicalHardDone;
            }
            else if (category == 2)
            {
                basicDone = _player.DigitalBasicDone;
                mediumUnlocked = _player.DigitalMediumUnlocked;
                mediumDone = _player.DigitalMediumDone;
                hardUnlocked = _player.DigitalHardUnlocked;
                hardDone = _player.DigitalHardDone;
            }
            else
            {
                basicDone = _player.PsychBasicDone;
                mediumUnlocked = _player.PsychMediumUnlocked;
                mediumDone = _player.PsychMediumDone;
                hardUnlocked = _player.PsychHardUnlocked;
                hardDone = _player.PsychHardDone;
            }

            Console.WriteLine($" 1. Basic   {(basicDone ? "[DONE]" : "[OPEN]")}");
            Console.WriteLine($" 2. Medium  {(mediumUnlocked ? (mediumDone ? "[DONE]" : "[OPEN]") : "[LOCKED]")}");
            Console.WriteLine($" 3. Hard    {(hardUnlocked ? (hardDone ? "[DONE]" : "[OPEN]") : "[LOCKED]")}");
            Console.WriteLine(" 4. Back");
            Console.WriteLine("══════════════════════════════════════════════════");
            Console.Write("Choice: ");
            int lvl = ValidationHelper.GetValidInt(1, 4);

            if (lvl == 4) return;

            if (lvl == 2 && !mediumUnlocked)
            {
                Console.WriteLine("\n[!] Complete Basic level of this category first!");
                Console.ReadKey();
                return;
            }
            if (lvl == 3 && !hardUnlocked)
            {
                Console.WriteLine("\n[!] Complete Medium level of this category first!");
                Console.ReadKey();
                return;
            }

            Level selectedLevel = lvl == 1 ? Level.Basic : lvl == 2 ? Level.Medium : Level.Hard;
            List<Crime> cases = GetCases(category, lvl);
            PlayCases(cases, selectedLevel, category, lvl);
        }

        private List<Crime> GetCases(int category, int level)
        {
            if (category == 1) return level == 1 ? PhysicalBasicCases : level == 2 ? PhysicalMediumCases : PhysicalHardCases;
            if (category == 2) return level == 1 ? DigitalBasicCases : level == 2 ? DigitalMediumCases : DigitalHardCases;
            return level == 1 ? PsychBasicCases : level == 2 ? PsychMediumCases : PsychHardCases;
        }

        // ─────────────────────────────────────────────────────────────
        // PLAY CASES
        // ─────────────────────────────────────────────────────────────
        private void PlayCases(List<Crime> cases, Level level, int category, int levelNum)
        {
            int casesCompleted = 0;

            foreach (Crime crime in cases)
            {
                _player.StartSession(level);
                bool quit = false;
                bool caseSolved = false;

                Console.Clear();
                Console.WriteLine("══════════════════════════════════════");
                Console.WriteLine($" CASE: {crime.CaseTitle}  [{crime.Difficulty}]");
                Console.WriteLine("══════════════════════════════════════");
                Console.WriteLine(crime.CaseStatement);
                Console.WriteLine();
                Console.WriteLine(" SUSPECTS:");
                for (int i = 0; i < crime.Suspects.Count; i++)
                    Console.WriteLine($"   {i + 1}. {crime.Suspects[i]}");
                Console.WriteLine();

                while (_player.HasAttemptsLeft() && !caseSolved && !quit)
                {
                    Console.WriteLine($" Attempts Left : {level.MaxAttempts - _player.SessionAttemptsUsed}");
                    Console.WriteLine($" Hints Left    : {level.MaxHints - _player.SessionHintsUsed}");
                    Console.WriteLine("──────────────────────────────────────");
                    Console.WriteLine(" 1. Accuse a Suspect");
                    Console.WriteLine(" 2. Use a Hint");
                    Console.WriteLine(" 3. Quit Case");
                    Console.Write("Choice: ");
                    int action = ValidationHelper.GetValidInt(1, 3);

                    if (action == 1)
                    {
                        // ── UPDATED SUSPECT INPUT BLOCK ──────────────────────────
                        // Player can now enter either the suspect's number (e.g. "2")
                        // or their name (e.g. "Gardener"). Invalid input loops back.
                        string chosen = null;
                        while (chosen == null)
                        {
                            Console.Write(" Enter suspect name or number: ");
                            string raw = Console.ReadLine();
                            chosen = ValidationHelper.ResolveSuspect(raw, crime.Suspects);
                            if (chosen == null)
                                Console.WriteLine($"[!] Invalid input. Enter a number (1-{crime.Suspects.Count}) or a suspect name.");
                        }
                        // ────────────────────────────────────────────────────────

                        bool correct = crime.SolveCase(chosen);

                        if (correct)
                        {
                            int earned = _player.CalculateCaseScore();
                            _player.CommitScore(earned);
                            caseSolved = true;
                            Console.WriteLine($"\n CORRECT! You solved the case!");
                            Console.WriteLine($"   Accused        : {chosen}");
                            Console.WriteLine($"   Score Earned   : {earned}");
                            Console.WriteLine($"   Total Score    : {_player.TotalScore}");
                            casesCompleted++;
                        }
                        else
                        {
                            _player.UseAttempt();
                            Console.WriteLine($"\n Wrong suspect ({chosen})! -{level.PenaltyPerWrongAttempt} points if solved.");
                            if (!_player.HasAttemptsLeft())
                                Console.WriteLine("\n All attempts used! Case FAILED. Score = 0.");
                        }
                    }
                    else if (action == 2)
                    {
                        if (_player.UseHint())
                        {
                            string hint = crime.GetHint(_player.SessionHintsUsed - 1);
                            Console.WriteLine($"\n Hint: {hint}");
                            if (level.PenaltyPerHint > 0)
                                Console.WriteLine($"   (-{level.PenaltyPerHint} points if solved)");
                        }
                        else
                        {
                            Console.WriteLine("\n[!] No hints remaining!");
                        }
                    }
                    else
                    {
                        _player.QuitCase();
                        quit = true;
                    }

                    if (!quit) Console.ReadKey();
                    Console.Clear();

                    if (!quit && !caseSolved)
                    {
                        Console.WriteLine($" CASE: {crime.CaseTitle}  [{crime.Difficulty}]");
                        Console.WriteLine(crime.CaseStatement);
                        Console.WriteLine();
                        Console.WriteLine(" SUSPECTS:");
                        for (int i = 0; i < crime.Suspects.Count; i++)
                            Console.WriteLine($"   {i + 1}. {crime.Suspects[i]}");
                        Console.WriteLine();
                    }
                }

                if (quit) break;

                Console.WriteLine(" Press any key for next case...");
                Console.ReadKey();
            }

            // ── All cases in this level completed ────────────────────
            if (casesCompleted == cases.Count)
            {
                UnlockNextLevel(category, levelNum);

                if (levelNum == 1 || levelNum == 2)
                {
                    string nextLevelName = levelNum == 1 ? "Medium" : "Hard";
                    Console.Clear();
                    Console.WriteLine("══════════════════════════════════════════════════");
                    Console.WriteLine($"   {CategoryName(category)} – {(levelNum == 1 ? "Basic" : "Medium")} Level Complete!");
                    Console.WriteLine($"  {nextLevelName} Level is now UNLOCKED for {CategoryName(category)}!");
                    Console.WriteLine("══════════════════════════════════════════════════");
                    Console.WriteLine($"  Total Score : {_player.TotalScore}");
                    Console.WriteLine();
                    Console.WriteLine($"  Would you like to play {nextLevelName} now?");
                    Console.WriteLine("  1. Yes, play the level");
                    Console.WriteLine("  2. No, return to Main Menu");
                    Console.WriteLine("══════════════════════════════════════════════════");
                    Console.Write("Choice: ");
                    int next = ValidationHelper.GetValidInt(1, 2);

                    if (next == 1)
                    {
                        int nextLevelNum = levelNum + 1;
                        Level nextLevel = nextLevelNum == 2 ? Level.Medium : Level.Hard;
                        List<Crime> nextCases = GetCases(category, nextLevelNum);
                        PlayCases(nextCases, nextLevel, category, nextLevelNum);
                    }
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine("══════════════════════════════════════════════════");
                    Console.WriteLine($"  {CategoryName(category)} – ALL LEVELS COMPLETE!");
                    Console.WriteLine($"  Total Score : {_player.TotalScore}");
                    Console.WriteLine("══════════════════════════════════════════════════");
                    Console.ReadKey();
                }

            }
        }

        // ─────────────────────────────────────────────────────────────
        // UNLOCK
        // ─────────────────────────────────────────────────────────────
        private void UnlockNextLevel(int category, int currentLevel)
        {
            if (category == 1)
            {
                if (currentLevel == 1) { _player.PhysicalBasicDone = true; _player.PhysicalMediumUnlocked = true; }
                else if (currentLevel == 2) { _player.PhysicalMediumDone = true; _player.PhysicalHardUnlocked = true; }
                else _player.PhysicalHardDone = true;
            }
            else if (category == 2)
            {
                if (currentLevel == 1) { _player.DigitalBasicDone = true; _player.DigitalMediumUnlocked = true; }
                else if (currentLevel == 2) { _player.DigitalMediumDone = true; _player.DigitalHardUnlocked = true; }
                else _player.DigitalHardDone = true;
            }
            else
            {
                if (currentLevel == 1) { _player.PsychBasicDone = true; _player.PsychMediumUnlocked = true; }
                else if (currentLevel == 2) { _player.PsychMediumDone = true; _player.PsychHardUnlocked = true; }
                else _player.PsychHardDone = true;
            }
            // Add this as the LAST line of UnlockNextLevel()
            DatabaseHelper.SaveProgress(_player);
        }

    }

    // ─────────────────────────────────────────────────────
    // PROGRAM ENTRY
    // ─────────────────────────────────────────────────────
    internal class Program
    {
        static void Main(string[] args)
        {
            UserManager userManager = new UserManager();
            Player loggedInPlayer = null;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("╔══════════════════════════════╗");
                Console.WriteLine("║         OBSCURA              ║");
                Console.WriteLine("║   A Crime Detection Game     ║");
                Console.WriteLine("╚══════════════════════════════╝");
                Console.WriteLine(" 1. Sign Up");
                Console.WriteLine(" 2. Login");
                Console.WriteLine(" 3. Exit");
                Console.Write("Choice: ");
                int choice = ValidationHelper.GetValidInt(1, 3);

                if (choice == 1)
                {
                    loggedInPlayer = userManager.SignUp();
                    Console.ReadKey();
                }
                else if (choice == 2)
                {
                    loggedInPlayer = userManager.Login();
                    if (loggedInPlayer != null)
                    {
                        GameManager game = new GameManager(loggedInPlayer);
                        game.ShowMainMenu();
                        loggedInPlayer = null;
                    }
                    else Console.ReadKey();
                }
                else
                {
                    Console.WriteLine("\nGoodbye! Thanks for playing Obscura.");
                    break;
                }
            }
        }
    }
}