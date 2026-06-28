CREATE DATABASE obscura;

CREATE TABLE Players (
    UserId       INT IDENTITY(1,1) PRIMARY KEY,
    Username     NVARCHAR(50)  NOT NULL,
    Email        NVARCHAR(100) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    TotalScore   INT DEFAULT 0
);

select*from players;

CREATE TABLE PlayerProgress (
    ProgressId             INT IDENTITY(1,1) PRIMARY KEY,
    UserId                 INT FOREIGN KEY REFERENCES Players(UserId),
    PhysicalBasicDone      BIT DEFAULT 0,
    PhysicalMediumUnlocked BIT DEFAULT 0,
    PhysicalMediumDone     BIT DEFAULT 0,
    PhysicalHardUnlocked   BIT DEFAULT 0,
    PhysicalHardDone       BIT DEFAULT 0,
    DigitalBasicDone       BIT DEFAULT 0,
    DigitalMediumUnlocked  BIT DEFAULT 0,
    DigitalMediumDone      BIT DEFAULT 0,
    DigitalHardUnlocked    BIT DEFAULT 0,
    DigitalHardDone        BIT DEFAULT 0,
    PsychBasicDone         BIT DEFAULT 0,
    PsychMediumUnlocked    BIT DEFAULT 0,
    PsychMediumDone        BIT DEFAULT 0,
    PsychHardUnlocked      BIT DEFAULT 0,
    PsychHardDone          BIT DEFAULT 0
);

select*from playerprogress;

-- ============================================================
-- 3. LEVELS
-- ============================================================
CREATE TABLE Levels (
    LevelId                 INT          PRIMARY KEY,
    LevelName               VARCHAR(20)  NOT NULL,
    MaxAttempts             INT          NOT NULL,
    MaxHints                INT          NOT NULL,
    PenaltyPerWrongAttempt  INT          NOT NULL,
    PenaltyPerHint          INT          NOT NULL
);
INSERT INTO Levels VALUES (1, 'Basic',  4, 3, 15,  0);
INSERT INTO Levels VALUES (2, 'Medium', 3, 3, 20,  5);
INSERT INTO Levels VALUES (3, 'Hard',   2, 2, 25, 10);

-- ============================================================
-- 4. CATEGORIES
-- ============================================================
CREATE TABLE Categories (
    CategoryID   INT         PRIMARY KEY,
    CategoryName VARCHAR(50) NOT NULL
);
INSERT INTO Categories VALUES (1, 'Physical');
INSERT INTO Categories VALUES (2, 'Digital');
INSERT INTO Categories VALUES (3, 'Psychological');


-- ============================================================
-- 5. CASES  (exact titles, difficulty, statements from code)
-- ============================================================
CREATE TABLE Cases (
    CaseID         INT           PRIMARY KEY,
    CaseTitle      VARCHAR(100)  NOT NULL,
    CategoryID     INT           NOT NULL REFERENCES Categories(CategoryID),
    LevelId        INT           NOT NULL REFERENCES Levels(LevelId),
    Difficulty     VARCHAR(20)   NOT NULL,
    CaseStatement  VARCHAR(500)  NOT NULL,
    CorrectSuspect VARCHAR(100)  NOT NULL
);

-- ── PHYSICAL (101-106) ──────────────────────────────────────
INSERT INTO Cases VALUES
(101, 'Jewelry Theft',  1, 1, 'Basic',
 'A necklace was stolen from a house. Three people visited that day.',
 'Gardener');

INSERT INTO Cases VALUES
(102, 'Park Vandalism', 1, 1, 'Basic',
 'Park benches were spray-painted overnight. CCTV captured three individuals nearby.',
 'Teenager');

INSERT INTO Cases VALUES
(103, 'Bank Robbery',   1, 2, 'Medium',
 'A bank was robbed at gunpoint. Three suspects were identified near the scene.',
 'Ex-Employee');

INSERT INTO Cases VALUES
(104, 'Street Assault', 1, 2, 'Medium',
 'A man was assaulted outside his apartment. Three people were seen in the area.',
 'Neighbor');

INSERT INTO Cases VALUES
(105, 'Hit and Run',    1, 3, 'Hard',
 'A pedestrian was hit by a speeding car that fled the scene. Three vehicle owners are suspects.',
 'Businessman');

INSERT INTO Cases VALUES
(106, 'Mansion Murder', 1, 3, 'Hard',
 'A millionaire was found dead in his locked study. Only three people had keys.',
 'Butler');

-- ── DIGITAL (201-206) ───────────────────────────────────────
INSERT INTO Cases VALUES
(201, 'Identity Theft',   2, 1, 'Basic',
 'A person''s identity was stolen to open fake bank accounts. Three people had access to their documents.',
 'Freelancer');

INSERT INTO Cases VALUES
(202, 'Fake News Spread', 2, 1, 'Basic',
 'A false news article went viral causing public panic. Three people are traced as origin suspects.',
 'Blogger');

INSERT INTO Cases VALUES
(203, 'Cyberbullying',    2, 2, 'Medium',
 'A student received anonymous threatening messages online. Three people had motive and access.',
 'Classmate');

