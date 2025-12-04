namespace InventoryAnalytics.Domain.Dimensions;

public class DimFecha
{
    public int FechaKey { get; set; }
    public DateTime Fecha { get; set; }
    public int Anio { get; set; }
    public int Mes { get; set; }
    public int Dia { get; set; }
    public string? NombreMes { get; set; }
    public int? Trimestre { get; set; }
    public int? SemanaAnio { get; set; }
    public string? NombreDia { get; set; }
    public bool? EsFinDeSemana { get; set; }
}