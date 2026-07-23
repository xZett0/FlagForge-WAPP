using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using FlagForge.Data;
using FlagForge.Models;

namespace FlagForge.DAL
{
    public class ChallengeRepository
    {
        // ---- Browse approved challenges with filters (Challenges/List) ----
        // sort is whitelisted (never build ORDER BY from raw user input).
        public List<Challenge> GetApproved(string search, int? categoryId, string difficulty,
                                           string creator, string sort, int currentUserId)
        {
            var ps = new List<SqlParameter> { new SqlParameter("@uid", currentUserId) };
            var where = " WHERE c.Status = 'Approved' ";

            if (!string.IsNullOrWhiteSpace(search))
            {
                where += " AND c.Title LIKE @q ESCAPE '\\' ";
                ps.Add(new SqlParameter("@q", "%" + EscapeLike(search.Trim()) + "%"));
            }
            if (categoryId.HasValue && categoryId.Value > 0)
            {
                where += " AND c.CategoryId = @cat ";
                ps.Add(new SqlParameter("@cat", categoryId.Value));
            }
            if (!string.IsNullOrWhiteSpace(difficulty) && difficulty != "All")
            {
                where += " AND c.Difficulty = @diff ";
                ps.Add(new SqlParameter("@diff", difficulty));
            }
            if (!string.IsNullOrWhiteSpace(creator))
            {
                where += " AND u.Username LIKE @creator ESCAPE '\\' ";
                ps.Add(new SqlParameter("@creator", "%" + EscapeLike(creator.Trim()) + "%"));
            }

            string orderBy;
            switch (sort)
            {
                case "points": orderBy = " ORDER BY c.BasePoints DESC, c.Title "; break;
                case "solves": orderBy = " ORDER BY SolveCount DESC, c.Title "; break;
                case "title":  orderBy = " ORDER BY c.Title "; break;
                default:       orderBy = " ORDER BY c.ApprovedAt DESC, c.CreatedAt DESC "; break;
            }

            string sql =
                @"SELECT c.*, cat.Name AS CategoryName, u.Username AS CreatorName,
                    (SELECT COUNT(DISTINCT s.UserId) FROM Submissions s
                       WHERE s.ChallengeId = c.ChallengeId AND s.IsCorrect = 1) AS SolveCount,
                    (SELECT COUNT(1) FROM Submissions s2
                       WHERE s2.ChallengeId = c.ChallengeId AND s2.UserId = @uid AND s2.IsCorrect = 1) AS SolvedByMe
                  FROM Challenges c
                  JOIN Categories cat ON cat.CategoryId = c.CategoryId
                  JOIN Users u ON u.UserId = c.CreatorUserId "
                + where + orderBy;

            var dt = DbHelper.ExecuteQuery(sql, ps.ToArray());
            var list = new List<Challenge>();
            foreach (DataRow r in dt.Rows) list.Add(MapList(r));
            return list;
        }

        // ---- Single challenge for the detail page ----
        public Challenge GetById(int id, int currentUserId)
        {
            string sql =
                @"SELECT c.*, cat.Name AS CategoryName, u.Username AS CreatorName,
                    (SELECT COUNT(DISTINCT s.UserId) FROM Submissions s
                       WHERE s.ChallengeId = c.ChallengeId AND s.IsCorrect = 1) AS SolveCount,
                    (SELECT COUNT(1) FROM Submissions s2
                       WHERE s2.ChallengeId = c.ChallengeId AND s2.UserId = @uid AND s2.IsCorrect = 1) AS SolvedByMe
                  FROM Challenges c
                  JOIN Categories cat ON cat.CategoryId = c.CategoryId
                  JOIN Users u ON u.UserId = c.CreatorUserId
                  WHERE c.ChallengeId = @id";
            var dt = DbHelper.ExecuteQuery(sql,
                new SqlParameter("@uid", currentUserId),
                new SqlParameter("@id", id));
            if (dt.Rows.Count == 0) return null;
            var c = MapList(dt.Rows[0]);
            c.FlagHash = dt.Rows[0]["FlagHash"].ToString();
            c.FlagSalt = dt.Rows[0]["FlagSalt"].ToString();
            return c;
        }

