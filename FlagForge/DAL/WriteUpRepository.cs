using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using FlagForge.Data;
using FlagForge.Models;

namespace FlagForge.DAL
{
    // Write-ups: solution walkthroughs members publish for challenges they solved.
    // Same shape as ChallengeRepository: parameterised SqlParameter everywhere,
    // one private Map(DataRow) method, owner checks pushed into the WHERE clause.
    public class WriteUpRepository
    {
        // ---- Browse write-ups with optional filters (WriteUps/List) ----
        // All filters are optional. search matches the challenge title or the
        // write-up title; challengeId pins to one challenge (used when linking
        // from a challenge); author matches username.
        public List<WriteUp> GetPublished(string search, int? categoryId, int? challengeId, string author)
        {
            var ps = new List<SqlParameter>();
            var where = " WHERE 1 = 1 ";

            if (!string.IsNullOrWhiteSpace(search))
            {
                where += " AND (c.Title LIKE @q ESCAPE '\\' OR w.Title LIKE @q ESCAPE '\\') ";
                ps.Add(new SqlParameter("@q", "%" + EscapeLike(search.Trim()) + "%"));
            }
            if (categoryId.HasValue && categoryId.Value > 0)
            {
                where += " AND c.CategoryId = @cat ";
                ps.Add(new SqlParameter("@cat", categoryId.Value));
            }
            if (challengeId.HasValue && challengeId.Value > 0)
            {
                where += " AND w.ChallengeId = @ch ";
                ps.Add(new SqlParameter("@ch", challengeId.Value));
            }
            if (!string.IsNullOrWhiteSpace(author))
            {
                where += " AND u.Username LIKE @author ESCAPE '\\' ";
                ps.Add(new SqlParameter("@author", "%" + EscapeLike(author.Trim()) + "%"));
            }

            string sql =
                @"SELECT w.*, c.Title AS ChallengeTitle, u.Username AS AuthorName
                  FROM WriteUps w
                  JOIN Challenges c ON c.ChallengeId = w.ChallengeId
                  JOIN Categories cat ON cat.CategoryId = c.CategoryId
                  JOIN Users u ON u.UserId = w.UserId "
                + where +
                " ORDER BY w.CreatedAt DESC";

            var dt = DbHelper.ExecuteQuery(sql, ps.ToArray());
            var list = new List<WriteUp>();
            foreach (DataRow r in dt.Rows) list.Add(Map(r));
            return list;
        }

        // ---- Single write-up for the detail page ----
        public WriteUp GetById(int id)
        {
            string sql =
                @"SELECT w.*, c.Title AS ChallengeTitle, u.Username AS AuthorName
                  FROM WriteUps w
                  JOIN Challenges c ON c.ChallengeId = w.ChallengeId
                  JOIN Users u ON u.UserId = w.UserId
                  WHERE w.WriteUpId = @id";
            var dt = DbHelper.ExecuteQuery(sql, new SqlParameter("@id", id));
            return dt.Rows.Count == 0 ? null : Map(dt.Rows[0]);
        }

        // ---- A member's own write-ups (for edit/delete listing) ----
        public List<WriteUp> GetByAuthor(int userId)
        {
            string sql =
                @"SELECT w.*, c.Title AS ChallengeTitle, u.Username AS AuthorName
                  FROM WriteUps w
                  JOIN Challenges c ON c.ChallengeId = w.ChallengeId
                  JOIN Users u ON u.UserId = w.UserId
                  WHERE w.UserId = @uid
                  ORDER BY w.CreatedAt DESC";
            var dt = DbHelper.ExecuteQuery(sql, new SqlParameter("@uid", userId));
            var list = new List<WriteUp>();
            foreach (DataRow r in dt.Rows) list.Add(Map(r));
            return list;
        }

        // Challenges this user is allowed to write up: the approved challenges they
        // have actually solved. Drives the Create dropdown; the choice is re-checked
        // server-side on submit. Only ChallengeId + Title are populated.
        public List<Challenge> GetSolvedChallengesForUser(int userId)
        {
            const string sql =
                @"SELECT DISTINCT c.ChallengeId, c.Title
                  FROM Submissions s
                  JOIN Challenges c ON c.ChallengeId = s.ChallengeId
                  WHERE s.UserId = @uid AND s.IsCorrect = 1 AND c.Status = 'Approved'
                  ORDER BY c.Title";
            var dt = DbHelper.ExecuteQuery(sql, new SqlParameter("@uid", userId));
            var list = new List<Challenge>();
            foreach (DataRow r in dt.Rows)
                list.Add(new Challenge
                {
                    ChallengeId = (int)r["ChallengeId"],
                    Title = r["Title"].ToString()
                });
            return list;
        }

        public int Insert(WriteUp w)
        {
            const string sql =
                @"INSERT INTO WriteUps (ChallengeId, UserId, Title, ContentHtml, VideoUrl)
                  VALUES (@Challenge, @User, @Title, @Content, @Video);
                  SELECT SCOPE_IDENTITY();";
            return DbHelper.ExecuteInsertReturnId(sql,
                new SqlParameter("@Challenge", w.ChallengeId),
                new SqlParameter("@User", w.UserId),
                new SqlParameter("@Title", w.Title),
                new SqlParameter("@Content", w.ContentHtml),
                DbHelper.Param("@Video", w.VideoUrl));
        }

        // Owner check is in the WHERE clause so another user can never edit a
        // write-up that isn't theirs. The linked challenge isn't changed on edit.
        public int Update(WriteUp w)
        {
            const string sql =
                @"UPDATE WriteUps
                     SET Title=@Title, ContentHtml=@Content, VideoUrl=@Video, UpdatedAt=GETDATE()
                   WHERE WriteUpId=@Id AND UserId=@User";
            return DbHelper.ExecuteNonQuery(sql,
                new SqlParameter("@Title", w.Title),
                new SqlParameter("@Content", w.ContentHtml),
                DbHelper.Param("@Video", w.VideoUrl),
                new SqlParameter("@Id", w.WriteUpId),
                new SqlParameter("@User", w.UserId));
        }

        // Owner-checked delete (same guard as Update).
        public int Delete(int writeUpId, int userId)
        {
            const string sql =
                "DELETE FROM WriteUps WHERE WriteUpId=@Id AND UserId=@Uid";
            return DbHelper.ExecuteNonQuery(sql,
                new SqlParameter("@Id", writeUpId),
                new SqlParameter("@Uid", userId));
        }

        // Escape LIKE metacharacters so a user typing % or _ searches for the literal.
        private static string EscapeLike(string s)
        {
            return s.Replace("\\", "\\\\")
                    .Replace("%", "\\%")
                    .Replace("_", "\\_")
                    .Replace("[", "\\[");
        }

        private WriteUp Map(DataRow r)
        {
            return new WriteUp
            {
                WriteUpId = (int)r["WriteUpId"],
                ChallengeId = (int)r["ChallengeId"],
                ChallengeTitle = r.Table.Columns.Contains("ChallengeTitle") ? r["ChallengeTitle"].ToString() : null,
                UserId = (int)r["UserId"],
                AuthorName = r.Table.Columns.Contains("AuthorName") ? r["AuthorName"].ToString() : null,
                Title = r["Title"].ToString(),
                ContentHtml = r["ContentHtml"].ToString(),
                VideoUrl = r["VideoUrl"] as string,
                CreatedAt = (DateTime)r["CreatedAt"],
                UpdatedAt = r["UpdatedAt"] == DBNull.Value ? (DateTime?)null : (DateTime)r["UpdatedAt"]
            };
        }
    }
}
