namespace InventoryAnalytics.Domain.Facts;

public class FactVentas
{
    public int VentaKey { get; set; }
    public int FechaKey { get; set; }
    public int ProductoKey { get; set; }
    public int? AlmacenKey { get; set; }
    public decimal CantidadVendida { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal ImporteBruto { get; set; }
    public decimal? Descuento { get; set; }
    public decimal ImporteNeto { get; set; }
}