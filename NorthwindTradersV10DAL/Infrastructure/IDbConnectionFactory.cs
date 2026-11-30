using System.Data.SqlClient;

namespace NorthwindTradersV10DAL.Infrastructure
{
    public interface IDbConnectionFactory
    {
        SqlConnection CreateConnection();
    }
}
