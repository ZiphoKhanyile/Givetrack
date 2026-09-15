using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using GiveTrack.Models;
using GiveTrack.Security;

namespace GiveTrack.Data
{
    public class UserRepository
    {
        /// <summary>
        /// Looks up the user by username and verifies the password with BCrypt.
        /// Returns null on any failure (unknown username, wrong password, inactive account)
        /// — callers should show one generic "invalid username or password" message either way.
        /// </summary>
        public User Authenticate(string username, string plainTextPassword)
        {
            using (var conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand(
                @"SELECT UserId, EmployeeNumber, Username, PasswordHash, Role, FullName, Email, Phone, IsActive, CreatedAt
                  FROM Users WHERE Username = @Username AND IsActive = 1", conn))
            {
                cmd.Parameters.AddWithValue("@Username", username);
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read()) return null;

                    var storedHash = reader["PasswordHash"].ToString();
                    if (!PasswordHasher.Verify(plainTextPassword, storedHash)) return null;

                    return ReadUser(reader);
                }
            }
        }

        public bool UsernameExists(string username)
        {
            using (var conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand("SELECT COUNT(1) FROM Users WHERE Username = @Username", conn))
            {
                cmd.Parameters.AddWithValue("@Username", username);
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        public List<User> GetAll()
        {
            var users = new List<User>();
            using (var conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand(
                @"SELECT UserId, EmployeeNumber, Username, Role, FullName, Email, Phone, IsActive, CreatedAt
                  FROM Users ORDER BY FullName", conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read()) users.Add(ReadUser(reader, includePasswordHash: false));
            }
            return users;
        }

        /// <summary>
        /// Inserts a new employee and assigns them a generated employee number (EMP-0001, EMP-0002, ...)
        /// based on their new UserId. Done as insert-then-update in one transaction: the column is
        /// NOT NULL/UNIQUE, so the row is inserted with a temporary unique placeholder first, then
        /// updated to the real number once the identity value is known.
        /// </summary>
        public string Add(User user, string plainTextPassword)
        {
            using (var conn = DbConnectionFactory.Create())
            using (var tx = conn.BeginTransaction())
            {
                try
                {
                    int newUserId;
                    using (var cmd = new SqlCommand(
                        @"INSERT INTO Users (EmployeeNumber, Username, PasswordHash, Role, FullName, Email, Phone, IsActive, CreatedAt)
                          OUTPUT INSERTED.UserId
                          VALUES (@TempEmployeeNumber, @Username, @PasswordHash, @Role, @FullName, @Email, @Phone, 1, SYSUTCDATETIME())", conn, tx))
                    {
                        cmd.Parameters.AddWithValue("@TempEmployeeNumber", "TEMP-" + Guid.NewGuid().ToString("N").Substring(0, 16));
                        cmd.Parameters.AddWithValue("@Username", user.Username);
                        cmd.Parameters.AddWithValue("@PasswordHash", PasswordHasher.Hash(plainTextPassword));
                        cmd.Parameters.AddWithValue("@Role", user.Role);
                        cmd.Parameters.AddWithValue("@FullName", user.FullName);
                        cmd.Parameters.AddWithValue("@Email", user.Email);
                        cmd.Parameters.AddWithValue("@Phone", user.Phone);
                        newUserId = (int)cmd.ExecuteScalar();
                    }

                    string employeeNumber = "EMP-" + newUserId.ToString("D4");
                    using (var cmd = new SqlCommand(
                        "UPDATE Users SET EmployeeNumber = @EmployeeNumber WHERE UserId = @UserId", conn, tx))
                    {
                        cmd.Parameters.AddWithValue("@EmployeeNumber", employeeNumber);
                        cmd.Parameters.AddWithValue("@UserId", newUserId);
                        cmd.ExecuteNonQuery();
                    }

                    tx.Commit();
                    return employeeNumber;
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        /// <summary>Updates full name, role, email and phone — username, password and employee number are fixed once created.</summary>
        public void Update(int userId, string fullName, string role, string email, string phone)
        {
            using (var conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand(
                @"UPDATE Users SET FullName = @FullName, Role = @Role, Email = @Email, Phone = @Phone
                  WHERE UserId = @UserId", conn))
            {
                cmd.Parameters.AddWithValue("@FullName", fullName);
                cmd.Parameters.AddWithValue("@Role", role);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Phone", phone);
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.ExecuteNonQuery();
            }
        }

        public void SetActive(int userId, bool isActive)
        {
            using (var conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand("UPDATE Users SET IsActive = @IsActive WHERE UserId = @UserId", conn))
            {
                cmd.Parameters.AddWithValue("@IsActive", isActive);
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.ExecuteNonQuery();
            }
        }

        private static User ReadUser(SqlDataReader reader, bool includePasswordHash = true) => new User
        {
            UserId = (int)reader["UserId"],
            EmployeeNumber = reader["EmployeeNumber"].ToString(),
            Username = reader["Username"].ToString(),
            PasswordHash = includePasswordHash ? reader["PasswordHash"].ToString() : null,
            Role = reader["Role"].ToString(),
            FullName = reader["FullName"].ToString(),
            Email = reader["Email"].ToString(),
            Phone = reader["Phone"].ToString(),
            IsActive = (bool)reader["IsActive"],
            CreatedAt = (DateTime)reader["CreatedAt"]
        };
    }
}
