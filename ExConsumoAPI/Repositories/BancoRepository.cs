using Dapper;
using ExConsumoAPI.Data;
using ExConsumoAPI.Models;
using Microsoft.Data.SqlClient;
using System.Reflection.PortableExecutable;

namespace ExConsumoAPI.Repositories
{
    public class BancoRepository
    {
        private readonly SqlConnection _connection;

        public BancoRepository(ConnectionDB connection)
        {
            _connection = connection.GetConnection();
        }

        public async Task InsertCharacterAsync(Character character)
        {
            var sql = @"INSERT INTO CharacterDB (Id, Name, Ki, Race, MaxKi, Gender) 
            VALUES (@Id, @Name, @Ki, @Race, @MaxKi, @Gender)";
            await _connection.ExecuteAsync(sql, new {character.Id, character.Name, character.Ki, character.Race, character.MaxKi, character.Gender});
        }

        public async Task<Character?> GetCharacterByIdAsync(int id, Character character)
        {
            InsertCharacterAsync(character);
            var sql = "SELECT * FROM Characters WHERE Id = @Id";
            return await _connection.QueryFirstOrDefaultAsync<Character>("SELECT * FROM Characters WHERE Id = @Id", new { Id = id });
        }
    }
}
