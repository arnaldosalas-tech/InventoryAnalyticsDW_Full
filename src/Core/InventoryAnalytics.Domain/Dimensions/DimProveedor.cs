namespace InventoryAnalytics.Domain.Dimensions;

public class DimProveedor
{
    public int ProveedorKey { get; set; }
    public int? ProveedorIdOrigen { get; set; }
    public string? NombreProveedor { get; set; }
    public string? RNC { get; set; }
    public string? Ciudad { get; set; }
    public string? Pais { get; set; }
    public string? TipoProveedor { get; set; }
    public DateTime FechaCreacionDW { get; set; }
}