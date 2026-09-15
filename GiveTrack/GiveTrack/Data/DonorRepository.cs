using System.Collections.Generic;
using System.Data.SqlClient;
using GiveTrack.Models;

namespace GiveTrack.Data
{
    public class DonorRepository
    {
        public List<Donor> GetAll()
        {
            var donors = new List<Donor>();
            using (var conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand("SELECT DonorId, Name, ContactInfo, IsAnonymous FROM Donors ORDER BY Name", conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    donors.Add(new Donor
                    {
                        DonorId = (int)reader["DonorId"],
                        Name = reader["Name"].ToString(),
                        ContactInfo = reader["ContactInfo"].ToString(),
                        IsAnonymous = (bool)reader["IsAnonymous"]
                    });
                }
            }
            return donors;
        }

        /// <summary>Inserts a new donor and returns its generated id.</summary>
        public int Add(string name, string contactInfo)
        {
            using (var conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand(
                @"INSERT INTO Donors (Name, ContactInfo, IsAnonymous) OUTPUT INSERTED.DonorId
                  VALUES (@Name, @ContactInfo, 0)", conn))
            {
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@ContactInfo", (object)contactInfo ?? System.DBNull.Value);
                return (int)cmd.ExecuteScalar();
            }
        }
    }
}
