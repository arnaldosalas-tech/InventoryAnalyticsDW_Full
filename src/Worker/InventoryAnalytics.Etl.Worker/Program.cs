using InventoryAnalytics.Application.Interfaces;
using InventoryAnalytics.Application.Services;
using InventoryAnalytics.Persistence.Data;
using InventoryAnalytics.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateDefaultBuilder(args)
    .ConfigureAppConfiguration((context, config) =>
    {
        config.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
    })
    .ConfigureServices((context, services) =>
    {
        var connectionString = context.Configuration.GetConnectionString("DWInventario")
                               ?? "Server=.;Database=DWInventario;Trusted_Connection=True;TrustServerCertificate=True;";

        services.AddDbContext<InventoryDwhContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<GenericRepository>();
        services.AddScoped<IEtlService, EtlService>();
    });

var host = builder.Build();

using var scope = host.Services.CreateScope();
var etl = scope.ServiceProvider.GetRequiredService<IEtlService>();

await etl.RunFullProcessAsync();