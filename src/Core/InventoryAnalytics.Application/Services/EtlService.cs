using System.Globalization;
using InventoryAnalytics.Application.Interfaces;
using InventoryAnalytics.Domain.Dimensions;
using InventoryAnalytics.Domain.Facts;
using InventoryAnalytics.Persistence.Data;
using InventoryAnalytics.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace InventoryAnalytics.Application.Services;

public class EtlService : IEtlService
{
    private readonly IConfiguration _config;
    private readonly InventoryDwhContext _db;
    private readonly GenericRepository _repo;

    public EtlService(IConfiguration config, InventoryDwhContext db, GenericRepository repo)
    {
        _config = config;
        _db = db;
        _repo = repo;
    }

    public async Task RunFullProcessAsync()
    {
        Console.WriteLine("[ETL] Iniciando proceso completo...");
        await LoadDimFechaAsync();
        await LoadDimProductoFromCsvAsync();
        await LoadFactVentasFromCsvAsync();
        Console.WriteLine("[ETL] Proceso completo finalizado.");
    }

    private async Task LoadDimFechaAsync()
    {
        if (await _db.DimFechas.AnyAsync())
        {
            Console.WriteLine("[ETL] DimFecha ya tiene datos, se omite recarga.");
            return;
        }

        var inicio = new DateTime(2023, 1, 1);
        var fin = new DateTime(2025, 12, 31);
        var cultura = CultureInfo.InvariantCulture;

        var lista = new List<DimFecha>();
        var fecha = inicio;

        while (fecha <= fin)
        {
            var fechaKey = fecha.Year * 10000 + fecha.Month * 100 + fecha.Day;

            lista.Add(new DimFecha
            {
                FechaKey = fechaKey,
                Fecha = fecha,
                Anio = fecha.Year,
                Mes = fecha.Month,
                Dia = fecha.Day,
                NombreMes = fecha.ToString("MMMM", cultura),
                Trimestre = (fecha.Month - 1) / 3 + 1,
                SemanaAnio = ISOWeek.GetWeekOfYear(fecha),
                NombreDia = fecha.ToString("dddd", cultura),
                EsFinDeSemana = fecha.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday
            });

            fecha = fecha.AddDays(1);
        }

        await _repo.AddRangeAsync(lista);
        Console.WriteLine($"[ETL] DimFecha cargada con {lista.Count} registros.");
    }

    private async Task LoadDimProductoFromCsvAsync()
    {
        if (await _db.DimProductos.AnyAsync())
        {
            Console.WriteLine("[ETL] DimProducto ya tiene datos, se omite recarga.");
            return;
        }

        var path = _config["SourceFiles:Products"] ?? "products.csv";
        if (!File.Exists(path))
        {
            Console.WriteLine($"[ETL] Archivo de productos no encontrado: {path}. Se omite carga de DimProducto.");
            return;
        }

        var lines = await File.ReadAllLinesAsync(path);
        var list = new List<DimProducto>();

        foreach (var line in lines.Skip(1))
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;

            var cols = line.Split(',');

            if (cols.Length < 5)
            {
                Console.WriteLine("[ETL] Línea inválida en products.csv, columnas insuficientes: " + line);
                continue;
            }

            if (!int.TryParse(cols[0], out var idOrigen))
            {
                Console.WriteLine("[ETL] Id de producto inválido: " + cols[0]);
                continue;
            }

            var nombre = cols[1];
            var categoriaNombre = cols[2];

            if (!decimal.TryParse(cols[3], NumberStyles.Any, CultureInfo.InvariantCulture, out var precio))
            {
                Console.WriteLine("[ETL] Precio inválido: " + cols[3]);
                continue;
            }

            int stock = 0;
            int.TryParse(cols[4], out stock);

            // Opcional: mapear categoriaNombre a DimCategoria si ya estuviera cargada
            int? categoriaKey = null;

            var dim = new DimProducto
            {
                ProductoIdOrigen = idOrigen,
                NombreProducto = nombre,
                CategoriaKey = categoriaKey,
                Marca = null,
                UnidadMedida = "UND",
                EstadoProducto = "Activo",
                FechaCreacionDW = DateTime.UtcNow
            };

            list.Add(dim);
        }

        await _repo.AddRangeAsync(list);
        Console.WriteLine($"[ETL] DimProducto cargada con {list.Count} registros.");
    }

    private async Task LoadFactVentasFromCsvAsync()
    {
        if (await _db.FactVentas.AnyAsync())
        {
            Console.WriteLine("[ETL] FactVentas ya tiene datos, se omite recarga.");
            return;
        }

        var ordersPath = _config["SourceFiles:Orders"] ?? "orders.csv";
        var detailsPath = _config["SourceFiles:OrderDetails"] ?? "order_details.csv";

        if (!File.Exists(ordersPath) || !File.Exists(detailsPath))
        {
            Console.WriteLine("[ETL] No se encontraron orders.csv u order_details.csv. Se omite carga de FactVentas.");
            return;
        }

        var ordersLines = (await File.ReadAllLinesAsync(ordersPath)).Skip(1);
        var detailsLines = (await File.ReadAllLinesAsync(detailsPath)).Skip(1);

        var orders = new Dictionary<int, (int customerId, DateTime orderDate)>();

        foreach (var line in ordersLines)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var c = line.Split(',');
            if (c.Length < 3) continue;

            if (!int.TryParse(c[0], out var orderId)) continue;
            if (!DateTime.TryParse(c[2], out var orderDate)) continue;

            int customerId = 0;
            int.TryParse(c[1], out customerId);

            orders[orderId] = (customerId, orderDate);
        }

        var productos = await _db.DimProductos.ToListAsync();
        var fechas = await _db.DimFechas.ToListAsync();

        var productKeyByOrigen = productos.ToDictionary(p => p.ProductoIdOrigen, p => p.ProductoKey);
        var dateKeyByDate = fechas.ToDictionary(f => f.Fecha.Date, f => f.FechaKey);

        var facts = new List<FactVentas>();

        foreach (var line in detailsLines)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var c = line.Split(',');
            if (c.Length < 4) continue;

            if (!int.TryParse(c[0], out var orderId)) continue;
            if (!int.TryParse(c[1], out var productId)) continue;
            if (!decimal.TryParse(c[2], NumberStyles.Any, CultureInfo.InvariantCulture, out var cantidad)) continue;
            if (!decimal.TryParse(c[3], NumberStyles.Any, CultureInfo.InvariantCulture, out var total)) continue;

            if (!orders.TryGetValue(orderId, out var ord)) continue;
            if (!productKeyByOrigen.TryGetValue(productId, out var productoKey)) continue;
            if (!dateKeyByDate.TryGetValue(ord.orderDate.Date, out var fechaKey)) continue;

            var precioUnitario = cantidad == 0 ? 0 : total / cantidad;

            var fact = new FactVentas
            {
                FechaKey = fechaKey,
                ProductoKey = productoKey,
                AlmacenKey = null,
                CantidadVendida = cantidad,
                PrecioUnitario = precioUnitario,
                ImporteBruto = total,
                Descuento = 0,
                ImporteNeto = total
            };

            facts.Add(fact);
        }

        await _repo.AddRangeAsync(facts);
        Console.WriteLine($"[ETL] FactVentas cargada con {facts.Count} registros.");
    }
}