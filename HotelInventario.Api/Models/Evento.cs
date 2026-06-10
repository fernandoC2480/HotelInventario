using System.ComponentModel.DataAnnotations;

namespace HotelInventario.Api.Models
{
    public enum TipoEvento
    {
        StockBajo,
        StockCritico,
        ProductoVencido,
        MovimientoRegistrado
    }

    public class Evento
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public TipoEvento Tipo { get; set; }

        [Required]
        public string Payload { get; set; } = string.Empty; // JSON con datos del evento

        public DateTime Fecha { get; set; } = DateTime.UtcNow;

        public bool Procesado { get; set; } = false;

        public DateTime? ProcesadoEn { get; set; }
    }
}