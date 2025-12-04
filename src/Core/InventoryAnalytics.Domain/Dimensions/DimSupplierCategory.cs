namespace InventoryAnalytics.Domain.Dimensions;

public class DimSupplierCategory
{
    public int SupplierCategoryKey { get; set; }
    public string? CategoriaProveedor { get; set; }
    public string? Descripcion { get; set; }
    public DateTime FechaCreacionDW { get; set; }
}