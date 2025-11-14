using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace ABCretail.Data
{
    public class SqlDBcontext
    {
        private readonly string _connectionString;

        public SqlDBcontext(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ABCLoginDB");
        }

        public SqlConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }

    }
}
