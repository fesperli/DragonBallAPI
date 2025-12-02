using ExConsumoAPI.Models;
using System.Text.Json;
using ExConsumoAPI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ExConsumoAPI.Services;
using ExConsumoAPI.Repositories;

namespace ExConsumoAPI.Services
{
    public class DBService
    {
        private readonly HttpClient _client;
        private readonly BancoRepository _repository;
        private readonly JsonSerializerOptions _options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        public DBService(HttpClient client, BancoRepository repository)
        {
            _client = client;
            _repository = repository;
        }

        public async Task<Character?> GetCharacters(int id)
        {
            string url = $"https://dragonball-api.com/api/characters/{id}";
            var response = await _client.GetAsync(url);

            if (response is null)
            {
                return null;
            }
            var dbjson = await response.Content.ReadAsStringAsync();
            var character = JsonSerializer.Deserialize<Character>(dbjson, _options);

            await _repository.InsertCharacterAsync(character);

            return character;
        }
    }
}
