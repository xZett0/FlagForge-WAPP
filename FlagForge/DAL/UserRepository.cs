using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using FlagForge.Data;
using FlagForge.Models;

namespace FlagForge.DAL
{
    // Example repository showing the pattern every other repo should follow:
    //  - parameterised SqlParameter (no string concatenation -> no SQL injection)
    //  - map DataRow -> model in one private Map() method
    // Member 2 copies this shape for WriteUpRepository / AdminRepository etc.
    public class UserRepository
    {
        public User GetByUsername(string username)
        {
            var dt = DbHelper.ExecuteQuery(
                "SELECT * FROM Users WHERE Username = @u",
                new SqlParameter("@u", username));
            return dt.Rows.Count == 0 ? null : Map(dt.Rows[0]);
        }

        public User GetById(int id)
        {
            var dt = DbHelper.ExecuteQuery(
                "SELECT * FROM Users WHERE UserId = @id",
                new SqlParameter("@id", id));
            return dt.Rows.Count == 0 ? null : Map(dt.Rows[0]);
        }

        public bool UsernameExists(string username)
        {
            var o = DbHelper.ExecuteScalar(
                "SELECT COUNT(1) FROM Users WHERE Username = @u",
                new SqlParameter("@u", username));
            return System.Convert.ToInt32(o) > 0;
        }

        public bool EmailExists(string email)
        {
            var o = DbHelper.ExecuteScalar(
                "SELECT COUNT(1) FROM Users WHERE Email = @e",
                new SqlParameter("@e", email));
            return System.Convert.ToInt32(o) > 0;
        }

        public int Insert(User u)
        {
            const string sql =
                "INSERT INTO Users (Username, Email, PasswordHash, PasswordSalt, Role, DisplayName, Theme) " +
                "VALUES (@Username, @Email, @Hash, @Salt, @Role, @Display, @Theme); " +
                "SELECT SCOPE_IDENTITY();";
            return DbHelper.ExecuteInsertReturnId(sql,
                new SqlParameter("@Username", u.Username),
                new SqlParameter("@Email", u.Email),
                new SqlParameter("@Hash", u.PasswordHash),
                new SqlParameter("@Salt", u.PasswordSalt),
                new SqlParameter("@Role", u.Role ?? "Member"),
                DbHelper.Param("@Display", u.DisplayName ?? u.Username),
                new SqlParameter("@Theme", u.Theme ?? "light"));
        }

        // Sets a new password hash+salt. Caller verifies the current password first
        // (Settings) and generates the new hash with AuthHelper.CreatePasswordHash.
        // Shared file: agreed with Member 1 / flagged in PR.
        public int UpdatePassword(int userId, string passwordHash, string passwordSalt)
        {
            return DbHelper.ExecuteNonQuery(
                "UPDATE Users SET PasswordHash=@h, PasswordSalt=@s WHERE UserId=@id",
                new SqlParameter("@h", passwordHash),
                new SqlParameter("@s", passwordSalt),
                new SqlParameter("@id", userId));
        }

        public int UpdateProfile(User u)
        {
            const string sql =
                "UPDATE Users SET DisplayName=@Display, Bio=@Bio, Theme=@Theme WHERE UserId=@Id";
            return DbHelper.ExecuteNonQuery(sql,
                DbHelper.Param("@Display", u.DisplayName),
                DbHelper.Param("@Bio", u.Bio),
                new SqlParameter("@Theme", u.Theme ?? "light"),
                new SqlParameter("@Id", u.UserId));
        }

        // ================= Admin user management (Member 2 - Admin/Users) =================
        // Added for the Admin module. Shared file: agreed with Member 1 / flagged in PR.

        public List<User> GetAll()
        {
            var dt = DbHelper.ExecuteQuery("SELECT * FROM Users ORDER BY Username");
            var list = new List<User>();
            foreach (DataRow r in dt.Rows) list.Add(Map(r));
            return list;
        }

        public int SetRole(int userId, string role)
        {
            return DbHelper.ExecuteNonQuery(
                "UPDATE Users SET Role=@role WHERE UserId=@id",
                new SqlParameter("@role", role),
                new SqlParameter("@id", userId));
        }

        // True if the user is referenced anywhere (challenges they made or approved,
        // submissions, write-ups). Deleting such a user would break referential
        // integrity, so the Admin page blocks it with a message instead.
        public bool HasDependentRecords(int userId)
        {
            object o = DbHelper.ExecuteScalar(
                @"SELECT
                    (SELECT COUNT(1) FROM Challenges  WHERE CreatorUserId=@u OR ApprovedByUserId=@u)
                  + (SELECT COUNT(1) FROM Submissions WHERE UserId=@u)
                  + (SELECT COUNT(1) FROM WriteUps    WHERE UserId=@u)",
                new SqlParameter("@u", userId));
            return System.Convert.ToInt32(o) > 0;
        }

        public int Delete(int userId)
        {
            return DbHelper.ExecuteNonQuery(
                "DELETE FROM Users WHERE UserId=@id",
                new SqlParameter("@id", userId));
        }

        private User Map(DataRow r)
        {
            return new User
            {
                UserId = (int)r["UserId"],
                Username = r["Username"].ToString(),
                Email = r["Email"].ToString(),
                PasswordHash = r["PasswordHash"].ToString(),
                PasswordSalt = r["PasswordSalt"].ToString(),
                Role = r["Role"].ToString(),
                DisplayName = r["DisplayName"] as string,
                Bio = r["Bio"] as string,
                Theme = r["Theme"].ToString(),
                CreatedAt = (System.DateTime)r["CreatedAt"]
            };
        }
    }
}
