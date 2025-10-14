using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Lab08_JhostinYgauno.Models;

namespace Lab08_JhostinYgauno.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientsController : ControllerBase
    {
        private readonly LinqexampleContext _context;

        public ClientsController(LinqexampleContext context)
        {
            _context = context;
        }

        // ✅ GET api/clients/filter?name=Juan
        [HttpGet("filter")]
        public async Task<ActionResult<IEnumerable<Client>>> GetClientsByName([FromQuery] string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return BadRequest("Debe ingresar un nombre para buscar.");

            // LINQ → filtrar clientes cuyo nombre comienza con el texto ingresado
            var clientes = await _context.Clients
                .Where(c => EF.Functions.ILike(c.Name, $"{name}%")) // ILIKE = no distingue mayúsculas/minúsculas
                .ToListAsync();

            if (clientes.Count == 0)
                return NotFound($"No se encontraron clientes que empiecen con '{name}'.");

            return Ok(clientes);
        }
    }
}