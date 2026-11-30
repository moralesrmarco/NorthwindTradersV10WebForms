using System.Configuration;
using System.Data.SqlClient;

namespace NorthwindTradersV10DAL.Infrastructure
{
    public class DbConnectionFactory : IDbConnectionFactory
    {
        private readonly string _connectionString;
        public DbConnectionFactory()
        {
            _connectionString = ConfigurationManager
                .ConnectionStrings["NorthwindConnection"]
                .ConnectionString;
        }
        public SqlConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}
