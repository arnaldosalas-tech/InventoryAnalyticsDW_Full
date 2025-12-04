using InventoryAnalytics.Application.Interfaces;
using InventoryAnalytics.Application.Services;
using InventoryAnalytics.Persistence.Data;
using InventoryAnalytics.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Configuración DbContext
var connectionString = builder.Configuration.GetConnectionString("DWInventario")
                       ?? "Server=.;Database=DWInventario;Trusted_Connection=True;TrustServerCertificate=True;";

builder.Services.AddDbContext<InventoryDwhContext>(options =>
    options.UseSqlServer(connectionString));

// Repositorios y servicios
builder.Services.AddScoped<GenericRepository>();
builder.Services.AddScoped<IEtlService, EtlService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/health", () => Results.Ok("API InventoryAnalytics DW OK"));

app.MapPost("/etl/run", async (IEtlService etlService) =>
{
    await etlService.RunFullProcessAsync();
    return Results.Ok("Proceso ETL ejecutado correctamente.");
});

app.Run();