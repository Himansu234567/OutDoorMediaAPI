using System.Data;
using Microsoft.Data.SqlClient;

namespace OutDoorMedia.Repository.Factory
{
    public class OutDoorMediaDBConnectionFactory
        : IOutDoorMediaDBConnectionFactory   // ✅ MUST IMPLEMENT
    {
        private readonly string _connectionString;

        public OutDoorMediaDBConnectionFactory(string connectionString)
        {
            _connectionString = connectionString;
        }

        public IDbConnection GetConnection =>
            new SqlConnection(_connectionString);
    }
}
