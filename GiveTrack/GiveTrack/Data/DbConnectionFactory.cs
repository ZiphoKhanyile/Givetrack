using System.Configuration;
using System.Data.SqlClient;

namespace GiveTrack.Data
{
    /// <summary>
    /// Single place that knows how to open a connection to the GiveTrack database.
    /// Every repository goes through here so the connection string only lives in one spot.
    /// </summary>
    internal static class DbConnectionFactory
    {
        private static string ConnectionString =>
            ConfigurationManager.ConnectionStrings["GiveTrackDb"].ConnectionString;

        public static SqlConnection Create()
        {
            var connection = new SqlConnection(ConnectionString);
            connection.Open();
            return connection;
        }
    }
}
