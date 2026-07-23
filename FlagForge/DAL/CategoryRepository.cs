using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using FlagForge.Data;
using FlagForge.Models;

namespace FlagForge.DAL
{
    public class CategoryRepository
    {
        public bool Exists(int categoryId)
        {
            object o = DbHelper.ExecuteScalar(
                "SELECT COUNT(1) FROM Categories WHERE CategoryId=@id",
                new SqlParameter("@id", categoryId));
            return Convert.ToInt32(o) > 0;
        }

        public List<Category> GetAll()
        {
            var dt = DbHelper.ExecuteQuery("SELECT * FROM Categories ORDER BY Name");
            var list = new List<Category>();
            foreach (DataRow r in dt.Rows)
            {
                list.Add(new Category
                {
                    CategoryId = (int)r["CategoryId"],
                    Name = r["Name"].ToString(),
                    Slug = r["Slug"].ToString()
                });
            }
            return list;
        }

        // ================= Admin category CRUD (Member 2 - Admin/Categories) =================
        // Added for the Admin module. Shared file: agreed with Member 1 / flagged in PR.

        public Category GetById(int categoryId)
        {
            var dt = DbHelper.ExecuteQuery(
                "SELECT * FROM Categories WHERE CategoryId=@id",
                new SqlParameter("@id", categoryId));
            if (dt.Rows.Count == 0) return null;
            var r = dt.Rows[0];
            return new Category
            {
                CategoryId = (int)r["CategoryId"],
                Name = r["Name"].ToString(),
                Slug = r["Slug"].ToString()
            };
        }

        // Name and Slug are UNIQUE. Check before insert/update to give a friendly
        // message instead of a SQL constraint error. Pass excludeId=0 for a new row.
        public bool NameOrSlugExists(string name, string slug, int excludeId)
        {
            object o = DbHelper.ExecuteScalar(
                "SELECT COUNT(1) FROM Categories WHERE (Name=@n OR Slug=@s) AND CategoryId<>@ex",
                new SqlParameter("@n", name),
                new SqlParameter("@s", slug),
                new SqlParameter("@ex", excludeId));
            return Convert.ToInt32(o) > 0;
        }

        public int CountChallenges(int categoryId)
        {
            object o = DbHelper.ExecuteScalar(
                "SELECT COUNT(1) FROM Challenges WHERE CategoryId=@id",
                new SqlParameter("@id", categoryId));
            return Convert.ToInt32(o);
        }

        public int Insert(Category c)
        {
            const string sql =
                @"INSERT INTO Categories (Name, Slug) VALUES (@n, @s);
                  SELECT SCOPE_IDENTITY();";
            return DbHelper.ExecuteInsertReturnId(sql,
                new SqlParameter("@n", c.Name),
                new SqlParameter("@s", c.Slug));
        }

        public int Update(Category c)
        {
            return DbHelper.ExecuteNonQuery(
                "UPDATE Categories SET Name=@n, Slug=@s WHERE CategoryId=@id",
                new SqlParameter("@n", c.Name),
                new SqlParameter("@s", c.Slug),
                new SqlParameter("@id", c.CategoryId));
        }

        public int Delete(int categoryId)
        {
            return DbHelper.ExecuteNonQuery(
                "DELETE FROM Categories WHERE CategoryId=@id",
                new SqlParameter("@id", categoryId));
        }
    }
}
