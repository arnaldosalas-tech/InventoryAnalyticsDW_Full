namespace InventoryAnalytics.Domain.Dimensions;

public class DimCategoria
{
    public int CategoriaKey { get; set; }
    public int? CategoriaIdOrigen { get; set; }
    public string? NombreCategoria { get; set; }
    public string? SubCategoria { get; set; }
    public DateTime FechaCreacionDW { get; set; }
}