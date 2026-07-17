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
