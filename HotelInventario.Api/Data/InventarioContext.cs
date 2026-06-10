using Microsoft.EntityFrameworkCore;
using HotelInventario.Api.Models;

namespace HotelInventario.Api.Data
{
    public class InventarioContext : DbContext
    {
        public InventarioContext(DbContextOptions<InventarioContext> options)
            : base(options)
        {
        }

        public DbSet<Producto> Productos { get; set; }
        public DbSet<MovimientoInventario> MovimientosInventario { get; set; }
        public DbSet<Evento> Eventos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Índices para mejorar rendimiento
            modelBuilder.Entity<Producto>()
                .HasIndex(p => p.Categoria);

            modelBuilder.Entity<Producto>()
                .HasIndex(p => p.StockActual);

            modelBuilder.Entity<MovimientoInventario>()
                .HasIndex(m => m.Fecha);

            modelBuilder.Entity<MovimientoInventario>()
                .HasIndex(m => m.ProductoId);

            // Seed data - Datos de ejemplo para empezar
            modelBuilder.Entity<Producto>().HasData(
                new Producto
                {
                    Id = 1,
                    Nombre = "Manzanas",
                    Categoria = CategoriaProducto.Alimentos,
                    StockActual = 45,
                    StockMinimo = 20,
                    StockMaximo = 100,
                    PuntoPedido = 30,
                    UnidadMedida = "kg",
                    CostoUnitario = 3.50m,
                    ProveedorId = 1,
                    CreatedAt = DateTime.UtcNow
                },
                new Producto
                {
                    Id = 2,
                    Nombre = "Huevos",
                    Categoria = CategoriaProducto.Alimentos,
                    StockActual = 400,
                    StockMinimo = 300,
                    StockMaximo = 800,
                    PuntoPedido = 500,
                    UnidadMedida = "unidad",
                    CostoUnitario = 0.45m,
                    ProveedorId = 1,
                    CreatedAt = DateTime.UtcNow
                },
                new Producto
                {
                    Id = 3,
                    Nombre = "Jabón líquido",
                    Categoria = CategoriaProducto.Limpieza,
                    StockActual = 25,
                    StockMinimo = 20,
                    StockMaximo = 50,
                    PuntoPedido = 35,
                    UnidadMedida = "litros",
                    CostoUnitario = 8.90m,
                    ProveedorId = 2,
                    CreatedAt = DateTime.UtcNow
                }
            );
        }
    }
}