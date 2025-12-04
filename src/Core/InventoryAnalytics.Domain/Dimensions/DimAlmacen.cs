namespace InventoryAnalytics.Domain.Dimensions;

public class DimAlmacen
{
    public int AlmacenKey { get; set; }
    public int? AlmacenIdOrigen { get; set; }
    public string? CodigoAlmacen { get; set; }
    public string? NombreAlmacen { get; set; }
    public string? Ciudad { get; set; }
    public string? Region { get; set; }
    public string? Pais { get; set; }
    public string? TipoAlmacen { get; set; }
    public DateTime FechaCreacionDW { get; set; }
}