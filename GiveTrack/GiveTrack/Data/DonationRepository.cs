using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using GiveTrack.Models;

namespace GiveTrack.Data
{
    public class DonationRepository
    {
        /// <summary>
        /// Logs a donation and increments the item's stock as a single atomic transaction —
        /// either both happen or neither does, so stock counts can never drift from the log.
        /// </summary>
        public void LogDonation(Donation donation)
        {
            using (var conn = DbConnectionFactory.Create())
            using (var tx = conn.BeginTransaction())
            {
                try
                {
                    using (var cmd = new SqlCommand(
                        @"INSERT INTO Donations (DonorId, ItemId, Quantity, DonationDate, LoggedByUserId)
                          VALUES (@DonorId, @ItemId, @Quantity, @DonationDate, @LoggedByUserId)", conn, tx))
                    {
                        cmd.Parameters.AddWithValue("@DonorId", (object)donation.DonorId ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@ItemId", donation.ItemId);
                        cmd.Parameters.AddWithValue("@Quantity", donation.Quantity);
                        cmd.Parameters.AddWithValue("@DonationDate", donation.DonationDate);
                        cmd.Parameters.AddWithValue("@LoggedByUserId", donation.LoggedByUserId);
                        cmd.ExecuteNonQuery();
                    }

                    new ItemRepository().AdjustStock(conn, tx, donation.ItemId, donation.Quantity);

                    tx.Commit();
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        public List<Donation> GetRecent(int count)
        {
            var donations = new List<Donation>();
            using (var conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand(
                @"SELECT TOP (@Count) d.DonationId, d.DonorId,
                         ISNULL(don.Name, 'Anonymous') AS DonorName,
                         d.ItemId, i.Name AS ItemName, d.Quantity, d.DonationDate, d.LoggedByUserId
                  FROM Donations d
                  JOIN Items i ON i.ItemId = d.ItemId
                  LEFT JOIN Donors don ON don.DonorId = d.DonorId
                  ORDER BY d.DonationDate DESC", conn))
            {
                cmd.Parameters.AddWithValue("@Count", count);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read()) donations.Add(ReadDonation(reader));
                }
            }
            return donations;
        }

        public int CountThisMonth()
        {
            using (var conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand(
                @"SELECT COUNT(1) FROM Donations
                  WHERE YEAR(DonationDate) = YEAR(SYSUTCDATETIME()) AND MONTH(DonationDate) = MONTH(SYSUTCDATETIME())", conn))
            {
                return (int)cmd.ExecuteScalar();
            }
        }

        /// <summary>Total quantity donated per category, optionally restricted to a date range — feeds the Reports screen.</summary>
        public Dictionary<string, int> GetTotalsByCategory(DateTime? from = null, DateTime? to = null)
        {
            var totals = new Dictionary<string, int>();
            using (var conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand(
                @"SELECT c.Name, SUM(d.Quantity) AS Total
                  FROM Donations d
                  JOIN Items i ON i.ItemId = d.ItemId
                  JOIN Categories c ON c.CategoryId = i.CategoryId
                  WHERE (@From IS NULL OR d.DonationDate >= @From)
                    AND (@To IS NULL OR d.DonationDate < @To)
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

        private static Donation ReadDonation(SqlDataReader reader) => new Donation
        {
            DonationId = (int)reader["DonationId"],
            DonorId = reader["DonorId"] as int?,
            DonorName = reader["DonorName"].ToString(),
            ItemId = (int)reader["ItemId"],
            ItemName = reader["ItemName"].ToString(),
            Quantity = (int)reader["Quantity"],
            DonationDate = (DateTime)reader["DonationDate"],
            LoggedByUserId = (int)reader["LoggedByUserId"]
        };
    }
}
