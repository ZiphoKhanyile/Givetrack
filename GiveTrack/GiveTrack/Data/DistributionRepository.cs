using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using GiveTrack.Models;

namespace GiveTrack.Data
{
    /// <summary>Thrown when a distribution would take an item's stock below zero.</summary>
    public class InsufficientStockException : Exception
    {
        public InsufficientStockException(string message) : base(message) { }
    }

    public class DistributionRepository
    {
        /// <summary>
        /// Logs a distribution and decrements stock atomically. The stock update is guarded
        /// (CurrentStock >= Quantity in the WHERE clause) so two staff logging distributions
        /// for the same item at the same moment can never push stock negative — whichever
        /// transaction commits first wins, the second sees 0 rows affected and rolls back.
        /// </summary>
        public void LogDistribution(Distribution distribution)
        {
            using (var conn = DbConnectionFactory.Create())
            using (var tx = conn.BeginTransaction())
            {
                try
                {
                    int rowsAffected;
                    using (var cmd = new SqlCommand(
                        @"UPDATE Items SET CurrentStock = CurrentStock - @Quantity
                          WHERE ItemId = @ItemId AND CurrentStock >= @Quantity", conn, tx))
                    {
                        cmd.Parameters.AddWithValue("@Quantity", distribution.Quantity);
                        cmd.Parameters.AddWithValue("@ItemId", distribution.ItemId);
                        rowsAffected = cmd.ExecuteNonQuery();
                    }

                    if (rowsAffected == 0)
                    {
                        tx.Rollback();
                        throw new InsufficientStockException(
                            "Not enough stock for this item — check the current stock and try a smaller quantity.");
                    }

                    using (var cmd = new SqlCommand(
                        @"INSERT INTO Distributions (ItemId, Quantity, SchoolId, DistributionDate, LoggedByUserId)
                          VALUES (@ItemId, @Quantity, @SchoolId, @DistributionDate, @LoggedByUserId)", conn, tx))
                    {
                        cmd.Parameters.AddWithValue("@ItemId", distribution.ItemId);
                        cmd.Parameters.AddWithValue("@Quantity", distribution.Quantity);
                        cmd.Parameters.AddWithValue("@SchoolId", distribution.SchoolId);
                        cmd.Parameters.AddWithValue("@DistributionDate", distribution.DistributionDate);
                        cmd.Parameters.AddWithValue("@LoggedByUserId", distribution.LoggedByUserId);
                        cmd.ExecuteNonQuery();
                    }

                    tx.Commit();
                }
                catch (InsufficientStockException)
                {
                    throw;
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        public List<Distribution> GetRecent(int count)
        {
            var distributions = new List<Distribution>();
            using (var conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand(
                @"SELECT TOP (@Count) dist.DistributionId, dist.ItemId, i.Name AS ItemName,
                         dist.Quantity, dist.SchoolId, s.Name AS SchoolName, dist.DistributionDate, dist.LoggedByUserId
                  FROM Distributions dist
                  JOIN Items i ON i.ItemId = dist.ItemId
                  JOIN Schools s ON s.SchoolId = dist.SchoolId
                  ORDER BY dist.DistributionDate DESC", conn))
            {
                cmd.Parameters.AddWithValue("@Count", count);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read()) distributions.Add(ReadDistribution(reader));
                }
            }
            return distributions;
        }

        public int CountThisMonth()
        {
            using (var conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand(
                @"SELECT COUNT(1) FROM Distributions
                  WHERE YEAR(DistributionDate) = YEAR(SYSUTCDATETIME()) AND MONTH(DistributionDate) = MONTH(SYSUTCDATETIME())", conn))
            {
                return (int)cmd.ExecuteScalar();
            }
        }

        /// <summary>Total quantity distributed per category, optionally restricted to a date range — feeds the Reports screen.</summary>
        public Dictionary<string, int> GetTotalsByCategory(DateTime? from = null, DateTime? to = null)
        {
            var totals = new Dictionary<string, int>();
            using (var conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand(
                @"SELECT c.Name, SUM(dist.Quantity) AS Total
                  FROM Distributions dist
                  JOIN Items i ON i.ItemId = dist.ItemId
                  JOIN Categories c ON c.CategoryId = i.CategoryId
                  WHERE (@From IS NULL OR dist.DistributionDate >= @From)
                    AND (@To IS NULL OR dist.DistributionDate < @To)
                  GROUP BY c.Name ORDER BY c.Name", conn))
            {
                cmd.Parameters.AddWithValue("@From", (object)from ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@To", (object)to ?? DBNull.Value);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        totals[reader["Name"].ToString()] = (int)reader["Total"];
                }
            }
            return totals;
        }

        private static Distribution ReadDistribution(SqlDataReader reader) => new Distribution
        {
            DistributionId = (int)reader["DistributionId"],
            ItemId = (int)reader["ItemId"],
            ItemName = reader["ItemName"].ToString(),
            Quantity = (int)reader["Quantity"],
            SchoolId = (int)reader["SchoolId"],
            SchoolName = reader["SchoolName"].ToString(),
            DistributionDate = (DateTime)reader["DistributionDate"],
            LoggedByUserId = (int)reader["LoggedByUserId"]
        };
    }
}
