/* ============================================================
   FlagForge - Database schema + seed
   SQL Server (LocalDB). Run this in SSMS or VS SQL Server Object Explorer
   against a new database named "FlagForge".
   Rebuild from scratch:  drops tables in FK order, recreates, seeds.
   ============================================================ */

/* ---- Drop in dependency order (safe re-run) ---- */
IF OBJECT_ID('dbo.WriteUps','U')    IS NOT NULL DROP TABLE dbo.WriteUps;
IF OBJECT_ID('dbo.Submissions','U') IS NOT NULL DROP TABLE dbo.Submissions;
IF OBJECT_ID('dbo.Hints','U')       IS NOT NULL DROP TABLE dbo.Hints;
IF OBJECT_ID('dbo.Challenges','U')  IS NOT NULL DROP TABLE dbo.Challenges;
IF OBJECT_ID('dbo.Categories','U')  IS NOT NULL DROP TABLE dbo.Categories;
IF OBJECT_ID('dbo.Users','U')       IS NOT NULL DROP TABLE dbo.Users;
GO

/* ---- Users ---- */
CREATE TABLE dbo.Users (
    UserId        INT IDENTITY(1,1) PRIMARY KEY,
    Username      NVARCHAR(50)  NOT NULL UNIQUE,
    Email         NVARCHAR(256) NOT NULL UNIQUE,
    PasswordHash  NVARCHAR(256) NOT NULL,   -- PBKDF2 hash (Base64)
    PasswordSalt  NVARCHAR(256) NOT NULL,   -- per-user salt (Base64)
    Role          NVARCHAR(20)  NOT NULL DEFAULT('Member'),  -- 'Member' | 'Admin'
    DisplayName   NVARCHAR(80)  NULL,
    Bio           NVARCHAR(500) NULL,
    Theme         NVARCHAR(20)  NOT NULL DEFAULT('light'),   -- 'light' | 'dark' | 'terminal'
    CreatedAt     DATETIME      NOT NULL DEFAULT(GETDATE())
);
GO

/* ---- Categories ---- */
CREATE TABLE dbo.Categories (
    CategoryId  INT IDENTITY(1,1) PRIMARY KEY,
    Name        NVARCHAR(60) NOT NULL UNIQUE,
    Slug        NVARCHAR(60) NOT NULL UNIQUE
);
GO

/* ---- Challenges ---- */
CREATE TABLE dbo.Challenges (
    ChallengeId      INT IDENTITY(1,1) PRIMARY KEY,
    Title            NVARCHAR(120)  NOT NULL,
    Description      NVARCHAR(MAX)  NOT NULL,
    CategoryId       INT            NOT NULL FOREIGN KEY REFERENCES dbo.Categories(CategoryId),
    Difficulty       NVARCHAR(20)   NOT NULL,   -- 'Easy'|'Medium'|'Hard'|'Insane'
    BasePoints       INT            NOT NULL,
    FlagHash         NVARCHAR(256)  NOT NULL,   -- hashed flag (never store plaintext)
    FlagSalt         NVARCHAR(256)  NOT NULL,
    FilePath         NVARCHAR(260)  NULL,       -- optional downloadable attachment (relative path)
    CreatorUserId    INT            NOT NULL FOREIGN KEY REFERENCES dbo.Users(UserId),
    Status           NVARCHAR(20)   NOT NULL DEFAULT('Pending'),  -- 'Pending'|'Approved'|'Rejected'
    RejectReason     NVARCHAR(300)  NULL,
    CreatedAt        DATETIME       NOT NULL DEFAULT(GETDATE()),
    ApprovedAt       DATETIME       NULL,       -- start line for per-challenge timing
    ApprovedByUserId INT            NULL FOREIGN KEY REFERENCES dbo.Users(UserId)
);
GO

