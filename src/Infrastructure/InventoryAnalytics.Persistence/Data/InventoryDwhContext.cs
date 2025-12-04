using Microsoft.EntityFrameworkCore;
using InventoryAnalytics.Domain.Dimensions;
using InventoryAnalytics.Domain.Facts;

namespace InventoryAnalytics.Persistence.Data;

public class InventoryDwhContext : DbContext
{
    public InventoryDwhContext(DbContextOptions<InventoryDwhContext> options) : base(options)
    {
    }

    public DbSet<DimAlmacen> DimAlmacenes => Set<DimAlmacen>();
    public DbSet<DimCategoria> DimCategorias => Set<DimCategoria>();
    public DbSet<DimFecha> DimFechas => Set<DimFecha>();
    public DbSet<DimProducto> DimProductos => Set<DimProducto>();
    public DbSet<DimProveedor> DimProveedores => Set<DimProveedor>();
    public DbSet<DimProveedorEntrega> DimProveedoresEntrega => Set<DimProveedorEntrega>();
    public DbSet<DimSupplierCategory> DimSupplierCategories => Set<DimSupplierCategory>();

    public DbSet<FactInventarioDiario> FactInventarioDiarios => Set<FactInventarioDiario>();
    public DbSet<FactInventarioHistorico> FactInventarioHistoricos => Set<FactInventarioHistorico>();
    public DbSet<FactMovimientoStock> FactMovimientoStocks => Set<FactMovimientoStock>();
    public DbSet<FactVentas> FactVentas => Set<FactVentas>();
    public DbSet<FactEntregasProveedor> FactEntregasProveedores => Set<FactEntregasProveedor>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DimAlmacen>().ToTable("DimAlmacen", "Dimensiones");
        modelBuilder.Entity<DimCategoria>().ToTable("DimCategoria", "Dimensiones");
        modelBuilder.Entity<DimFecha>().ToTable("DimFecha", "Dimensiones");
        modelBuilder.Entity<DimProducto>().ToTable("DimProducto", "Dimensiones");
        modelBuilder.Entity<DimProveedor>().ToTable("DimProveedor", "Dimensiones");
        modelBuilder.Entity<DimProveedorEntrega>().ToTable("DimProveedorEntrega", "Dimensiones");
        modelBuilder.Entity<DimSupplierCategory>().ToTable("DimSupplierCategory", "Dimensiones");

        modelBuilder.Entity<FactInventarioDiario>().ToTable("FactInventarioDiario", "Facts");
        modelBuilder.Entity<FactInventarioHistorico>().ToTable("FactInventarioHistorico", "Facts");
        modelBuilder.Entity<FactMovimientoStock>().ToTable("FactMovimientoStock", "Facts");
        modelBuilder.Entity<FactVentas>().ToTable("FactVentas", "Facts");
        modelBuilder.Entity<FactEntregasProveedor>().ToTable("FactEntregasProveedor", "Facts");
    }
}