using MySql.Data.MySqlClient;
using System.Configuration;

namespace OrderTrack.Infrastructure
{
    public static class DBConnection
    {
        private static readonly string _connectionString = ConfigurationManager.ConnectionStrings["OrderTrackDB"].ConnectionString;

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(_connectionString);
        }
    }
}
