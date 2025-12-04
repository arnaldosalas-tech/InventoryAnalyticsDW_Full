InventoryAnalytics DW - Proyecto completo de ejemplo ETL + API

Contenido:

- sql/create_dw_inventario_full.sql
  * Script COMPLETO que crea:
    - Base DWInventario
    - Schemas Dimensiones y Facts
    - TODAS las tablas DIM:
        DimAlmacen, DimCategoria, DimFecha, DimProducto,
        DimProveedor, DimProveedorEntrega, DimSupplierCategory
    - TODAS las tablas FACT:
        FactInventarioDiario, FactInventarioHistorico,
        FactMovimientoStock, FactVentas, FactEntregasProveedor

- src/Core/InventoryAnalytics.Domain
  * Entidades de las dimensiones y hechos.

- src/Core/InventoryAnalytics.Application
  * Servicio de ETL (EtlService) que:
      - Carga DimFecha (rango 2023-2025)
      - Carga DimProducto desde products.csv
      - Carga FactVentas desde orders.csv + order_details.csv

- src/Infrastructure/InventoryAnalytics.Persistence
  * DbContext (InventoryDwhContext) apuntando al esquema Dimensiones/Facts.
  * Repositorio genérico (GenericRepository).

- src/Api/InventoryAnalytics.Api
  * API mínima ASP.NET Core:
      GET /health
      POST /etl/run   -> ejecuta EtlService.RunFullProcessAsync()

- src/Worker/InventoryAnalytics.Etl.Worker
  * Aplicación de consola/worker que ejecuta el proceso ETL completo.

Pasos sugeridos:

1. Ejecutar sql/create_dw_inventario_full.sql en SQL Server.
2. Ajustar la cadena de conexión en:
   - src/Api/InventoryAnalytics.Api/appsettings.json
   - src/Worker/InventoryAnalytics.Etl.Worker/appsettings.json
3. Copiar los CSV (products.csv, orders.csv, order_details.csv) a la carpeta
   de ejecución del API o del Worker, o ajustar rutas en las keys SourceFiles.
4. Abrir los .csproj en Visual Studio 2022, restaurar paquetes NuGet
   y ejecutar:
   - la API (para probar /health y /etl/run), o
   - el Worker (para correr el ETL por consola).