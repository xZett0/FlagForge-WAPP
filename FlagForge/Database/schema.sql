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
   Password: Admin@123   (CHANGE after first login)
   Hash/Salt below are PBKDF2 (SHA256, 100k iterations) of the password above,
   matching AuthHelper.HashPassword. If you change the algorithm, regenerate these
   by registering a user and copying the values, or via a one-off console call. */
INSERT INTO dbo.Users (Username, Email, PasswordHash, PasswordSalt, Role, DisplayName, Theme)
VALUES (N'admin', N'admin@flagforge.local',
        N'REPLACE_WITH_GENERATED_HASH',
        N'REPLACE_WITH_GENERATED_SALT',
        N'Admin', N'Administrator', N'terminal');
GO

/* NOTE on the admin seed:
   Simplest reliable path -> register 'admin' through the site's Register page,
   then run:  UPDATE dbo.Users SET Role='Admin' WHERE Username='admin';
   That avoids hand-generating the hash. */

INSERT INTO dbo.Users (Username, Email, PasswordHash, PasswordSalt, Role, DisplayName, Theme)
VALUES (N'admin', N'admin@flagforge.local',
        N'0eAImBbCLYKl1Q/OEKdA2xcpapFsrKNnmmUOMChyVV8=',
        N'8mgto+5ePyk0+JVl1oypFw==',
        N'Admin', N'Administrator', N'terminal');
GO