INSERT INTO Cases VALUES
(204, 'Phishing Attack',  2, 2, 'Medium',
 'Employees received fake emails stealing their credentials. Three people had access to company email lists.',
 'IT Contractor');

INSERT INTO Cases VALUES
(205, 'Company Data Breach', 2, 3, 'Hard',
 'Sensitive company data was leaked online. Only a few employees had admin access.',
 'IT Intern');

INSERT INTO Cases VALUES
(206, 'Financial Fraud',  2, 3, 'Hard',
 'Millions were siphoned from company accounts via fake transactions. Three employees had financial system access.',
 'Accountant');

-- ── PSYCHOLOGICAL (301-306) ─────────────────────────────────
INSERT INTO Cases VALUES
(301, 'Workplace Harassment', 3, 1, 'Basic',
 'An employee filed a harassment complaint. Three colleagues are under investigation.',
 'Coworker');

INSERT INTO Cases VALUES
(302, 'Manipulation Case',    3, 1, 'Basic',
 'A teenager was manipulated into stealing from their parents. Three people influenced them regularly.',
 'Friend');

INSERT INTO Cases VALUES
(303, 'False Confession',     3, 2, 'Medium',
 'An innocent person confessed to a crime they didn''t commit. Someone psychologically forced them.',
 'Detective');

INSERT INTO Cases VALUES
(304, 'Contradiction Chain',  3, 2, 'Medium',
 'A series of false statements were planted to frame an innocent man. Three people gave contradicting testimonies.',
 'Business Partner');

INSERT INTO Cases VALUES
(305, 'Blackmail Mystery',    3, 3, 'Hard',
 'A businessman was secretly blackmailed. Only close colleagues knew his secrets.',
 'Business Partner');

INSERT INTO Cases VALUES
(306, 'False Accusation',     3, 3, 'Hard',
 'A professor was falsely accused of misconduct. The accusation was planted by someone close.',
 'Ex-Partner');

-- ============================================================
-- 6. SUSPECTS  (exact names and order from code)
-- ============================================================
CREATE TABLE Suspects (
    SuspectID   INT          PRIMARY KEY IDENTITY(1,1),
    CaseID      INT          NOT NULL REFERENCES Cases(CaseID),
    SuspectName VARCHAR(100) NOT NULL,
    IsGuilty    BIT          NOT NULL DEFAULT 0
);

-- 101 Jewelry Theft
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (101, 'Maid',          0);
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (101, 'Gardener',      1);
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (101, 'Electrician',   0);
-- 102 Park Vandalism
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (102, 'Security Guard',0);
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (102, 'Teenager',      1);
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (102, 'Street Vendor', 0);
-- 103 Bank Robbery
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (103, 'Customer',      0);
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (103, 'Ex-Employee',   1);
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (103, 'Delivery Man',  0);
-- 104 Street Assault
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (104, 'Neighbor',      1);
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (104, 'Passerby',      0);
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (104, 'Shopkeeper',    0);
-- 105 Hit and Run
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (105, 'Taxi Driver',      0);
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (105, 'Businessman',      1);
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (105, 'College Student',  0);
-- 106 Mansion Murder
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (106, 'Butler', 1);
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (106, 'Niece',  0);
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (106, 'Chef',   0);
-- 201 Identity Theft
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (201, 'Freelancer', 1);
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (201, 'Bank Clerk', 0);
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (201, 'Relative',   0);
-- 202 Fake News Spread
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (202, 'Journalist', 0);
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (202, 'Blogger',    1);
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (202, 'Student',    0);
-- 203 Cyberbullying
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (203, 'Classmate',       1);
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (203, 'Online Stranger', 0);
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (203, 'Ex-Friend',       0);
-- 204 Phishing Attack
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (204, 'HR Manager',    0);
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (204, 'IT Contractor', 1);
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (204, 'Intern',        0);
-- 205 Company Data Breach
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (205, 'Receptionist', 0);
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (205, 'IT Intern',    1);
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (205, 'Accountant',   0);
-- 206 Financial Fraud
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (206, 'CEO',        0);
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (206, 'Accountant', 1);
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (206, 'Auditor',    0);
-- 301 Workplace Harassment
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (301, 'Manager',        0);
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (301, 'Coworker',       1);
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (301, 'Security Guard', 0);
-- 302 Manipulation Case
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (302, 'Friend',         1);
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (302, 'Online Contact', 0);
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (302, 'Cousin',         0);
-- 303 False Confession
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (303, 'Detective', 1);
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (303, 'Lawyer',    0);
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (303, 'Witness',   0);
-- 304 Contradiction Chain
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (304, 'Business Partner', 1);
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (304, 'Secretary',        0);
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (304, 'Rival',            0);
-- 305 Blackmail Mystery
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (305, 'Assistant',        0);
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (305, 'Business Partner', 1);
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (305, 'Driver',           0);
-- 306 False Accusation
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (306, 'Student',    0);
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (306, 'Ex-Partner', 1);
INSERT INTO Suspects (CaseID, SuspectName, IsGuilty) VALUES (306, 'Colleague',  0);


