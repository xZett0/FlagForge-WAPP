using System;

namespace FlagForge.Models
{
    // Plain data objects (POCOs). Both members code against these — do NOT
    // change property names without telling the other member (shared contract).

    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string PasswordSalt { get; set; }
        public string Role { get; set; }          // "Member" | "Admin"
        public string DisplayName { get; set; }
        public string Bio { get; set; }
        public string Theme { get; set; }          // "light" | "dark" | "terminal"
        public DateTime CreatedAt { get; set; }
    }

    public class Category
    {
        public int CategoryId { get; set; }
        public string Name { get; set; }
        public string Slug { get; set; }
    }

    public class Challenge
    {
        public int ChallengeId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }   // joined for display
        public string Difficulty { get; set; }     // Easy | Medium | Hard | Insane
        public int BasePoints { get; set; }
        public string FlagHash { get; set; }
        public string FlagSalt { get; set; }
        public string FilePath { get; set; }
        public int CreatorUserId { get; set; }
        public string CreatorName { get; set; }    // joined for display
        public string Status { get; set; }         // Pending | Approved | Rejected
        public string RejectReason { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public int? ApprovedByUserId { get; set; }

        // Convenience (populated by queries when relevant)
        public int SolveCount { get; set; }
        public bool SolvedByCurrentUser { get; set; }
    }

    public class Submission
    {
        public int SubmissionId { get; set; }
        public int ChallengeId { get; set; }
        public int UserId { get; set; }
        public string Username { get; set; }       // joined for leaderboards
        public bool IsCorrect { get; set; }
        public int? PointsAwarded { get; set; }
        public bool IsFirstBlood { get; set; }
        public DateTime SubmittedAt { get; set; }
    }

    public class WriteUp
    {
        public int WriteUpId { get; set; }
        public int ChallengeId { get; set; }
        public string ChallengeTitle { get; set; } // joined for display
        public int UserId { get; set; }
        public string AuthorName { get; set; }     // joined for display
        public string Title { get; set; }
        public string ContentHtml { get; set; }
        public string VideoUrl { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    // Used by the three leaderboard views (Member 2 reads these).
    public class LeaderboardRow
    {
        public int Rank { get; set; }
        public int UserId { get; set; }
        public string Username { get; set; }
        public int TotalPoints { get; set; }
        public int SolveCount { get; set; }
        public DateTime? LastSolveAt { get; set; } // tiebreak: earliest reaches rank higher
    }
}
