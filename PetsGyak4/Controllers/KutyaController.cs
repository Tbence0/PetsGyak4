using Microsoft.AspNetCore.Mvc;
using PetsGyak4.Models;

namespace PetsGyak4.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class KutyaController : ControllerBase
    {
        private readonly PetsContext _context;

        public KutyaController(PetsContext context)
        {
            _context = context;
        }

        [HttpDelete("DelById")]
        public IActionResult Delete(int id)
        {
            try
            {
                var kutya = _context.Kutyas.Find(id);
                if (kutya == null)
                    return NotFound("Nincs ilyen azonosítójú kutya.");

                _context.Kutyas.Remove(kutya);
                _context.SaveChanges();

                return Ok("Sikeres törlés.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet("GetAllDTO")]
        public IActionResult GetAllDTO()
        {
            try
            {
                var lista = _context.Kutyas
                    .Select(k => new KutyaDTO
                    {
                        Id = k.Id,
                        Nev = k.Nev,
                        Fajta = k.Fajta.Megnevezes,
                        Eletkor = k.Eletkor,
                        GazdaNev = k.Gazda.Nev
                    }).ToList();

                return Ok(lista);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("Add")]
        public IActionResult Add([FromBody] Kutya kutya)
        {
            if (kutya == null)
                return StatusCode(406, "Nem érkezett adat.");

            try
            {
                _context.Kutyas.Add(kutya);
                _context.SaveChanges();
                return Ok(kutya);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


    }
}
