using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Lab08_JhostinYgauno.Models;

namespace MiProyectoWeb.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly LinqexampleContext _context;

        public OrdersController(LinqexampleContext context)
        {
            _context = context;
        }
        
        [HttpGet("details")]
        public async Task<ActionResult<IEnumerable<object>>> GetOrderDetails([FromQuery] int orderId)
        {
            if (orderId <= 0)
                return BadRequest("Debe ingresar un OrderId válido.");

            // LINQ → obtener productos y cantidades de la orden especificada
            var detalles = await _context.Orderdetails
                .Where(d => d.Orderid == orderId)
                .Select(d => new
                {
                    Producto = d.Product.Name,
                    Cantidad = d.Quantity
                })
                .ToListAsync();

            if (detalles.Count == 0)
                return NotFound($"No se encontraron productos para la orden con ID {orderId}.");

            return Ok(detalles);
        }
    }
}