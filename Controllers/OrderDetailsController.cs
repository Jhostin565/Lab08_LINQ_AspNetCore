using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Lab08_JhostinYgauno.Models;

namespace TuProyecto.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderDetailsController : ControllerBase
    {
        private readonly LinqexampleContext _context;

        public OrderDetailsController(LinqexampleContext context)
        {
            _context = context;
        }

        // GET: api/orderdetails/1/total
        [HttpGet("{orderId}/total")]
        public async Task<IActionResult> GetTotalQuantity(int orderId)
        {
            // LINQ: suma la cantidad total de productos en la orden específica
            var totalCantidad = await _context.Orderdetails
                .Where(o => o.Orderid == orderId)
                .Select(o => o.Quantity)
                .SumAsync();

            return Ok(totalCantidad);
        }
    }
}