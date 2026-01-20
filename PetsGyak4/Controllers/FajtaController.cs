using Microsoft.AspNetCore.Mvc;
using PetsGyak4.Models;

[ApiController]
[Route("[controller]")]
public class FajtaController : ControllerBase
{
    private readonly PetsContext _context;

    public FajtaController(PetsContext context)
    {
        _context = context;
    }

    [HttpGet("GetAll")]
    public IActionResult GetAll()
    {
        try
        {
            return Ok(_context.Fajtas.ToList());
        }
        catch (Exception ex)
        {
            return BadRequest(new List<Fajta>
            {
                new Fajta { Id = -1, Megnevezes = ex.Message }
            });
        }
    }
}