-- ============================================================
-- 7. HINTS  (exact text and exact order from code, 0-based index)
-- ============================================================
CREATE TABLE Hints (
    HintID    INT          PRIMARY KEY IDENTITY(1,1),
    CaseID    INT          NOT NULL REFERENCES Cases(CaseID),
    HintIndex INT          NOT NULL,
    HintText  VARCHAR(300) NOT NULL
);

-- 101 Jewelry Theft (3 hints)
INSERT INTO Hints (CaseID, HintIndex, HintText) VALUES (101, 0, 'The suspect had muddy shoes.');
INSERT INTO Hints (CaseID, HintIndex, HintText) VALUES (101, 1, 'The suspect works outside.');
INSERT INTO Hints (CaseID, HintIndex, HintText) VALUES (101, 2, 'He was seen near the window.');
-- 102 Park Vandalism (3 hints)
INSERT INTO Hints (CaseID, HintIndex, HintText) VALUES (102, 0, 'The suspect had paint stains on their jacket.');
INSERT INTO Hints (CaseID, HintIndex, HintText) VALUES (102, 1, 'The suspect was seen near the park at midnight.');
INSERT INTO Hints (CaseID, HintIndex, HintText) VALUES (102, 2, 'The suspect had a backpack with art supplies.');
-- 103 Bank Robbery (3 hints)
INSERT INTO Hints (CaseID, HintIndex, HintText) VALUES (103, 0, 'The suspect knew the vault code.');
INSERT INTO Hints (CaseID, HintIndex, HintText) VALUES (103, 1, 'The suspect had a grudge against the bank.');
INSERT INTO Hints (CaseID, HintIndex, HintText) VALUES (103, 2, 'Security footage shows a familiar face.');
-- 104 Street Assault (3 hints)
INSERT INTO Hints (CaseID, HintIndex, HintText) VALUES (104, 0, 'The suspect had a recent argument with the victim.');
INSERT INTO Hints (CaseID, HintIndex, HintText) VALUES (104, 1, 'A witness heard shouting from the suspect''s floor.');
INSERT INTO Hints (CaseID, HintIndex, HintText) VALUES (104, 2, 'The suspect''s alibi doesn''t match CCTV timings.');
-- 105 Hit and Run (2 hints — Hard level)
INSERT INTO Hints (CaseID, HintIndex, HintText) VALUES (105, 0, 'The suspect''s car has a dent on the front bumper.');
INSERT INTO Hints (CaseID, HintIndex, HintText) VALUES (105, 1, 'The suspect was seen speeding on traffic cam.');
-- 106 Mansion Murder (2 hints — Hard level)
INSERT INTO Hints (CaseID, HintIndex, HintText) VALUES (106, 0, 'The suspect served the victim his last drink.');
INSERT INTO Hints (CaseID, HintIndex, HintText) VALUES (106, 1, 'Traces of poison were found in the tea set.');
-- 201 Identity Theft (3 hints)
INSERT INTO Hints (CaseID, HintIndex, HintText) VALUES (201, 0, 'The suspect recently asked for personal ID documents.');
INSERT INTO Hints (CaseID, HintIndex, HintText) VALUES (201, 1, 'The suspect has knowledge of document forgery.');
INSERT INTO Hints (CaseID, HintIndex, HintText) VALUES (201, 2, 'The suspect had financial troubles recently.');
-- 202 Fake News Spread (3 hints)
INSERT INTO Hints (CaseID, HintIndex, HintText) VALUES (202, 0, 'The suspect runs an anonymous online account.');
INSERT INTO Hints (CaseID, HintIndex, HintText) VALUES (202, 1, 'The IP traces to a home network registered to the suspect.');
INSERT INTO Hints (CaseID, HintIndex, HintText) VALUES (202, 2, 'The suspect had previously spread misleading content.');
-- 203 Cyberbullying (3 hints)
INSERT INTO Hints (CaseID, HintIndex, HintText) VALUES (203, 0, 'The suspect used a fake account created recently.');
INSERT INTO Hints (CaseID, HintIndex, HintText) VALUES (203, 1, 'The suspect had a public fight with the victim last week.');
INSERT INTO Hints (CaseID, HintIndex, HintText) VALUES (203, 2, 'Device metadata matches the suspect''s phone model.');
-- 204 Phishing Attack (3 hints)
INSERT INTO Hints (CaseID, HintIndex, HintText) VALUES (204, 0, 'The suspect had access to employee email lists.');
INSERT INTO Hints (CaseID, HintIndex, HintText) VALUES (204, 1, 'The phishing domain was registered a week before the attack.');
INSERT INTO Hints (CaseID, HintIndex, HintText) VALUES (204, 2, 'The suspect was seen accessing server logs after hours.');
-- 205 Company Data Breach (2 hints — Hard level)
INSERT INTO Hints (CaseID, HintIndex, HintText) VALUES (205, 0, 'The suspect had admin-level server access.');
INSERT INTO Hints (CaseID, HintIndex, HintText) VALUES (205, 1, 'Login logs show access at 2 AM from the suspect''s credentials.');
-- 206 Financial Fraud (2 hints — Hard level)
INSERT INTO Hints (CaseID, HintIndex, HintText) VALUES (206, 0, 'The suspect modified transaction records last Tuesday.');
INSERT INTO Hints (CaseID, HintIndex, HintText) VALUES (206, 1, 'A hidden offshore account traces back to the suspect.');
-- 301 Workplace Harassment (3 hints)
INSERT INTO Hints (CaseID, HintIndex, HintText) VALUES (301, 0, 'The suspect was reported by two other employees before.');
INSERT INTO Hints (CaseID, HintIndex, HintText) VALUES (301, 1, 'Emails show threatening language from the suspect.');
INSERT INTO Hints (CaseID, HintIndex, HintText) VALUES (301, 2, 'The suspect followed the victim after work hours.');
-- 302 Manipulation Case (3 hints)
INSERT INTO Hints (CaseID, HintIndex, HintText) VALUES (302, 0, 'The suspect pressured the victim regularly.');
INSERT INTO Hints (CaseID, HintIndex, HintText) VALUES (302, 1, 'Messages show the suspect planned this for weeks.');
INSERT INTO Hints (CaseID, HintIndex, HintText) VALUES (302, 2, 'The suspect benefited financially from the victim.');
-- 303 False Confession (3 hints)
INSERT INTO Hints (CaseID, HintIndex, HintText) VALUES (303, 0, 'The suspect had access to the victim during questioning.');
INSERT INTO Hints (CaseID, HintIndex, HintText) VALUES (303, 1, 'The confession was made after 12 hours of isolated interrogation.');
INSERT INTO Hints (CaseID, HintIndex, HintText) VALUES (303, 2, 'The suspect was known for using aggressive techniques.');
-- 304 Contradiction Chain (3 hints)
INSERT INTO Hints (CaseID, HintIndex, HintText) VALUES (304, 0, 'One suspect''s alibi changed three times.');
INSERT INTO Hints (CaseID, HintIndex, HintText) VALUES (304, 1, 'The suspect had most to gain from the victim''s downfall.');
INSERT INTO Hints (CaseID, HintIndex, HintText) VALUES (304, 2, 'Financial records show suspicious transfers to the suspect.');
-- 305 Blackmail Mystery (2 hints — Hard level)
INSERT INTO Hints (CaseID, HintIndex, HintText) VALUES (305, 0, 'The suspect had access to the victim''s financial records.');
INSERT INTO Hints (CaseID, HintIndex, HintText) VALUES (305, 1, 'The suspect was present during private meetings.');
-- 306 False Accusation (2 hints — Hard level)
INSERT INTO Hints (CaseID, HintIndex, HintText) VALUES (306, 0, 'The suspect had a bitter personal history with the victim.');
INSERT INTO Hints (CaseID, HintIndex, HintText) VALUES (306, 1, 'Digital evidence was found planted on the suspect''s device.');


