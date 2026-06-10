using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelInventario.Api.Models
{
    public enum TipoMovimiento
    {
        Entrada,
        Salida,
        Ajuste
    }

    public enum MotivoMovimiento
    {
        Compra,
        Consumo,
        Merma,
        Devolucion,
        AjusteInventario
    }

    public class MovimientoInventario
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ProductoId { get; set; }

        [Required]
        public TipoMovimiento TipoMovimiento { get; set; }

        [Required]
        public int Cantidad { get; set; }

        [Required]
        public MotivoMovimiento Motivo { get; set; }

        public string Observacion { get; set; } = string.Empty;

        public DateTime Fecha { get; set; } = DateTime.UtcNow;

        public string UsuarioRegistro { get; set; } = string.Empty;

        public string AreaSolicitante { get; set; } = string.Empty;

        [ForeignKey("ProductoId")]
        public virtual Producto Producto { get; set; } = null!;
    }
}