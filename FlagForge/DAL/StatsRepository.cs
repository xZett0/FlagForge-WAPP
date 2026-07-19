using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using FlagForge.Data;

namespace FlagForge.DAL
{
    // Read-only aggregates for the member dashboard (Member 1).
    // Member 2's leaderboard uses the same underlying data with wider queries.
    public class StatsRepository
    {
        public class UserStats
        {
            public int TotalPoints { get; set; }
            public int SolveCount { get; set; }
            public int Rank { get; set; }
            public int TotalPlayers { get; set; }
        }

        public class RecentSolve
        {
            public string ChallengeTitle { get; set; }
            public string Difficulty { get; set; }
            public int Points { get; set; }
            public bool FirstBlood { get; set; }
            public DateTime SolvedAt { get; set; }
        }

        public UserStats GetUserStats(int userId)
        {
            var s = new UserStats();

            object pts = DbHelper.ExecuteScalar(
                "SELECT ISNULL(SUM(PointsAwarded),0) FROM Submissions WHERE UserId=@u AND IsCorrect=1",
                new SqlParameter("@u", userId));
            s.TotalPoints = Convert.ToInt32(pts);

            object solves = DbHelper.ExecuteScalar(
                "SELECT COUNT(DISTINCT ChallengeId) FROM Submissions WHERE UserId=@u AND IsCorrect=1",
                new SqlParameter("@u", userId));
            s.SolveCount = Convert.ToInt32(solves);

            // Rank = how many players have more points, +1.
            object rank = DbHelper.ExecuteScalar(
                @"SELECT COUNT(*)+1 FROM (
                     SELECT UserId, SUM(PointsAwarded) pts
                     FROM Submissions WHERE IsCorrect=1
                     GROUP BY UserId
                     HAVING SUM(PointsAwarded) > @mine
                  ) t",
                new SqlParameter("@mine", s.TotalPoints));
            s.Rank = Convert.ToInt32(rank);

            object players = DbHelper.ExecuteScalar(
                "SELECT COUNT(DISTINCT UserId) FROM Submissions WHERE IsCorrect=1",
                new SqlParameter[0]);
            s.TotalPlayers = Convert.ToInt32(players);

            return s;
        }

        // Distinct solved challenges grouped by difficulty (for the dashboard breakdown).
        public Dictionary<string, int> GetSolvesByDifficulty(int userId)
        {
            var dt = DbHelper.ExecuteQuery(
                @"SELECT c.Difficulty, COUNT(DISTINCT s.ChallengeId) AS Cnt
                  FROM Submissions s
                  JOIN Challenges c ON c.ChallengeId = s.ChallengeId
                  WHERE s.UserId=@u AND s.IsCorrect=1
                  GROUP BY c.Difficulty",
                new SqlParameter("@u", userId));

            var map = new Dictionary<string, int>();
            foreach (DataRow r in dt.Rows)
                map[r["Difficulty"].ToString()] = Convert.ToInt32(r["Cnt"]);
            return map;
        }

        public List<RecentSolve> GetRecentSolves(int userId, int take)
        {
            var dt = DbHelper.ExecuteQuery(
                @"SELECT TOP (" + take + @") c.Title, c.Difficulty, s.PointsAwarded, s.IsFirstBlood, s.SubmittedAt
                  FROM Submissions s
                  JOIN Challenges c ON c.ChallengeId = s.ChallengeId
                  WHERE s.UserId=@u AND s.IsCorrect=1
                  ORDER BY s.SubmittedAt DESC",
                new SqlParameter("@u", userId));

            var list = new List<RecentSolve>();
            foreach (DataRow r in dt.Rows)
            {
                list.Add(new RecentSolve
                {
                    ChallengeTitle = r["Title"].ToString(),
                    Difficulty = r["Difficulty"].ToString(),
                    Points = r["PointsAwarded"] == DBNull.Value ? 0 : Convert.ToInt32(r["PointsAwarded"]),
                    FirstBlood = r["IsFirstBlood"] != DBNull.Value && Convert.ToBoolean(r["IsFirstBlood"]),
                    SolvedAt = Convert.ToDateTime(r["SubmittedAt"])
                });
            }
            return list;
        }
    }
}