-- ============================================================
-- 8. PHYSICAL_CASE_DETAILS  (exact values from PhysicalCrime subclass)
-- ============================================================
CREATE TABLE PhysicalCaseDetails (
    CaseID        INT          PRIMARY KEY REFERENCES Cases(CaseID),
    WeaponUsed    VARCHAR(100),
    CrimeLocation VARCHAR(100),
    TimeOfCrime   VARCHAR(50)
);
INSERT INTO PhysicalCaseDetails VALUES (101, 'None',       'Living Room',     '3 PM');
INSERT INTO PhysicalCaseDetails VALUES (102, 'Spray Paint','City Park',       '11 PM');
INSERT INTO PhysicalCaseDetails VALUES (103, 'Pistol',     'Downtown Bank',   '10 AM');
INSERT INTO PhysicalCaseDetails VALUES (104, 'Metal Rod',  'Apartment Alley', '9 PM');
INSERT INTO PhysicalCaseDetails VALUES (105, 'Car',        'Main Boulevard',  '1 AM');
INSERT INTO PhysicalCaseDetails VALUES (106, 'Poison',     'Mansion Study',   'Midnight');


-- ============================================================
-- 9. DIGITAL_CASE_DETAILS  (exact values from DigitalCrime subclass)
-- ============================================================
CREATE TABLE DigitalCaseDetails (
    CaseID         INT          PRIMARY KEY REFERENCES Cases(CaseID),
    IPAddress      VARCHAR(50),
    DeviceInvolved VARCHAR(100),
    Platform       VARCHAR(100)
);
INSERT INTO DigitalCaseDetails VALUES (201, '10.0.0.5',    'Personal Laptop', 'Online Banking');
INSERT INTO DigitalCaseDetails VALUES (202, '192.168.0.22','Tablet',          'Social Media');
INSERT INTO DigitalCaseDetails VALUES (203, '172.16.0.8',  'Smartphone',      'Instagram');
INSERT INTO DigitalCaseDetails VALUES (204, '203.0.113.5', 'Office PC',       'Email Server');
INSERT INTO DigitalCaseDetails VALUES (205, '192.168.1.10','Office Laptop',   'Company Server');
INSERT INTO DigitalCaseDetails VALUES (206, '10.10.10.1',  'Work Laptop',     'ERP System');


