using Microsoft.AspNetCore.Mvc;
using PetsAPI.Models;
using PetsGyak4.Models;

namespace PetsGyak4.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class GazdaController : ControllerBase
    {
        private readonly PetsContext _context;

        public GazdaController(PetsContext context)
        {
            _context = context;
        }

        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromBody] Gazda gazda)
        {
            var regi = await _context.Gazdas.FindAsync(gazda.Id);
            if (regi == null)
                return NotFound("Nincs ilyen azonosítójú gazda.");

            regi.Nev = gazda.Nev;
            regi.Tel = gazda.Tel;

            await _context.SaveChangesAsync();
            return Ok(regi);
        }

    }
}
