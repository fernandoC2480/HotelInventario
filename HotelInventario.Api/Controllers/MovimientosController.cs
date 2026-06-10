using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HotelInventario.Api.Data;
using HotelInventario.Api.Models;

namespace HotelInventario.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MovimientosController : ControllerBase
    {
        private readonly InventarioContext _context;
        private readonly ILogger<MovimientosController> _logger;

        public MovimientosController(InventarioContext context, ILogger<MovimientosController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/movimientos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MovimientoInventario>>> GetMovimientos()
        {
            var movimientos = await _context.MovimientosInventario
                .Include(m => m.Producto)
                .OrderByDescending(m => m.Fecha)
                .ToListAsync();
            return Ok(movimientos);
        }

        // GET: api/movimientos/producto/{productoId}
        [HttpGet("producto/{productoId}")]
        public async Task<ActionResult<IEnumerable<MovimientoInventario>>> GetMovimientosPorProducto(int productoId)
        {
            var movimientos = await _context.MovimientosInventario
                .Where(m => m.ProductoId == productoId)
                .Include(m => m.Producto)
                .OrderByDescending(m => m.Fecha)
                .ToListAsync();

            return Ok(movimientos);
        }

        // POST: api/movimientos/registrar-salida
        [HttpPost("registrar-salida")]
        public async Task<IActionResult> RegistrarSalida([FromBody] MovimientoRequest request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var producto = await _context.Productos.FindAsync(request.ProductoId);
                if (producto == null)
                    return NotFound("Producto no encontrado");

                if (producto.StockActual < request.Cantidad)
                    return BadRequest($"Stock insuficiente. Stock actual: {producto.StockActual}");

                // Registrar movimiento de salida
                var movimiento = new MovimientoInventario
                {
                    ProductoId = request.ProductoId,
                    TipoMovimiento = TipoMovimiento.Salida,
                    Cantidad = request.Cantidad,
                    Motivo = request.Motivo,
                    Observacion = request.Observacion,
                    UsuarioRegistro = request.UsuarioRegistro,
                    AreaSolicitante = request.AreaSolicitante
                };

                _context.MovimientosInventario.Add(movimiento);

                // Actualizar stock
                producto.StockActual -= request.Cantidad;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                _logger.LogInformation("Salida registrada: {Cantidad} unidades del producto ID {ProductoId}",
                    request.Cantidad, request.ProductoId);

                // Verificar si llegó a stock bajo
                if (producto.StockActual <= producto.PuntoPedido)
                {
                    _logger.LogWarning("⚠️ ALERTA: Producto {ProductoNombre} tiene stock bajo ({StockActual} < {PuntoPedido})",
                        producto.Nombre, producto.StockActual, producto.PuntoPedido);
                }

                return Ok(new { mensaje = "Salida registrada exitosamente", stockActual = producto.StockActual });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Error al registrar salida");
                return StatusCode(500, "Error interno al procesar la solicitud");
            }
        }

        // POST: api/movimientos/registrar-entrada
        [HttpPost("registrar-entrada")]
        public async Task<IActionResult> RegistrarEntrada([FromBody] MovimientoRequest request)
        {
            var producto = await _context.Productos.FindAsync(request.ProductoId);
            if (producto == null)
                return NotFound("Producto no encontrado");

            var movimiento = new MovimientoInventario
            {
                ProductoId = request.ProductoId,
                TipoMovimiento = TipoMovimiento.Entrada,
                Cantidad = request.Cantidad,
                Motivo = request.Motivo,
                Observacion = request.Observacion,
                UsuarioRegistro = request.UsuarioRegistro,
                AreaSolicitante = request.AreaSolicitante
            };

            _context.MovimientosInventario.Add(movimiento);
            producto.StockActual += request.Cantidad;

            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Entrada registrada exitosamente", stockActual = producto.StockActual });
        }
    }

    public class MovimientoRequest
    {
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
        public MotivoMovimiento Motivo { get; set; }
        public string Observacion { get; set; } = string.Empty;
        public string UsuarioRegistro { get; set; } = "admin";
        public string AreaSolicitante { get; set; } = string.Empty;
    }
}