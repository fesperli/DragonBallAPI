using ExConsumoAPI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ExConsumoAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DBController : ControllerBase
    {
        private DBService _dragonservice;

        public DBController(DBService dragonservice)
        {
            _dragonservice = dragonservice;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCharacterByID(int id)
        {
            var character = await _dragonservice.GetCharacters(id);
            if (character is null)
            {
                return NotFound();
            }
           
            return Ok(character);
        }
        
    }
}
