using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelInventario.Api.Models
{
    public enum CategoriaProducto
    {
        Alimentos,
        Bebidas,
        Limpieza,
        Lavanderia,
        Amenidades
    }

    public class Producto
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        public CategoriaProducto Categoria { get; set; }

        [Required]
        public int StockActual { get; set; }

        [Required]
        public int StockMinimo { get; set; }

        [Required]
        public int StockMaximo { get; set; }

        [Required]
        public int PuntoPedido { get; set; }

        [MaxLength(10)]
        public string UnidadMedida { get; set; } = "unidad";

        [Column(TypeName = "decimal(10,2)")]
        public decimal CostoUnitario { get; set; }

        public int? ProveedorId { get; set; }

        public DateTime? FechaVencimiento { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        public virtual ICollection<MovimientoInventario> Movimientos { get; set; } = new List<MovimientoInventario>();
    }
}