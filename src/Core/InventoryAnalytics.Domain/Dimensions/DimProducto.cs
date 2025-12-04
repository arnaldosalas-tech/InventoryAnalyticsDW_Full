namespace InventoryAnalytics.Domain.Dimensions;

public class DimProducto
{
    public int ProductoKey { get; set; }
    public int ProductoIdOrigen { get; set; }
    public string? CodigoProducto { get; set; }
    public string? NombreProducto { get; set; }
    public int? CategoriaKey { get; set; }
    public string? Marca { get; set; }
    public string? UnidadMedida { get; set; }
    public string? EstadoProducto { get; set; }
    public DateTime FechaCreacionDW { get; set; }
}