-- ============================================================
-- 10. PSYCHOLOGICAL_CASE_DETAILS  (exact values from PsychologicalCrime subclass)
-- ============================================================
CREATE TABLE PsychologicalCaseDetails (
    CaseID             INT          PRIMARY KEY REFERENCES Cases(CaseID),
    Motive             VARCHAR(100),
    ManipulationTactic VARCHAR(100),
    VictimProfile      VARCHAR(100)
);
INSERT INTO PsychologicalCaseDetails VALUES (301, 'Power',    'Intimidation',    'Junior Employee');
INSERT INTO PsychologicalCaseDetails VALUES (302, 'Greed',    'Emotional Abuse', 'Teenager');
INSERT INTO PsychologicalCaseDetails VALUES (303, 'Cover-up', 'Coercion',        'Young Suspect');
INSERT INTO PsychologicalCaseDetails VALUES (304, 'Jealousy', 'Gaslighting',     'Businessman');
INSERT INTO PsychologicalCaseDetails VALUES (305, 'Money',    'Fear',            'Businessman');
INSERT INTO PsychologicalCaseDetails VALUES (306, 'Revenge',  'Fabrication',     'Professor');


----------------------------------------------------------------------------------------------------------------------------------------------------------------

SELECT * FROM Players;
SELECT * FROM PlayerProgress;
SELECT * FROM Levels;
SELECT * FROM Categories;
SELECT * FROM Cases;
SELECT * FROM Suspects;
SELECT * FROM Hints;
SELECT * FROM PhysicalCaseDetails;
SELECT * FROM DigitalCaseDetails;
SELECT * FROM PsychologicalCaseDetails;

-------------------------------------------
-------------------------------------------
--BASIC CONCEPTS
-------------------------------------------
-------------------------------------------

----------------------------------
--JOINS
----------------------------------

--Show Cases With Category Names
SELECT c.CaseTitle, cat.CategoryName
FROM Cases c
INNER JOIN Categories cat
ON c.CategoryID = cat.CategoryID;

--Show Cases With Levels
SELECT c.CaseTitle, l.LevelName
FROM Cases c
INNER JOIN Levels l
ON c.LevelId = l.LevelId;

--Show Cases, Category, and Level
SELECT c.CaseTitle, cat.CategoryName, l.LevelName
FROM Cases c
INNER JOIN Categories cat
ON c.CategoryID = cat.CategoryID
INNER JOIN Levels l
ON c.LevelId = l.LevelId;

--Show Suspects For Each Case and determine the correct one
SELECT c.CaseTitle, s.SuspectName, s.IsGuilty
FROM Cases c
INNER JOIN Suspects s
ON c.CaseID = s.CaseID;

--Show Hints For Every Case
SELECT c.CaseTitle, h.HintText
FROM Cases c
INNER JOIN Hints h
ON c.CaseID = h.CaseID;

--Show Physical Crime Details
SELECT c.CaseTitle, p.WeaponUsed, p.CrimeLocation, p.TimeOfCrime
FROM Cases c
INNER JOIN PhysicalCaseDetails p
ON c.CaseID = p.CaseID;

--Show Digital Crime Details
SELECT c.CaseTitle, d.IPAddress, d.DeviceInvolved,d.Platform
FROM Cases c
INNER JOIN DigitalCaseDetails d
ON c.CaseID = d.CaseID;

--Show Psychological Crime Details
SELECT c.CaseTitle, p.Motive, p.ManipulationTactic, p.VictimProfile
FROM Cases c
INNER JOIN PsychologicalCaseDetails p
ON c.CaseID = p.CaseID;

--Show Players With Their Progress
SELECT p.UserID, p.UserName, pp.PhysicalBasicDone, pp.DigitalBasicDone, pp.PsychBasicDone
FROM Players p
INNER JOIN PlayerProgress pp
ON p.UserID = pp.UserID;

--Show Case, Suspect, and Hint Together (3-table JOIN)
SELECT c.CaseTitle, s.SuspectName, h.HintText
FROM Cases c
INNER JOIN Suspects s
ON c.CaseID = s.CaseID
INNER JOIN Hints h
ON c.CaseID = h.CaseID;

--Shows all cases, even if someday a case has no hints (Left Join)
SELECT c.CaseTitle, h.HintText
FROM Cases c
LEFT JOIN Hints h
ON c.CaseID = h.CaseID;

--Show all Suspects even if they don't belong to any case (RIGHT JOIN)
SELECT c.CaseTitle, s.SuspectName
FROM Cases c
RIGHT JOIN Suspects s
ON c.CaseID = s.CaseID;

-----------------------------------------------
--AGGREGATE FUNCTIONS
-----------------------------------------------

--Simple Aggregate Functions

