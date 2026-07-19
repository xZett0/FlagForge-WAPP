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
    }
}
