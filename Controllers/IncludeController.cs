using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Lab08_JhostinYgauno.Models;

namespace Lab08_JhostinYgauno.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class IncludeController : ControllerBase
    {
        private readonly LinqexampleContext _context;

        public IncludeController(LinqexampleContext context)
        {
            _context = context;
        }
        
        [HttpGet("Ejercicio-Include")]
        public IActionResult GetOrdersWithDetails()
        {
            var ordersWithDetails = _context.Orders
                .Include(order => order.Orderdetails)             
                .ThenInclude(orderDetail => orderDetail.Product)    
                .AsNoTracking()                                     
                .Select(order => new OrderDetailsDto
                {
                    OrderId = order.Orderid,
                    OrderDate = order.Orderdate,
                    Products = order.Orderdetails
                        .Select(od => new ProductDto
                        {
                            ProductName = od.Product.Name,
                            Quantity = od.Quantity,
                            Price = od.Product.Price
                        }).ToList()
                })
                .ToList();

            return Ok(ordersWithDetails);
        }
    }
}