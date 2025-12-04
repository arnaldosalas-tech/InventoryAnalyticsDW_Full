namespace InventoryAnalytics.Domain.Facts;

public class FactInventarioHistorico
{
    public int InventarioHistoricoKey { get; set; }
    public int FechaKey { get; set; }
    public int ProductoKey { get; set; }
    public int AlmacenKey { get; set; }
    public decimal? Stock { get; set; }
    public decimal? CostoUnitario { get; set; }
    public decimal? ValorInventario { get; set; }
}