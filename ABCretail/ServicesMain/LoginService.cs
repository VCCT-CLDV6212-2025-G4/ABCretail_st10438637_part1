using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using ABCretail.Data;
using ABCretail.Models;

namespace ABCretail.Services
{
    public class LoginService
    {
        private readonly SqlDBcontext _db;

        public LoginService(SqlDBcontext db)
        {
            _db = db;
        }

        
        ///returns LoginResult if username/password are valid, otherwise null
        public async Task<LoginResult?> ValidateUserAsync(string username, string password)
        {
            using var conn = _db.CreateConnection();

            const string sql = @"
                SELECT UserId, Username, Role
                FROM Users
                WHERE Username = @Username AND PasswordHash = @Password;";

            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Username", username);
            cmd.Parameters.AddWithValue("@Password", password);  

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new LoginResult
                {
                    UserId = reader.GetInt32(0),
                    Username = reader.GetString(1),
                    Role = reader.GetString(2)
                };
            }

            return null; 
        }
    }
}
