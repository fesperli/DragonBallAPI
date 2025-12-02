using Microsoft.Data.SqlClient;
using Microsoft.Identity.Client;

namespace Banco.Data
{
    public class ConnectionDB
    {
        private readonly string _connectionString;

        public ConnectionDB(IConfiguration configuration)
        { 
            _connectionString = configuration.GetConnectionString("DefaultConnection"); 
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}
