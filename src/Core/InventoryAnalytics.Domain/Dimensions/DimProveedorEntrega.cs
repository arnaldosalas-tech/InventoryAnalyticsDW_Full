namespace InventoryAnalytics.Domain.Dimensions;

public class DimProveedorEntrega
{
    public int ProveedorEntregaKey { get; set; }
    public int? ProveedorKey { get; set; }
    public string? MetodoEntrega { get; set; }
    public int? TiempoEntregaDias { get; set; }
    public string? CondicionesEntrega { get; set; }
    public DateTime FechaCreacionDW { get; set; }
}