--Count Total Players
SELECT COUNT(*) AS TotalPlayers
FROM Players;

--Count Total Cases
SELECT COUNT(*) AS TotalCases
FROM Cases;

--Average Player Score
SELECT AVG(TotalScore) AS AverageScore
FROM Players;

--Highest Player Score
SELECT MAX(TotalScore) AS HighestScore
FROM Players;

--Lowest Player Score
SELECT MIN(TotalScore) AS LowestScore
FROM Players;

--Total Score Of All Players
SELECT SUM(TotalScore) AS TotalGameScore
FROM Players;

-------------------------------------
--SUBQUERIES
-------------------------------------

--Find Cases That Have More Than 2 Hints
SELECT CaseTitle
FROM Cases
WHERE CaseID IN
(SELECT CaseID
    FROM Hints
    GROUP BY CaseID
    HAVING COUNT(*) > 2
);

--Find Cases Belonging To Physical Category
SELECT CaseTitle
FROM Cases
WHERE CategoryID =
(
    SELECT CategoryID
    FROM Categories
    WHERE CategoryName = 'Physical'
);

--Find Cases That Have A Guilty Suspect
SELECT CaseTitle
FROM Cases c
WHERE EXISTS
(
    SELECT *
    FROM Suspects s
    WHERE s.CaseID = c.CaseID
    AND s.IsGuilty = 1
);

--Find the number of suspects for every case
SELECT CaseTitle,
(
    SELECT COUNT(*)
    FROM Suspects s
    WHERE s.CaseID = c.CaseID
) AS TotalSuspects
FROM Cases c;

-------------------------------------
--AGGREGATE FUNCTIONS AND JOINS
-------------------------------------

--Count suspects in each case
SELECT c.CaseTitle, COUNT(s.SuspectID) AS TotalSuspects
FROM Cases c
INNER JOIN Suspects s
ON c.CaseID = s.CaseID
GROUP BY c.CaseTitle;

--Count hints in each case.
SELECT c.CaseTitle, COUNT(h.HintID) AS TotalHints
FROM Cases c 
INNER JOIN Hints h 
ON c.CaseID = h.CaseID
GROUP BY CaseTitle;

--Count Cases Per Category
SELECT cat.CategoryName, COUNT(c.CaseID) AS TotalCases
FROM Categories cat
INNER JOIN Cases c
ON cat.CategoryID = c.CategoryID
GROUP BY cat.CategoryName;

--Category Having Maximum Cases
SELECT TOP 1 cat.CategoryName, COUNT(c.CaseID) AS TotalCases
FROM Categories cat
INNER JOIN Cases c
ON cat.CategoryID = c.CategoryID
GROUP BY cat.CategoryName
ORDER BY COUNT(c.CaseID) DESC;

--Number of Guilty Suspects
SELECT COUNT(*) AS GuiltySuspects
FROM Suspects
WHERE IsGuilty = 1;

--Categories Having More Than 5 Cases
SELECT cat.CategoryName, COUNT(c.CaseID) AS TotalCases
FROM Categories cat
INNER JOIN Cases c
ON cat.CategoryID = c.CategoryID
GROUP BY cat.CategoryName
HAVING COUNT(c.CaseID) > 5;

---------------------------------------
--AGGREGATE FUNCTIONS AND SUBQUERIES
---------------------------------------

--Average Number of Hints Per Case
SELECT AVG(HintCount) AS AverageHints
FROM
(SELECT COUNT(*) AS HintCount
FROM Hints
GROUP BY CaseID) AS HintData;

--Player whose score is greater than the average score
SELECT Username, TotalScore
FROM Players
WHERE TotalScore >
(
    SELECT AVG(TotalScore)
    FROM Players
);

-------------------------------------
--SET OPERATIONS
-------------------------------------

--Combine Physical and Digital case titles (UNION)
SELECT CaseTitle
FROM Cases
WHERE CategoryID = 1
UNION
SELECT CaseTitle
FROM Cases
WHERE CategoryID = 2;

--Find suspects who are also listed as correct suspects (INTERSECT)
SELECT SuspectName
FROM Suspects
INTERSECT
SELECT CorrectSuspect
FROM Cases;

--Find suspects that never appear as a correct suspect (EXCEPT)
SELECT SuspectName
FROM Suspects
EXCEPT
SELECT CorrectSuspect
FROM Cases;

-------------------------------------
--IMP QuUERIES FOR GAME RECORD
-------------------------------------

--Player Ranking Query
SELECT Username, TotalScore
FROM Players
ORDER BY TotalScore DESC;

--Highest Scoring Player
SELECT TOP 1 Username, TotalScore
FROM Players
ORDER BY TotalScore DESC;

--Players Above Average Score (Aggregate + Subquery)
SELECT Username, TotalScore
FROM Players
WHERE TotalScore >
(
    SELECT AVG(TotalScore)
    FROM Players
);

--Case Statistics Dashboard Query
SELECT
    COUNT(*) AS TotalCases,
    MIN(CaseID) AS LowestCaseID,
    MAX(CaseID) AS HighestCaseID
FROM Cases;