/* ---- Hints (optional feature) ---- */
CREATE TABLE dbo.Hints (
    HintId       INT IDENTITY(1,1) PRIMARY KEY,
    ChallengeId  INT NOT NULL FOREIGN KEY REFERENCES dbo.Challenges(ChallengeId),
    Text         NVARCHAR(500) NOT NULL,
    Cost         INT NOT NULL DEFAULT(0)
);
GO

/* ---- Submissions (every attempt logged; scored solve marked) ---- */
CREATE TABLE dbo.Submissions (
    SubmissionId  INT IDENTITY(1,1) PRIMARY KEY,
    ChallengeId   INT NOT NULL FOREIGN KEY REFERENCES dbo.Challenges(ChallengeId),
    UserId        INT NOT NULL FOREIGN KEY REFERENCES dbo.Users(UserId),
    IsCorrect     BIT NOT NULL DEFAULT(0),
    PointsAwarded INT NULL,          -- filled only on the first correct solve (snapshotted)
    IsFirstBlood  BIT NOT NULL DEFAULT(0),
    SubmittedAt   DATETIME NOT NULL DEFAULT(GETDATE())
);
GO
CREATE INDEX IX_Submissions_Challenge ON dbo.Submissions(ChallengeId);
CREATE INDEX IX_Submissions_User      ON dbo.Submissions(UserId);
GO

/* ---- WriteUps ---- */
CREATE TABLE dbo.WriteUps (
    WriteUpId    INT IDENTITY(1,1) PRIMARY KEY,
    ChallengeId  INT NOT NULL FOREIGN KEY REFERENCES dbo.Challenges(ChallengeId),
    UserId       INT NOT NULL FOREIGN KEY REFERENCES dbo.Users(UserId),
    Title        NVARCHAR(160) NOT NULL,
    ContentHtml  NVARCHAR(MAX) NOT NULL,
    VideoUrl     NVARCHAR(300) NULL,         -- optional embedded video (YouTube etc.)
    CreatedAt    DATETIME NOT NULL DEFAULT(GETDATE()),
    UpdatedAt    DATETIME NULL
);
GO
CREATE INDEX IX_WriteUps_Challenge ON dbo.WriteUps(ChallengeId);
GO

/* ============================================================
   SEED DATA
   ============================================================ */

/* Categories */
INSERT INTO dbo.Categories (Name, Slug) VALUES
 (N'Web Exploitation', N'web'),
 (N'Cryptography',     N'crypto'),
 (N'Forensics',        N'forensics'),
 (N'Reverse Engineering', N'reversing'),
 (N'Binary Exploitation', N'pwn'),
 (N'OSINT',            N'osint'),
 (N'Miscellaneous',    N'misc');
GO

/* Admin account.
   Username: admin
   Password: admin123   (CHANGE after first login)
   Hash/Salt below are PBKDF2 (SHA256, 100k iterations) of the password above,
   matching AuthHelper.CreatePasswordHash. If you change the algorithm, regenerate
   these by registering a user and copying the values, or via a one-off console call.

   Alternative if the hash ever stops matching: register 'admin' through the site's
   Register page, then run  UPDATE dbo.Users SET Role='Admin' WHERE Username='admin'; */
INSERT INTO dbo.Users (Username, Email, PasswordHash, PasswordSalt, Role, DisplayName, Theme)
VALUES (N'admin', N'admin@flagforge.local',
        N'0eAImBbCLYKl1Q/OEKdA2xcpapFsrKNnmmUOMChyVV8=',
        N'8mgto+5ePyk0+JVl1oypFw==',
        N'Admin', N'Administrator', N'terminal');
GO

