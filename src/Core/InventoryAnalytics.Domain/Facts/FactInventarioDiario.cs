namespace InventoryAnalytics.Domain.Facts;

public class FactInventarioDiario
{
    public int InventarioDiarioKey { get; set; }
    public int FechaKey { get; set; }
    public int ProductoKey { get; set; }
    public int AlmacenKey { get; set; }
    public decimal? StockInicial { get; set; }
    public decimal? Entradas { get; set; }
    public decimal? Salidas { get; set; }
    public decimal? StockFinal { get; set; }
    public decimal? CostoUnitario { get; set; }
    public decimal? ValorInventario { get; set; }
}