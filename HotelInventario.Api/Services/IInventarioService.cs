using HotelInventario.Api.Models;

namespace HotelInventario.Api.Services
{
    public interface IInventarioService
    {
        Task<bool> ValidarStockDisponible(int productoId, int cantidadRequerida);
        Task<IEnumerable<Producto>> ObtenerProductosConStockBajo();
        Task<int> CalcularRotacionInventario(int productoId, int dias);
        Task RegistrarAlertaStockBajo(Producto producto);
    }
}