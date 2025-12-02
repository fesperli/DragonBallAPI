using Banco.Models;
using Banco.Repositories;
using ExConsumoAPI.Models;
using System.Text.Json;

namespace Banco.Services
{
    public class BancoService
    {
        private readonly HttpClient _client;
        private readonly BancoRepository _repository;
        private readonly JsonSerializerOptions _options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        public BancoService(HttpClient client, BancoRepository repository)
        {
            _client = client;
            _repository = repository;
        }

        public async Task<Character?> GetCharacterById(int id, string url)
        {
            var response = await _client.GetAsync($"{url}{id}");
            if (response is null)
            {
                return null;
            }
            var dbjson = await response.Content.ReadAsStringAsync();
             return JsonSerializer.Deserialize<Character>(dbjson, _options);
            
        }
        public async Task<int> SaveBD (Character character)
        {
            return await _repository.InsertCharacterAsync(character);
        }
    }
}