/* ============================================================
   FlagForge - SAMPLE DATA
   Paste this at the END of schema.sql (after the admin seed).
   Passwords and flags are stored as PBKDF2 hashes to match the app,
   so these accounts can log in and these flags verify for real.

   Sample logins (username / password):
     alice / Alice123
     bob / Bob12345
     carol / Carol123
   Admin login is the one seeded above (admin / admin123).

   Sample flags (for testing a submission):
     Inspect the Cookie  ->  flag{look_in_the_cookies}
     Caesar Says Hi  ->  flag{et_tu_brute}
     Hidden in Pixels  ->  flag{stego_master}
     Reverse the Gears  ->  flag{decompiled_it}
     Stack Smash 101  ->  flag{smashed_the_stack}
     Find the Person  ->  flag{found_on_socials}
     Just Base64  ->  flag{not_encryption}
   ============================================================ */

/* ---- Members ---- */
INSERT INTO dbo.Users (Username, Email, PasswordHash, PasswordSalt, Role, DisplayName, Theme)
VALUES (N'alice', N'alice@flagforge.local', N'C+GKn0uPnMnP/KiL2g0IlvUMkHqRmqZyOJBUo6lEplQ=', N'npL/cfjp6jZC7qw2Y2cmxw==', N'Member', N'Alice', N'dark');
INSERT INTO dbo.Users (Username, Email, PasswordHash, PasswordSalt, Role, DisplayName, Theme)
VALUES (N'bob', N'bob@flagforge.local', N'JvwsmDa36kDlQosyh4tEIH2pzBWFQgIVDBhAt2JIN1Q=', N'/8LTmVLNZMinZ0yc2aaHrQ==', N'Member', N'Bob', N'light');
INSERT INTO dbo.Users (Username, Email, PasswordHash, PasswordSalt, Role, DisplayName, Theme)
VALUES (N'carol', N'carol@flagforge.local', N'G/xWgw0jAFOD4ggnD8LeXHA1yiYDW8uFveMEruQ+GwQ=', N'FeFEbUbFnGLoxEhQQC6lfw==', N'Member', N'Carol', N'terminal');

