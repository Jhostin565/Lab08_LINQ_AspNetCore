using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Lab08_JhostinYgauno.Models;

namespace Lab08_JhostinYgauno.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LinqExercisesController : ControllerBase
    {
        private readonly LinqexampleContext _context;

        public LinqExercisesController(LinqexampleContext context)
        {
            _context = context;
        }

        // ✅ Ejercicio 1: 
        [HttpGet("clientes-por-nombre")]
        public async Task<IActionResult> GetClientesPorNombre([FromQuery] string nombre)
        {
            var clientes = await _context.Clients
                .Where(c => c.Name.Contains(nombre))
                .ToListAsync();

            if (!clientes.Any())
                return NotFound($"No se encontraron clientes con nombre que contenga '{nombre}'.");

            return Ok(new
            {
                mensaje = "Ejercicio 1: Clientes por nombre",
                clientes
            });
        }

        // ✅ Ejercicio 2: 
        [HttpGet("productos-precio-mayor")]
        public async Task<IActionResult> GetProductosPrecioMayor([FromQuery] decimal precio)
        {
            var productos = await _context.Products
                .Where(p => p.Price > precio)
                .ToListAsync();

            if (!productos.Any())
                return NotFound($"No se encontraron productos con precio mayor a {precio}.");

            return Ok(new
            {
                mensaje = "Ejercicio 2: Productos con precio mayor",
                productos
            });
        }

        // ✅ Ejercicio 3: 
        [HttpGet("detalle-orden")]
        public async Task<IActionResult> GetDetalleOrden([FromQuery] int orderId)
        {
            var detalles = await _context.Orderdetails
                .Where(od => od.Orderid == orderId)
                .Include(od => od.Product)
                .Select(od => new
                {
                    NombreProducto = od.Product.Name,
                    Cantidad = od.Quantity
                })
                .ToListAsync();

            if (!detalles.Any())
                return NotFound($"No se encontraron detalles para la orden con OrderId = {orderId}.");

            return Ok(new
            {
                mensaje = $"Ejercicio 3: Detalles de la orden {orderId}",
                detalles
            });
        }

        // ✅ Ejercicio 4: 
        [HttpGet("cantidad-total-orden")]
        public async Task<IActionResult> GetCantidadTotalOrden([FromQuery] int orderId)
        {
            var totalCantidad = await _context.Orderdetails
                .Where(od => od.Orderid == orderId)
                .Select(od => od.Quantity)
                .SumAsync();

            return Ok(new
            {
                mensaje = $"Ejercicio 4: Cantidad total de productos en la orden {orderId}",
                totalCantidad
            });
        }

        // ✅ Ejercicio 5: 
        [HttpGet("producto-mas-caro")]
        public async Task<IActionResult> GetProductoMasCaro()
        {
            var productoMasCaro = await _context.Products
                .OrderByDescending(p => p.Price)
                .FirstOrDefaultAsync();

            if (productoMasCaro == null)
                return NotFound("No se encontraron productos en la base de datos.");

            return Ok(new
            {
                mensaje = "Ejercicio 5: Producto más caro",
                productoMasCaro
            });
        }

        // ✅ Ejercicio 6: 
        [HttpGet("pedidos-despues-de-fecha")]
        public async Task<IActionResult> GetPedidosDespuesDeFecha([FromQuery] DateTime fecha)
        {
            var pedidos = await _context.Orders
                .Where(o => o.Orderdate > fecha)
                .ToListAsync();

            if (!pedidos.Any())
                return NotFound($"No se encontraron pedidos después de la fecha {fecha:yyyy-MM-dd}.");

            return Ok(new
            {
                mensaje = "Ejercicio 6: Pedidos realizados después de la fecha especificada",
                pedidos
            });
        }

        // ✅ Ejercicio 7: 
        [HttpGet("promedio-precio-productos")]
        public async Task<IActionResult> GetPromedioPrecioProductos()
        {
            var promedio = await _context.Products
                .Select(p => p.Price)
                .AverageAsync();

            return Ok(new
            {
                mensaje = "Ejercicio 7: Promedio de precios de los productos",
                promedio
            });
        }

        // ✅ Ejercicio 8:
        [HttpGet("productos-sin-descripcion")]
        public async Task<IActionResult> GetProductosSinDescripcion()
        {
            var productos = await _context.Products
                .Where(p => string.IsNullOrEmpty(p.Description))
                .ToListAsync();

            if (!productos.Any())
                return NotFound("No se encontraron productos sin descripción.");

            return Ok(new
            {
                mensaje = "Ejercicio 8: Productos sin descripción",
                productos
            });
        }

        // ✅ Ejercicio 9: 
        [HttpGet("cliente-con-mas-pedidos")]
        public async Task<IActionResult> GetClienteConMasPedidos()
        {
            var clienteConMasPedidos = await _context.Orders
                .GroupBy(o => o.Clientid)
                .Select(g => new
                {
                    ClientId = g.Key,
                    CantidadPedidos = g.Count()
                })
                .OrderByDescending(g => g.CantidadPedidos)
                .FirstOrDefaultAsync();

            if (clienteConMasPedidos == null)
                return NotFound("No se encontraron pedidos en la base de datos.");

            return Ok(new
            {
                mensaje = "Ejercicio 9: Cliente con mayor número de pedidos",
                clienteConMasPedidos
            });
        }

        // ✅ Ejercicio 10: 
        [HttpGet("pedidos-detalles")]
        public async Task<IActionResult> GetPedidosConDetalles()
        {
            var pedidosConDetalles = await _context.Orders
                .Include(o => o.Orderdetails)
                    .ThenInclude(od => od.Product)
                .Select(o => new
                {
                    o.Orderid,
                    o.Orderdate,
                    Detalles = o.Orderdetails.Select(d => new
                    {
                        NombreProducto = d.Product.Name,
                        Cantidad = d.Quantity
                    }).ToList()
                })
                .ToListAsync();

            if (!pedidosConDetalles.Any())
                return NotFound("No se encontraron pedidos con detalles.");

            return Ok(new
            {
                mensaje = "Ejercicio 10: Pedidos con nombre del producto y cantidad",
                pedidosConDetalles
            });
        }

        // ✅ Ejercicio 11: 
        [HttpGet("productos-por-cliente")]
        public async Task<IActionResult> GetProductosPorCliente([FromQuery] int clientId)
        {
            var productosVendidos = await _context.Orders
                .Where(o => o.Clientid == clientId)
                .Include(o => o.Orderdetails)
                    .ThenInclude(od => od.Product)
                .SelectMany(o => o.Orderdetails)
                .Select(d => new
                {
                    NombreProducto = d.Product.Name,
                    Cantidad = d.Quantity
                })
                .ToListAsync();

            if (!productosVendidos.Any())
                return NotFound($"No se encontraron productos vendidos al cliente con ClientId = {clientId}.");

            return Ok(new
            {
                mensaje = $"Ejercicio 11: Productos vendidos al cliente {clientId}",
                productosVendidos
            });
        }

        // ✅ Ejercicio 12: 
        [HttpGet("clientes-por-producto")]
        public async Task<IActionResult> GetClientesPorProducto([FromQuery] int productId)
        {
            var clientes = await _context.Orderdetails
                .Where(od => od.Productid == productId)
                .Include(od => od.Order)
                    .ThenInclude(o => o.Client)
                .Select(od => new
                {
                    ClientId = od.Order.Client.Clientid,
                    ClientName = od.Order.Client.Name,
                    Email = od.Order.Client.Email
                })
                .Distinct()
                .ToListAsync();

            if (!clientes.Any())
                return NotFound($"No se encontraron clientes que hayan comprado el producto con ProductId = {productId}.");

            return Ok(new
            {
                mensaje = $"Ejercicio 12: Clientes que han comprado el producto {productId}",
                clientes
            });
        }
    }
}
