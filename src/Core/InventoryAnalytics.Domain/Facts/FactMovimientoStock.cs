namespace InventoryAnalytics.Domain.Facts;

public class FactMovimientoStock
{
    public int MovimientoStockKey { get; set; }
    public int FechaKey { get; set; }
    public int ProductoKey { get; set; }
    public int AlmacenKey { get; set; }
    public string? TipoMovimiento { get; set; }
    public decimal? Cantidad { get; set; }
    public decimal? CostoUnitario { get; set; }
    public decimal? ValorMovimiento { get; set; }
    public string? DocumentoRef { get; set; }
}