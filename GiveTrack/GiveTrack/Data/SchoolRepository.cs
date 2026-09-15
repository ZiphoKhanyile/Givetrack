using System.Collections.Generic;
using System.Data.SqlClient;
using GiveTrack.Models;

namespace GiveTrack.Data
{
    public class SchoolRepository
    {
        public List<School> GetAll()
        {
            var schools = new List<School>();
            using (var conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand("SELECT SchoolId, Name, Address, ContactInfo FROM Schools ORDER BY Name", conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    schools.Add(new School
                    {
                        SchoolId = (int)reader["SchoolId"],
                        Name = reader["Name"].ToString(),
                        Address = reader["Address"].ToString(),
                        ContactInfo = reader["ContactInfo"].ToString()
                    });
                }
            }
            return schools;
        }

        /// <summary>Distribution count per school, keyed by SchoolId — used to show counts on the Schools tab.</summary>
        public Dictionary<int, int> GetDistributionCounts()
        {
            var counts = new Dictionary<int, int>();
            using (var conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand("SELECT SchoolId, COUNT(*) AS DistCount FROM Distributions GROUP BY SchoolId", conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                    counts[(int)reader["SchoolId"]] = (int)reader["DistCount"];
            }
            return counts;
        }

        public void Add(string name, string address, string contactInfo)
        {
            using (var conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand(
                "INSERT INTO Schools (Name, Address, ContactInfo) VALUES (@Name, @Address, @ContactInfo)", conn))
            {
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Address", address);
                cmd.Parameters.AddWithValue("@ContactInfo", contactInfo);
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(int schoolId, string name, string address, string contactInfo)
        {
            using (var conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand(
                @"UPDATE Schools SET Name = @Name, Address = @Address, ContactInfo = @ContactInfo
                  WHERE SchoolId = @SchoolId", conn))
            {
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Address", address);
                cmd.Parameters.AddWithValue("@ContactInfo", contactInfo);
                cmd.Parameters.AddWithValue("@SchoolId", schoolId);
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int schoolId)
        {
            using (var conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand("DELETE FROM Schools WHERE SchoolId = @SchoolId", conn))
            {
                cmd.Parameters.AddWithValue("@SchoolId", schoolId);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
