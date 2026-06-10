using Microsoft.EntityFrameworkCore;
using HotelInventario.Api.Data;
using HotelInventario.Api.Models;

namespace HotelInventario.Api.Services
{
    public class InventarioService : IInventarioService
    {
        private readonly InventarioContext _context;
        private readonly ILogger<InventarioService> _logger;
        private readonly IEventPublisher _eventPublisher;

        public InventarioService(
            InventarioContext context,
            ILogger<InventarioService> logger,
            IEventPublisher eventPublisher)
        {
            _context = context;
            _logger = logger;
            _eventPublisher = eventPublisher;
        }

        public async Task<bool> ValidarStockDisponible(int productoId, int cantidadRequerida)
        {
            var producto = await _context.Productos.FindAsync(productoId);
            if (producto == null)
                return false;

            return producto.StockActual >= cantidadRequerida;
        }

        public async Task<IEnumerable<Producto>> ObtenerProductosConStockBajo()
        {
            return await _context.Productos
                .Where(p => p.StockActual <= p.PuntoPedido)
                .ToListAsync();
        }

        public async Task<int> CalcularRotacionInventario(int productoId, int dias)
        {
            var fechaLimite = DateTime.UtcNow.AddDays(-dias);

            var salidas = await _context.MovimientosInventario
                .Where(m => m.ProductoId == productoId &&
                           m.TipoMovimiento == TipoMovimiento.Salida &&
                           m.Fecha >= fechaLimite)
                .SumAsync(m => m.Cantidad);

            var producto = await _context.Productos.FindAsync(productoId);
            if (producto == null || producto.StockActual == 0)
                return 0;

            // Rotación = total salidas / stock promedio
            return salidas / (producto.StockActual / 10); // Simplificado
        }

        public async Task RegistrarAlertaStockBajo(Producto producto)
        {
            var evento = new Evento
            {
                Tipo = producto.StockActual <= producto.StockMinimo ? TipoEvento.StockCritico : TipoEvento.StockBajo,
                Payload = $"{{\"productoId\": {producto.Id}, \"nombre\": \"{producto.Nombre}\", \"stockActual\": {producto.StockActual}}}",
                Procesado = false
            };

            _context.Eventos.Add(evento);
            await _context.SaveChangesAsync();

            await _eventPublisher.PublicarEvento(evento);

            _logger.LogWarning("Evento de stock bajo publicado para producto: {ProductoNombre}", producto.Nombre);
        }
    }
}