/* ---- Challenges ---- */
INSERT INTO dbo.Challenges (Title, Description, CategoryId, Difficulty, BasePoints, FlagHash, FlagSalt, FilePath, CreatorUserId, Status, RejectReason, ApprovedAt, ApprovedByUserId)
VALUES (N'Inspect the Cookie', N'The login page trusts something it should not. Take a close look at what your browser stores.', (SELECT CategoryId FROM dbo.Categories WHERE Slug=N'web'), N'Easy', 100, N'ZNXUkxwWa3LU2PVLAiBWx57zzacA1Eb/5D99PKcBHmc=', N'ee0+6OF6WpMDZnN3INoVBw==', NULL, (SELECT UserId FROM dbo.Users WHERE Username=N'alice'), N'Approved', NULL, GETDATE(), (SELECT UserId FROM dbo.Users WHERE Username=N'admin'));
INSERT INTO dbo.Challenges (Title, Description, CategoryId, Difficulty, BasePoints, FlagHash, FlagSalt, FilePath, CreatorUserId, Status, RejectReason, ApprovedAt, ApprovedByUserId)
VALUES (N'Caesar Says Hi', N'An old message was shifted by a fixed number of letters. Shift it back to read it.', (SELECT CategoryId FROM dbo.Categories WHERE Slug=N'crypto'), N'Easy', 100, N'IZNrGVUoqAge3EVlvQR1mhbE2LDJdQQntEwe7KD4poo=', N'OZOS8cvpWE/P4DGANw6whQ==', NULL, (SELECT UserId FROM dbo.Users WHERE Username=N'bob'), N'Approved', NULL, GETDATE(), (SELECT UserId FROM dbo.Users WHERE Username=N'admin'));
INSERT INTO dbo.Challenges (Title, Description, CategoryId, Difficulty, BasePoints, FlagHash, FlagSalt, FilePath, CreatorUserId, Status, RejectReason, ApprovedAt, ApprovedByUserId)
VALUES (N'Hidden in Pixels', N'This image looks normal, but something is tucked away inside it.', (SELECT CategoryId FROM dbo.Categories WHERE Slug=N'forensics'), N'Medium', 250, N'WTdssq9fAJh2zW5JQiiqBGXT5AMJofUnrRi4OoSlPqs=', N'8KnQXZItci000gtyp0iSvw==', NULL, (SELECT UserId FROM dbo.Users WHERE Username=N'alice'), N'Approved', NULL, GETDATE(), (SELECT UserId FROM dbo.Users WHERE Username=N'admin'));
INSERT INTO dbo.Challenges (Title, Description, CategoryId, Difficulty, BasePoints, FlagHash, FlagSalt, FilePath, CreatorUserId, Status, RejectReason, ApprovedAt, ApprovedByUserId)
VALUES (N'Reverse the Gears', N'A small program checks a secret code. Work out what code it wants.', (SELECT CategoryId FROM dbo.Categories WHERE Slug=N'reversing'), N'Hard', 400, N'mXnjo3JpqpgHn29hQFOzqfJlCuT72zPHn7UJek/DisQ=', N'bMv0Z5bIUNdCh+o9R3BAxA==', NULL, (SELECT UserId FROM dbo.Users WHERE Username=N'carol'), N'Approved', NULL, GETDATE(), (SELECT UserId FROM dbo.Users WHERE Username=N'admin'));
INSERT INTO dbo.Challenges (Title, Description, CategoryId, Difficulty, BasePoints, FlagHash, FlagSalt, FilePath, CreatorUserId, Status, RejectReason, ApprovedAt, ApprovedByUserId)
VALUES (N'Stack Smash 101', N'A classic buffer overflow. Overwrite the return address and take control.', (SELECT CategoryId FROM dbo.Categories WHERE Slug=N'pwn'), N'Insane', 600, N'llGl/oVMaj+sQJ+qP1J0NK4Bm0E88IKuE0ubblM/bgA=', N'zJ2Kwcc8VeTW7C0Hgy1//Q==', NULL, (SELECT UserId FROM dbo.Users WHERE Username=N'bob'), N'Approved', NULL, GETDATE(), (SELECT UserId FROM dbo.Users WHERE Username=N'admin'));
INSERT INTO dbo.Challenges (Title, Description, CategoryId, Difficulty, BasePoints, FlagHash, FlagSalt, FilePath, CreatorUserId, Status, RejectReason, ApprovedAt, ApprovedByUserId)
VALUES (N'Find the Person', N'Only a username is given. Use open sources to find where they posted the flag.', (SELECT CategoryId FROM dbo.Categories WHERE Slug=N'osint'), N'Medium', 250, N'PnARW5/98fjR+mxZqOFTucT6Rb+dBmOjKv/Stwk4KMg=', N'7TpsZHkiOUWtEy7PQm4pew==', NULL, (SELECT UserId FROM dbo.Users WHERE Username=N'carol'), N'Approved', NULL, GETDATE(), (SELECT UserId FROM dbo.Users WHERE Username=N'admin'));
INSERT INTO dbo.Challenges (Title, Description, CategoryId, Difficulty, BasePoints, FlagHash, FlagSalt, FilePath, CreatorUserId, Status, RejectReason, ApprovedAt, ApprovedByUserId)
VALUES (N'Just Base64', N'The flag is not encrypted, only encoded. Decode it.', (SELECT CategoryId FROM dbo.Categories WHERE Slug=N'misc'), N'Easy', 100, N'znR7498B2d/D0P72rKkRq2xCJApiK+PMdhHuQ6I/VEc=', N'ggKNwAmuTpfqc7ACZdgJAA==', NULL, (SELECT UserId FROM dbo.Users WHERE Username=N'alice'), N'Approved', NULL, GETDATE(), (SELECT UserId FROM dbo.Users WHERE Username=N'admin'));
INSERT INTO dbo.Challenges (Title, Description, CategoryId, Difficulty, BasePoints, FlagHash, FlagSalt, FilePath, CreatorUserId, Status, RejectReason, ApprovedAt, ApprovedByUserId)
VALUES (N'Draft Challenge', N'A challenge still waiting for an admin to review it.', (SELECT CategoryId FROM dbo.Categories WHERE Slug=N'web'), N'Medium', 250, N'aLEx1ZJr1UBdj/yfOHspP3YSLoB1pndFUrWHzWB+uw4=', N'xHmWURt5uNDyTTpat0g0DA==', NULL, (SELECT UserId FROM dbo.Users WHERE Username=N'bob'), N'Pending', NULL, NULL, NULL);
INSERT INTO dbo.Challenges (Title, Description, CategoryId, Difficulty, BasePoints, FlagHash, FlagSalt, FilePath, CreatorUserId, Status, RejectReason, ApprovedAt, ApprovedByUserId)
VALUES (N'Bad Submission', N'A challenge that was rejected by an admin.', (SELECT CategoryId FROM dbo.Categories WHERE Slug=N'misc'), N'Easy', 100, N'mM5taLrZq37vLSbF524lNIAIaJV21hJGbduqDeFaQzY=', N'Z2f7yCaXaeb2zSrMlo/o3w==', NULL, (SELECT UserId FROM dbo.Users WHERE Username=N'carol'), N'Rejected', N'Description is too vague. Please add clear steps and expected output.', NULL, NULL);

