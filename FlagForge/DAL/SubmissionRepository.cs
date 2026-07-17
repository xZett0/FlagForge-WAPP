using System;
using System.Data.SqlClient;
using FlagForge.Data;

namespace FlagForge.DAL
{
    public class SubmissionRepository
    {
        public bool HasSolved(int userId, int challengeId)
        {
            object o = DbHelper.ExecuteScalar(
                "SELECT COUNT(1) FROM Submissions WHERE UserId=@u AND ChallengeId=@c AND IsCorrect=1",
                new SqlParameter("@u", userId),
                new SqlParameter("@c", challengeId));
            return Convert.ToInt32(o) > 0;
        }

        // Number of distinct users who have solved this challenge (0 => next solve is first blood).
        public int SolverCount(int challengeId)
        {
            object o = DbHelper.ExecuteScalar(
                "SELECT COUNT(DISTINCT UserId) FROM Submissions WHERE ChallengeId=@c AND IsCorrect=1",
                new SqlParameter("@c", challengeId));
            return Convert.ToInt32(o);
        }

        // Logs any attempt. For a correct solve pass pointsAwarded + firstBlood.
        public int InsertAttempt(int challengeId, int userId, bool isCorrect, int? pointsAwarded, bool firstBlood)
        {
            const string sql =
                @"INSERT INTO Submissions (ChallengeId, UserId, IsCorrect, PointsAwarded, IsFirstBlood)
                  VALUES (@c, @u, @ok, @pts, @fb);
                  SELECT SCOPE_IDENTITY();";
            return DbHelper.ExecuteInsertReturnId(sql,
                new SqlParameter("@c", challengeId),
                new SqlParameter("@u", userId),
                new SqlParameter("@ok", isCorrect),
                DbHelper.Param("@pts", pointsAwarded.HasValue ? (object)pointsAwarded.Value : null),
                new SqlParameter("@fb", firstBlood));
        }

        // How many wrong attempts a user has made on a challenge (simple anti-spam display).
        public int WrongAttempts(int userId, int challengeId)
        {
            object o = DbHelper.ExecuteScalar(
                "SELECT COUNT(1) FROM Submissions WHERE UserId=@u AND ChallengeId=@c AND IsCorrect=0",
                new SqlParameter("@u", userId),
                new SqlParameter("@c", challengeId));
            return Convert.ToInt32(o);
        }
    }
}
