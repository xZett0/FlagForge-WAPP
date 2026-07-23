using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using FlagForge.Data;
using FlagForge.Models;

namespace FlagForge.DAL
{
    // Read-only rankings built from the existing Submissions data. No schema changes:
    // PointsAwarded and SubmittedAt are already populated by the solve flow.
    public class LeaderboardRepository
    {
        // Global ranking. Pass a 'since' cutoff for the this-month view (null = all-time).
        // Ranked by total points; ties broken by the EARLIEST last-solve time, so the
        // player who reached a score first ranks higher.
        public List<LeaderboardRow> GetGlobal(DateTime? since)
        {
            var ps = new List<SqlParameter>();
            string where = " WHERE s.IsCorrect = 1 ";
            if (since.HasValue)
            {
                where += " AND s.SubmittedAt >= @since ";
                ps.Add(new SqlParameter("@since", since.Value));
            }

            string sql =
                @"SELECT s.UserId, u.Username,
                    SUM(ISNULL(s.PointsAwarded,0)) AS TotalPoints,
                    COUNT(DISTINCT s.ChallengeId) AS SolveCount,
                    MAX(s.SubmittedAt) AS LastSolveAt
                  FROM Submissions s
                  JOIN Users u ON u.UserId = s.UserId "
                + where +
                @" GROUP BY s.UserId, u.Username
                   ORDER BY TotalPoints DESC, LastSolveAt ASC";

            var dt = DbHelper.ExecuteQuery(sql, ps.ToArray());
            var list = new List<LeaderboardRow>();
            int rank = 0;
            foreach (DataRow r in dt.Rows)
            {
                var row = MapRow(r);
                row.Rank = ++rank;
                list.Add(row);
            }
            return list;
        }

        // One board per category (only categories that have at least one solver),
        // each with its top solvers. Same points + earliest-last-solve ordering.
        public List<CategoryBoard> GetByCategory(int topPerCategory)
        {
            const string sql =
                @"SELECT cat.CategoryId, cat.Name AS CategoryName,
                    s.UserId, u.Username,
                    SUM(ISNULL(s.PointsAwarded,0)) AS TotalPoints,
                    COUNT(DISTINCT s.ChallengeId) AS SolveCount,
                    MAX(s.SubmittedAt) AS LastSolveAt
                  FROM Submissions s
                  JOIN Challenges c ON c.ChallengeId = s.ChallengeId
                  JOIN Categories cat ON cat.CategoryId = c.CategoryId
                  JOIN Users u ON u.UserId = s.UserId
                  WHERE s.IsCorrect = 1
                  GROUP BY cat.CategoryId, cat.Name, s.UserId, u.Username
                  ORDER BY cat.Name, TotalPoints DESC, LastSolveAt ASC";

            var dt = DbHelper.ExecuteQuery(sql);

            var boards = new List<CategoryBoard>();
            CategoryBoard current = null;
            foreach (DataRow r in dt.Rows)
            {
                int catId = (int)r["CategoryId"];
                if (current == null || current.CategoryId != catId)
                {
                    current = new CategoryBoard
                    {
                        CategoryId = catId,
                        CategoryName = r["CategoryName"].ToString(),
                        Rows = new List<LeaderboardRow>()
                    };
                    boards.Add(current);
                }

                if (current.Rows.Count >= topPerCategory) continue; // already have the top N

                var row = MapRow(r);
                row.Rank = current.Rows.Count + 1;
                current.Rows.Add(row);
            }
            return boards;
        }

        private static LeaderboardRow MapRow(DataRow r)
        {
            return new LeaderboardRow
            {
                UserId = (int)r["UserId"],
                Username = r["Username"].ToString(),
                TotalPoints = Convert.ToInt32(r["TotalPoints"]),
                SolveCount = Convert.ToInt32(r["SolveCount"]),
                LastSolveAt = r["LastSolveAt"] == DBNull.Value ? (DateTime?)null : (DateTime)r["LastSolveAt"]
            };
        }

        // Grouping wrapper for the per-category view.
        public class CategoryBoard
        {
            public int CategoryId { get; set; }
            public string CategoryName { get; set; }
            public List<LeaderboardRow> Rows { get; set; }
        }
    }
}