        // ---- Owned challenges for MyChallenges (any status) ----
        public List<Challenge> GetByCreator(int userId)
        {
            string sql =
                @"SELECT c.*, cat.Name AS CategoryName, u.Username AS CreatorName,
                    0 AS SolveCount, 0 AS SolvedByMe
                  FROM Challenges c
                  JOIN Categories cat ON cat.CategoryId = c.CategoryId
                  JOIN Users u ON u.UserId = c.CreatorUserId
                  WHERE c.CreatorUserId = @uid
                  ORDER BY c.CreatedAt DESC";
            var dt = DbHelper.ExecuteQuery(sql, new SqlParameter("@uid", userId));
            var list = new List<Challenge>();
            foreach (DataRow r in dt.Rows) list.Add(MapList(r));
            return list;
        }

        public int Insert(Challenge c)
        {
            const string sql =
                @"INSERT INTO Challenges
                    (Title, Description, CategoryId, Difficulty, BasePoints, FlagHash, FlagSalt,
                     FilePath, CreatorUserId, Status)
                  VALUES
                    (@Title, @Desc, @Cat, @Diff, @Pts, @Hash, @Salt, @File, @Creator, 'Pending');
                  SELECT SCOPE_IDENTITY();";
            return DbHelper.ExecuteInsertReturnId(sql,
                new SqlParameter("@Title", c.Title),
                new SqlParameter("@Desc", c.Description),
                new SqlParameter("@Cat", c.CategoryId),
                new SqlParameter("@Diff", c.Difficulty),
                new SqlParameter("@Pts", c.BasePoints),
                new SqlParameter("@Hash", c.FlagHash),
                new SqlParameter("@Salt", c.FlagSalt),
                DbHelper.Param("@File", c.FilePath),
                new SqlParameter("@Creator", c.CreatorUserId));
        }

        // Update is only used on the owner's own PENDING challenge.
        // If newFlag is null the flag is left unchanged.
        public int Update(Challenge c, bool changeFlag)
        {
            string sql =
                @"UPDATE Challenges
                     SET Title=@Title, Description=@Desc, CategoryId=@Cat,
                         Difficulty=@Diff, BasePoints=@Pts, FilePath=@File "
                + (changeFlag ? ", FlagHash=@Hash, FlagSalt=@Salt " : "")
                + " WHERE ChallengeId=@Id AND CreatorUserId=@Creator AND Status='Pending'";

            var ps = new List<SqlParameter>
            {
                new SqlParameter("@Title", c.Title),
                new SqlParameter("@Desc", c.Description),
                new SqlParameter("@Cat", c.CategoryId),
                new SqlParameter("@Diff", c.Difficulty),
                new SqlParameter("@Pts", c.BasePoints),
                DbHelper.Param("@File", c.FilePath),
                new SqlParameter("@Id", c.ChallengeId),
                new SqlParameter("@Creator", c.CreatorUserId)
            };
            if (changeFlag)
            {
                ps.Add(new SqlParameter("@Hash", c.FlagHash));
                ps.Add(new SqlParameter("@Salt", c.FlagSalt));
            }
            return DbHelper.ExecuteNonQuery(sql, ps.ToArray());
        }

        // Owner can delete their own challenge unless it is already approved and solved.
        public int Delete(int challengeId, int userId)
        {
            const string sql =
                @"DELETE FROM Challenges
                  WHERE ChallengeId=@Id AND CreatorUserId=@Uid
                    AND NOT EXISTS (SELECT 1 FROM Submissions s
                                    WHERE s.ChallengeId=@Id AND s.IsCorrect=1)";
            return DbHelper.ExecuteNonQuery(sql,
                new SqlParameter("@Id", challengeId),
                new SqlParameter("@Uid", userId));
        }

