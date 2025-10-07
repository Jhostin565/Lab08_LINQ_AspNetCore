using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Lab08_JhostinYgauno.Models;

namespace MiProyectoWeb.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly LinqexampleContext _context;

        public ProductsController(LinqexampleContext context)
        {
            _context = context;
        }

        // ✅ GET api/products/filter?minPrice=20
        [HttpGet("filter")]
        public async Task<ActionResult<IEnumerable<Product>>> GetProductsByMinPrice([FromQuery] decimal minPrice)
        {
            if (minPrice <= 0)
                return BadRequest("El valor del precio debe ser mayor a 0.");

            // LINQ → obtener productos con precio mayor al valor ingresado
            var productos = await _context.Products
                .Where(p => p.Price > minPrice)
                .ToListAsync();

            if (productos.Count == 0)
                return NotFound($"No se encontraron productos con precio mayor a {minPrice}.");

            return Ok(productos);
        }
    }
}