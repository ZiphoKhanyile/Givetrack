using System.Collections.Generic;
using System.Data.SqlClient;
using GiveTrack.Models;

namespace GiveTrack.Data
{
    public class CategoryRepository
    {
        public List<Category> GetAll()
        {
            var categories = new List<Category>();
            using (var conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand("SELECT CategoryId, Name FROM Categories ORDER BY Name", conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    categories.Add(new Category
                    {
                        CategoryId = (int)reader["CategoryId"],
                        Name = reader["Name"].ToString()
                    });
                }
            }
            return categories;
        }

        /// <summary>Item count per category, keyed by CategoryId — used to show counts on the Categories tab.</summary>
        public Dictionary<int, int> GetItemCounts()
        {
            var counts = new Dictionary<int, int>();
            using (var conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand("SELECT CategoryId, COUNT(*) AS ItemCount FROM Items GROUP BY CategoryId", conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                    counts[(int)reader["CategoryId"]] = (int)reader["ItemCount"];
            }
            return counts;
        }

        public void Add(string name)
        {
            using (var conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand("INSERT INTO Categories (Name) VALUES (@Name)", conn))
            {
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.ExecuteNonQuery();
            }
        }

        public void Rename(int categoryId, string newName)
        {
            using (var conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand("UPDATE Categories SET Name = @Name WHERE CategoryId = @CategoryId", conn))
            {
                cmd.Parameters.AddWithValue("@Name", newName);
                cmd.Parameters.AddWithValue("@CategoryId", categoryId);
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int categoryId)
        {
            using (var conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand("DELETE FROM Categories WHERE CategoryId = @CategoryId", conn))
            {
                cmd.Parameters.AddWithValue("@CategoryId", categoryId);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