-----------------------------------------------------
-----------------------------------------------------
--ADVANCED CONCEPTS
-----------------------------------------------------
-----------------------------------------------------

-----------------------------------------------------
--ViIEWS
-----------------------------------------------------
----------------------------------------------------
--SIMPLE VIEWS
----------------------------------------------------

--All Cases
CREATE VIEW vw_AllCases
AS
SELECT CaseID, CaseTitle, Difficulty
FROM Cases;

SELECT *FROM vw_AllCases;

--All Players
CREATE VIEW vw_AllPlayers
AS
SELECT UserID, Username, Email, TotalScore
FROM Players;

SELECT * FROM vw_AllPlayers;

------------------------------------------------
--VIEWS AND JOINS
------------------------------------------------

--Complete Case Information
CREATE VIEW vw_CaseDetails
AS
SELECT c.CaseID, c.CaseTitle, cat.CategoryName, l.LevelName, c.Difficulty
FROM Cases c
INNER JOIN Categories cat
ON c.CategoryID = cat.CategoryID
INNER JOIN Levels l
ON c.LevelId = l.LevelId;


SELECT * FROM vw_CaseDetails;

--Guilty Suspects
CREATE VIEW vw_GuiltySuspects
AS
SELECT c.CaseTitle, s.SuspectName
FROM Cases c
INNER JOIN Suspects s
ON c.CaseID = s.CaseID
WHERE s.IsGuilty = 1;

SELECT * FROM vw_GuiltySuspects;

--Player Progress Summary
CREATE VIEW vw_PlayerProgress
AS
SELECT p.UserID, p.Username, p.TotalScore, pp.PhysicalBasicDone, pp.DigitalBasicDone, pp.PsychBasicDone
FROM Players p
INNER JOIN PlayerProgress pp
ON p.UserID = pp.UserID;

SELECT * FROM vw_PlayerProgress;

---------------------------------------------------
--VIEWS AND JOINS + AGGREGATE FUNCTIONS
---------------------------------------------------

--Case Statistics
CREATE VIEW vw_CaseStats
AS
SELECT c.CaseTitle, COUNT(s.SuspectID) AS TotalSuspects
FROM Cases c
INNER JOIN Suspects s
ON c.CaseID = s.CaseID
GROUP BY c.CaseTitle;

SELECT * FROM vw_CaseStats;

--------------------------------------------------
--VIEWS AND SUBQURIES
--------------------------------------------------

--Cases Belonging to the Physical Category
CREATE VIEW vw_PhysicalCategoryCases
AS
SELECT CaseID, CaseTitle, Difficulty
FROM Cases
WHERE CategoryID =
(
    SELECT CategoryID
    FROM Categories
    WHERE CategoryName = 'Physical'
);

SELECT * FROM vw_PhysicalCategoryCases;

--Cases Belonging to Hard Level
CREATE VIEW vw_HardLevelCases
AS
SELECT CaseID, CaseTitle
FROM Cases
WHERE LevelId =
(
    SELECT LevelId
    FROM Levels
    WHERE LevelName = 'Hard'
);

SELECT *
FROM vw_HardLevelCases;

--------------------------------------------
--VIEWS AND SUBQURIES + AGGREGATE FUNCTIONS
--------------------------------------------

--Cases Having More Than 2 Hints
CREATE VIEW vw_CasesWithMoreHints
AS
SELECT CaseID, CaseTitle
FROM Cases
WHERE CaseID IN
(
    SELECT CaseID
    FROM Hints
    GROUP BY CaseID
    HAVING COUNT(*) > 2
);

SELECT * FROM vw_CasesWithMoreHints;

---------------------------------------
--FUNCTIONS
---------------------------------------

--Total Cases (SCALAR FUNCTION)
CREATE FUNCTION fn_TotalCases()
RETURNS INT
AS
BEGIN
    DECLARE @Total INT;
    SELECT @Total = COUNT(*)
    FROM Cases;
    RETURN @Total;
END;

SELECT dbo.fn_TotalCases();

--Count Cases in a Category
CREATE FUNCTION fn_CountCases
(
    @CategoryID INT
)
RETURNS INT
AS
BEGIN
    DECLARE @TotalCases INT;
    SELECT @TotalCases = COUNT(*)
    FROM Cases
    WHERE CategoryID = @CategoryID;
    RETURN @TotalCases;
END;

SELECT dbo.fn_CountCases(1) AS PhysicalCases;

--Count Hints for a Case
CREATE FUNCTION fn_TotalHints
(
    @CaseID INT
)
RETURNS INT
AS
BEGIN
    DECLARE @HintCount INT;
    SELECT @HintCount = COUNT(*)
    FROM Hints
    WHERE CaseID = @CaseID;
    RETURN @HintCount;
END;

SELECT dbo.fn_TotalHints(101) AS TotalHints;

--Get Total Suspects In a Case
CREATE FUNCTION fn_TotalSuspects
(
    @CaseID INT
)
RETURNS INT
AS
BEGIN
    DECLARE @SuspectCount INT;
    SELECT @SuspectCount = COUNT(*)
    FROM Suspects
    WHERE CaseID = @CaseID;
    RETURN @SuspectCount;