/* ---- Submissions (attempts and solves) ---- */
INSERT INTO dbo.Submissions (ChallengeId, UserId, IsCorrect, PointsAwarded, IsFirstBlood, SubmittedAt)
VALUES ((SELECT ChallengeId FROM dbo.Challenges WHERE Title=N'Inspect the Cookie'), (SELECT UserId FROM dbo.Users WHERE Username=N'carol'), 0, NULL, 0, DATEADD(day, -11, GETDATE()));
INSERT INTO dbo.Submissions (ChallengeId, UserId, IsCorrect, PointsAwarded, IsFirstBlood, SubmittedAt)
VALUES ((SELECT ChallengeId FROM dbo.Challenges WHERE Title=N'Inspect the Cookie'), (SELECT UserId FROM dbo.Users WHERE Username=N'bob'), 1, 115, 1, DATEADD(day, -10, GETDATE()));
INSERT INTO dbo.Submissions (ChallengeId, UserId, IsCorrect, PointsAwarded, IsFirstBlood, SubmittedAt)
VALUES ((SELECT ChallengeId FROM dbo.Challenges WHERE Title=N'Inspect the Cookie'), (SELECT UserId FROM dbo.Users WHERE Username=N'carol'), 1, 100, 0, DATEADD(day, -9, GETDATE()));
INSERT INTO dbo.Submissions (ChallengeId, UserId, IsCorrect, PointsAwarded, IsFirstBlood, SubmittedAt)
VALUES ((SELECT ChallengeId FROM dbo.Challenges WHERE Title=N'Caesar Says Hi'), (SELECT UserId FROM dbo.Users WHERE Username=N'alice'), 1, 115, 1, DATEADD(day, -9, GETDATE()));
INSERT INTO dbo.Submissions (ChallengeId, UserId, IsCorrect, PointsAwarded, IsFirstBlood, SubmittedAt)
VALUES ((SELECT ChallengeId FROM dbo.Challenges WHERE Title=N'Caesar Says Hi'), (SELECT UserId FROM dbo.Users WHERE Username=N'carol'), 1, 100, 0, DATEADD(day, -8, GETDATE()));
INSERT INTO dbo.Submissions (ChallengeId, UserId, IsCorrect, PointsAwarded, IsFirstBlood, SubmittedAt)
VALUES ((SELECT ChallengeId FROM dbo.Challenges WHERE Title=N'Caesar Says Hi'), (SELECT UserId FROM dbo.Users WHERE Username=N'bob'), 0, NULL, 0, DATEADD(day, -8, GETDATE()));
INSERT INTO dbo.Submissions (ChallengeId, UserId, IsCorrect, PointsAwarded, IsFirstBlood, SubmittedAt)
VALUES ((SELECT ChallengeId FROM dbo.Challenges WHERE Title=N'Hidden in Pixels'), (SELECT UserId FROM dbo.Users WHERE Username=N'bob'), 1, 287, 1, DATEADD(day, -7, GETDATE()));
INSERT INTO dbo.Submissions (ChallengeId, UserId, IsCorrect, PointsAwarded, IsFirstBlood, SubmittedAt)
VALUES ((SELECT ChallengeId FROM dbo.Challenges WHERE Title=N'Reverse the Gears'), (SELECT UserId FROM dbo.Users WHERE Username=N'alice'), 1, 460, 1, DATEADD(day, -6, GETDATE()));
INSERT INTO dbo.Submissions (ChallengeId, UserId, IsCorrect, PointsAwarded, IsFirstBlood, SubmittedAt)
VALUES ((SELECT ChallengeId FROM dbo.Challenges WHERE Title=N'Just Base64'), (SELECT UserId FROM dbo.Users WHERE Username=N'bob'), 1, 115, 1, DATEADD(day, -5, GETDATE()));
INSERT INTO dbo.Submissions (ChallengeId, UserId, IsCorrect, PointsAwarded, IsFirstBlood, SubmittedAt)
VALUES ((SELECT ChallengeId FROM dbo.Challenges WHERE Title=N'Find the Person'), (SELECT UserId FROM dbo.Users WHERE Username=N'alice'), 0, NULL, 0, DATEADD(day, -4, GETDATE()));

