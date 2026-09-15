using System.Collections.Generic;
using System.Data.SqlClient;
using GiveTrack.Models;

namespace GiveTrack.Data
{
    public class ItemRepository
    {
        private const string SelectBase =
            @"SELECT i.ItemId, i.Name, i.CategoryId, c.Name AS CategoryName,
                     i.Unit, i.CurrentStock, i.LowStockThreshold
              FROM Items i JOIN Categories c ON c.CategoryId = i.CategoryId";

        public List<Item> GetAll()
        {
            var items = new List<Item>();
            using (var conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand(SelectBase + " ORDER BY i.Name", conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read()) items.Add(ReadItem(reader));
            }
            return items;
        }

        public List<Item> GetLowStock()
        {
            var items = new List<Item>();
            using (var conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand(SelectBase + " WHERE i.CurrentStock <= i.LowStockThreshold ORDER BY i.Name", conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read()) items.Add(ReadItem(reader));
            }
            return items;
        }

        public Item GetById(int itemId)
        {
            using (var conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand(SelectBase + " WHERE i.ItemId = @ItemId", conn))
            {
                cmd.Parameters.AddWithValue("@ItemId", itemId);
                using (var reader = cmd.ExecuteReader())
                    return reader.Read() ? ReadItem(reader) : null;
            }
        }

        /// <summary>Inserts a new item and returns its generated id.</summary>
        public int Add(Item item)
        {
            using (var conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand(
                @"INSERT INTO Items (Name, CategoryId, Unit, CurrentStock, LowStockThreshold)
                  OUTPUT INSERTED.ItemId
                  VALUES (@Name, @CategoryId, @Unit, @CurrentStock, @LowStockThreshold)", conn))
            {
                cmd.Parameters.AddWithValue("@Name", item.Name);
                cmd.Parameters.AddWithValue("@CategoryId", item.CategoryId);
                cmd.Parameters.AddWithValue("@Unit", item.Unit);
                cmd.Parameters.AddWithValue("@CurrentStock", item.CurrentStock);
                cmd.Parameters.AddWithValue("@LowStockThreshold", item.LowStockThreshold);
                return (int)cmd.ExecuteScalar();
            }
        }

        public void Update(Item item)
        {
            using (var conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand(
                @"UPDATE Items SET Name = @Name, CategoryId = @CategoryId, Unit = @Unit,
                  LowStockThreshold = @LowStockThreshold WHERE ItemId = @ItemId", conn))
            {
                cmd.Parameters.AddWithValue("@Name", item.Name);
                cmd.Parameters.AddWithValue("@CategoryId", item.CategoryId);
                cmd.Parameters.AddWithValue("@Unit", item.Unit);
                cmd.Parameters.AddWithValue("@LowStockThreshold", item.LowStockThreshold);
                cmd.Parameters.AddWithValue("@ItemId", item.ItemId);
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int itemId)
        {
            using (var conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand("DELETE FROM Items WHERE ItemId = @ItemId", conn))
            {
                cmd.Parameters.AddWithValue("@ItemId", itemId);
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>Adds (positive) or removes (negative) stock. Used by donation/distribution logging.</summary>
        public void AdjustStock(SqlConnection conn, SqlTransaction tx, int itemId, int delta)
        {
            using (var cmd = new SqlCommand(
                "UPDATE Items SET CurrentStock = CurrentStock + @Delta WHERE ItemId = @ItemId", conn, tx))
            {
                cmd.Parameters.AddWithValue("@Delta", delta);
                cmd.Parameters.AddWithValue("@ItemId", itemId);
                cmd.ExecuteNonQuery();
            }
        }

        private static Item ReadItem(SqlDataReader reader) => new Item
        {
            ItemId = (int)reader["ItemId"],
            Name = reader["Name"].ToString(),
            CategoryId = (int)reader["CategoryId"],
            CategoryName = reader["CategoryName"].ToString(),
            Unit = reader["Unit"].ToString(),
            CurrentStock = (int)reader["CurrentStock"],
            LowStockThreshold = (int)reader["LowStockThreshold"]
        };
    }
}