END;

SELECT dbo.fn_TotalSuspects(101);

--Case Hints (TABLE VALUED)
CREATE FUNCTION fn_GetCaseHints
(
    @CaseID INT
)
RETURNS TABLE
AS
RETURN
(
    SELECT HintText
    FROM Hints
    WHERE CaseID = @CaseID
);

SELECT * FROM dbo.fn_GetCaseHints(101);

--Highest Score
CREATE FUNCTION fn_HighestScore()
RETURNS INT
AS
BEGIN
    DECLARE @MaxScore INT;
    SELECT @MaxScore = MAX(TotalScore)
    FROM Players;
    RETURN @MaxScore;
END;

SELECT dbo.fn_HighestScore() AS HighestScore;

--------------------------------------------
--STORED PROCEDURES
--------------------------------------------

--Show all Cases
CREATE PROCEDURE sp_ShowAllCases
AS
BEGIN
    SELECT *
    FROM Cases;
END;

EXEC sp_ShowAllCases;

--Display Case Details
CREATE PROCEDURE sp_GetCaseDetails
    @CaseID INT
AS
BEGIN
    SELECT *
    FROM Cases
    WHERE CaseID = @CaseID;
END;

EXEC sp_GetCaseDetails 101;

--Display Suspects of a Case
CREATE PROCEDURE sp_GetSuspects
    @CaseID INT
AS
BEGIN
    SELECT SuspectName, IsGuilty
    FROM Suspects
    WHERE CaseID = @CaseID;
END;

EXEC sp_GetSuspects 101;

--Register New Player
CREATE PROCEDURE sp_RegisterPlayer
(
    @Username NVARCHAR(50),
    @Email NVARCHAR(100),
    @PasswordHash NVARCHAR(255)
)
AS
BEGIN
    INSERT INTO Players
    (
        Username,
        Email,
        PasswordHash
    )
    VALUES
    (
        @Username,
        @Email,
        @PasswordHash
    );
END;

EXEC sp_RegisterPlayer
'Mahnoor',
'mahnoor@gmail.com',
'12345';

--Show Cases By Category
CREATE PROCEDURE sp_CasesByCategory
(
    @CategoryID INT
)
AS
BEGIN
    SELECT CaseTitle,
           Difficulty
    FROM Cases
    WHERE CategoryID = @CategoryID;
END;

EXEC sp_CasesByCategory 1;

--Case Category Counter
CREATE PROCEDURE sp_CategoryCaseCount
(
    @CategoryID INT,
    @TotalCases INT OUTPUT
)
AS
BEGIN
    SELECT @TotalCases = COUNT(*)
    FROM Cases c
    INNER JOIN Categories cat
    ON c.CategoryID = cat.CategoryID
    WHERE cat.CategoryID = @CategoryID;
END;

DECLARE @Count INT;

EXEC sp_CategoryCaseCount
     @CategoryID = 1,
     @TotalCases = @Count OUTPUT;

SELECT @Count AS PhysicalCases;

---------------------------------------------
--INDEXES
---------------------------------------------

--Search Cases By Category
CREATE INDEX IX_Cases_Category
ON Cases(CategoryID);

SELECT * FROM Cases
WHERE CategoryID = 1;

--Search Suspects By Case
CREATE INDEX IX_Suspects_CaseID
ON Suspects(CaseID);

SELECT * FROM Suspects
WHERE CaseID = 101;

--Player Email
CREATE UNIQUE INDEX IX_Player_Email
ON Players(Email);

SELECT * FROM Players
WHERE Email = 'zainab@gmail.com';

--------------------------------------------------
--TRIGGERS
--------------------------------------------------

--Notify When a New Player Is Added
CREATE TRIGGER trg_PlayerInsert
ON Players
AFTER INSERT
AS
BEGIN
    PRINT 'New Player Added Successfully';
END;

INSERT INTO Players
(
    Username,
    Email,
    PasswordHash
)
VALUES
(
    'Ali',
    'ali@gmail.com',
    '12345'
);

--Automatically Create Player Progress
CREATE TRIGGER trg_CreateProgress
ON Players
AFTER INSERT
AS
BEGIN

    INSERT INTO PlayerProgress(UserID)
    SELECT UserID
    FROM inserted;

END;

INSERT INTO Players
(
    Username,
    Email,
    PasswordHash
)
VALUES
(
    'Sara',
    'sara@gmail.com',
    '12345'
);

SELECT * FROM PlayerProgress;

--Prevent Negative Scores
CREATE TRIGGER trg_NoNegativeScore
ON Players
AFTER UPDATE
AS
BEGIN

    IF EXISTS
    (
        SELECT *
        FROM inserted
        WHERE TotalScore < 0
    )
    BEGIN
        RAISERROR ('Score cannot be negative.',16,1);
        ROLLBACK TRANSACTION;
    END

END;

UPDATE Players
SET TotalScore = 500
WHERE UserID = 2;