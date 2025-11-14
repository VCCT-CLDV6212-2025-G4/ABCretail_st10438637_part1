using Microsoft.Data.SqlClient;
using ABCretail.Data;   

namespace ABCretail.Services   
{
    public class DatabaseHealthService
    {
        private readonly SqlDBcontext _dbContext; 

        public DatabaseHealthService(SqlDBcontext dbContext) 
        {
            _dbContext = dbContext;
        }

        public async Task<string> GetDatabaseTimeAsync()
        {
            using var conn = _dbContext.CreateConnection();
            using var cmd = new SqlCommand("SELECT SYSDATETIME()", conn);

            await conn.OpenAsync();
            var result = await cmd.ExecuteScalarAsync();

            return Convert.ToString(result);
        }
    }
}
