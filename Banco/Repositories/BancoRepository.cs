using Banco.Data;
using Banco.Models;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Reflection.PortableExecutable;

namespace Banco.Repositories
{
    public class BancoRepository
    {
        private readonly SqlConnection _connection;

        public BancoRepository(ConnectionDB connection)
        {
            _connection = connection.GetConnection();
        }

        public async Task<int> InsertCharacterAsync(Character character)
        {
            var sql = @"INSERT INTO Characters (Id, Name, Ki, Race, MaxKi, Gender) 
            OUTPUT INSERTED.Id 
            VALUES (@Id, @Name, @Ki, @Race, @MaxKi, @Gender)";
            return await _connection.ExecuteScalarAsync<int>(sql, character);
        }

        public async Task<Character?> GetCharacterByIdAsync(int id, Character character)
        {
            InsertCharacterAsync(character);
            var sql = "SELECT * FROM Characters WHERE Id = @Id";
            return await _connection.QueryFirstOrDefaultAsync<Character>("SELECT * FROM Characters WHERE Id = @Id", new { Id = id });
        }
    }
}
