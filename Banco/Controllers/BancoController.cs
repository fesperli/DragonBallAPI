using Banco.Models;
using Banco.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static System.Net.WebRequestMethods;

namespace Banco.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BancoController : ControllerBase
    {
        private readonly BancoService _service;
        public BancoController(BancoService service)
        {
            _service = service;
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCharacterById(int id, [FromQuery] string url = "https://dragonball-api.com/api/characters/")
        {
            var characterAPI =  await _service.GetCharacterById(id, url);

            var character = new Character
            {
                Id = characterAPI.Id,
                Name = characterAPI.Name,
                Ki = characterAPI.Ki,
                Race = characterAPI.Race,
                MaxKi = characterAPI.MaxKi,
                Gender = characterAPI.Gender
            };

            await _service.SaveBD(character);

            return Ok(character);
        }
    }
}