        // ================= Admin moderation (Member 2 - Admin/Approvals) =================
        // Added for the Admin module. Shared file: agreed with Member 1 / flagged in PR.

        // Challenges in a given status (e.g. "Pending") for the approval queue.
        public List<Challenge> GetByStatus(string status)
        {
            const string sql =
                @"SELECT c.*, cat.Name AS CategoryName, u.Username AS CreatorName,
                    0 AS SolveCount, 0 AS SolvedByMe
                  FROM Challenges c
                  JOIN Categories cat ON cat.CategoryId = c.CategoryId
                  JOIN Users u ON u.UserId = c.CreatorUserId
                  WHERE c.Status = @status
                  ORDER BY c.CreatedAt DESC";
            var dt = DbHelper.ExecuteQuery(sql, new SqlParameter("@status", status));
            var list = new List<Challenge>();
            foreach (DataRow r in dt.Rows) list.Add(MapList(r));
            return list;
        }

        // Approve a pending challenge. Guarded to Status='Pending' so a double-click
        // or a stale page can't re-approve. Returns rows affected (0 = not pending).
        public int Approve(int challengeId, int adminUserId)
        {
            const string sql =
                @"UPDATE Challenges
                     SET Status='Approved', ApprovedAt=GETDATE(),
                         ApprovedByUserId=@admin, RejectReason=NULL
                   WHERE ChallengeId=@id AND Status='Pending'";
            return DbHelper.ExecuteNonQuery(sql,
                new SqlParameter("@admin", adminUserId),
                new SqlParameter("@id", challengeId));
        }

        // Reject a pending challenge with a reason. Also Status='Pending'-guarded.
        public int Reject(int challengeId, int adminUserId, string reason)
        {
            const string sql =
                @"UPDATE Challenges
                     SET Status='Rejected', RejectReason=@reason, ApprovedByUserId=@admin
                   WHERE ChallengeId=@id AND Status='Pending'";
            return DbHelper.ExecuteNonQuery(sql,
                new SqlParameter("@reason", reason),
                new SqlParameter("@admin", adminUserId),
                new SqlParameter("@id", challengeId));
        }

        // Escape LIKE metacharacters so a user typing % or _ searches for the literal.
        private static string EscapeLike(string s)
        {
            return s.Replace("\\", "\\\\")
                    .Replace("%", "\\%")
                    .Replace("_", "\\_")
                    .Replace("[", "\\[");
        }

        private Challenge MapList(DataRow r)
        {
            return new Challenge
            {
                ChallengeId = (int)r["ChallengeId"],
                Title = r["Title"].ToString(),
                Description = r["Description"].ToString(),
                CategoryId = (int)r["CategoryId"],
                CategoryName = r.Table.Columns.Contains("CategoryName") ? r["CategoryName"].ToString() : null,
                Difficulty = r["Difficulty"].ToString(),
                BasePoints = (int)r["BasePoints"],
                FilePath = r["FilePath"] as string,
                CreatorUserId = (int)r["CreatorUserId"],
                CreatorName = r.Table.Columns.Contains("CreatorName") ? r["CreatorName"].ToString() : null,
                Status = r["Status"].ToString(),
                RejectReason = r["RejectReason"] as string,
                CreatedAt = (DateTime)r["CreatedAt"],
                ApprovedAt = r["ApprovedAt"] == DBNull.Value ? (DateTime?)null : (DateTime)r["ApprovedAt"],
                SolveCount = r.Table.Columns.Contains("SolveCount") ? Convert.ToInt32(r["SolveCount"]) : 0,
                SolvedByCurrentUser = r.Table.Columns.Contains("SolvedByMe") && Convert.ToInt32(r["SolvedByMe"]) > 0
            };
        }
    }
}
