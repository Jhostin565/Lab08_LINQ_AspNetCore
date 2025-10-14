using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Lab08_JhostinYgauno.Models;

namespace Lab08_JhostinYgauno.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AsNoTrackingController : ControllerBase
    {
        private readonly LinqexampleContext _context;

        public AsNoTrackingController(LinqexampleContext context)
        {
            _context = context;
        }
        
        [HttpGet("Ejercicio-AsNoTracking")]
        public IActionResult GetClientOrders()
        {
            var clientOrders = _context.Clients
                .AsNoTracking() 
                .Select(client => new ClientOrderDto
                {
                    ClientName = client.Name,
                    Orders = client.Orders
                        .Select(order => new OrderDto
                        {
                            OrderId = order.Orderid,
                            OrderDate = order.Orderdate
                        }).ToList()
                })
                .ToList();

            return Ok(clientOrders);
        }
    }
}