/* ---- Write-ups ---- */
INSERT INTO dbo.WriteUps (ChallengeId, UserId, Title, ContentHtml, VideoUrl)
VALUES ((SELECT ChallengeId FROM dbo.Challenges WHERE Title=N'Caesar Says Hi'), (SELECT UserId FROM dbo.Users WHERE Username=N'alice'), N'How I solved Caesar Says Hi', N'I noticed the text length matched the flag format. I tried a Caesar shift and looped through all 25 shifts. At shift 3 the text turned into readable words and the flag appeared. The lesson is to always try every shift for a Caesar cipher.', NULL);
INSERT INTO dbo.WriteUps (ChallengeId, UserId, Title, ContentHtml, VideoUrl)
VALUES ((SELECT ChallengeId FROM dbo.Challenges WHERE Title=N'Inspect the Cookie'), (SELECT UserId FROM dbo.Users WHERE Username=N'bob'), N'Reading the flag from a cookie', N'I opened the browser developer tools and went to the Application tab. Under Cookies there was a value that was Base64 encoded. Decoding it gave the flag. Always check client side storage first on easy web challenges.', N'https://www.youtube.com/watch?v=dQw4w9WgXcQ');
INSERT INTO dbo.WriteUps (ChallengeId, UserId, Title, ContentHtml, VideoUrl)
VALUES ((SELECT ChallengeId FROM dbo.Challenges WHERE Title=N'Inspect the Cookie'), (SELECT UserId FROM dbo.Users WHERE Username=N'carol'), N'A short note on the cookie challenge', N'Same idea as the others. The cookie held the flag in plain sight once decoded. Quick and clean.', NULL);

/* ---- Hints (optional table) ---- */
INSERT INTO dbo.Hints (ChallengeId, [Text], Cost) VALUES ((SELECT ChallengeId FROM dbo.Challenges WHERE Title=N'Inspect the Cookie'), N'Open the developer tools and look under the Cookies section.', 10);
INSERT INTO dbo.Hints (ChallengeId, [Text], Cost) VALUES ((SELECT ChallengeId FROM dbo.Challenges WHERE Title=N'Hidden in Pixels'), N'Try a steganography tool and check the least significant bits.', 25);
