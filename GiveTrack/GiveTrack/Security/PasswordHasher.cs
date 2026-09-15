using BCrypt.Net;

namespace GiveTrack.Security
{
    /// <summary>
    /// Thin wrapper around BCrypt.Net-Next so callers never import the library directly.
    /// </summary>
    public static class PasswordHasher
    {
        public static string Hash(string plainTextPassword)
        {
            return BCrypt.Net.BCrypt.HashPassword(plainTextPassword, workFactor: 11);
        }

        public static bool Verify(string plainTextPassword, string storedHash)
        {
            return BCrypt.Net.BCrypt.Verify(plainTextPassword, storedHash);
        }
    }
}
