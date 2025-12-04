namespace InventoryAnalytics.Domain.Facts;

public class FactEntregasProveedor
{
    public int EntregaProveedorKey { get; set; }
    public int FechaKey { get; set; }
    public int ProveedorKey { get; set; }
    public int ProductoKey { get; set; }
    public decimal? CantidadEntregada { get; set; }
    public int? TiempoEntregaDias { get; set; }
    public string? EstadoEntrega { get; set; }
}