------------------------------------------------------------
-- CREAR BASE DE DATOS (SI NO EXISTE)
------------------------------------------------------------
IF DB_ID('DWInventario') IS NULL
BEGIN
    CREATE DATABASE DWInventario;
END
GO

USE DWInventario;
GO

------------------------------------------------------------
-- SCHEMAS
------------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = 'Dimensiones')
    EXEC('CREATE SCHEMA Dimensiones');
GO

IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = 'Facts')
    EXEC('CREATE SCHEMA Facts');
GO

------------------------------------------------------------
-- DIMENSIONES
------------------------------------------------------------

IF OBJECT_ID('Dimensiones.DimAlmacen') IS NOT NULL DROP TABLE Dimensiones.DimAlmacen;
IF OBJECT_ID('Dimensiones.DimCategoria') IS NOT NULL DROP TABLE Dimensiones.DimCategoria;
IF OBJECT_ID('Dimensiones.DimFecha') IS NOT NULL DROP TABLE Dimensiones.DimFecha;
IF OBJECT_ID('Dimensiones.DimProducto') IS NOT NULL DROP TABLE Dimensiones.DimProducto;
IF OBJECT_ID('Dimensiones.DimProveedor') IS NOT NULL DROP TABLE Dimensiones.DimProveedor;
IF OBJECT_ID('Dimensiones.DimProveedorEntrega') IS NOT NULL DROP TABLE Dimensiones.DimProveedorEntrega;
IF OBJECT_ID('Dimensiones.DimSupplierCategory') IS NOT NULL DROP TABLE Dimensiones.DimSupplierCategory;
GO

------------------------------------------------------------
-- DimAlmacen
------------------------------------------------------------
CREATE TABLE Dimensiones.DimAlmacen (
    AlmacenKey        INT IDENTITY(1,1) PRIMARY KEY,
    AlmacenIdOrigen   INT            NULL,
    CodigoAlmacen     NVARCHAR(50)   NULL,
    NombreAlmacen     NVARCHAR(150)  NULL,
    Ciudad            NVARCHAR(100)  NULL,
    Region            NVARCHAR(100)  NULL,
    Pais              NVARCHAR(100)  NULL,
    TipoAlmacen       NVARCHAR(50)   NULL,
    FechaCreacionDW   DATETIME       NOT NULL DEFAULT(GETDATE())
);
GO

------------------------------------------------------------
-- DimCategoria
------------------------------------------------------------
CREATE TABLE Dimensiones.DimCategoria (
    CategoriaKey      INT IDENTITY(1,1) PRIMARY KEY,
    CategoriaIdOrigen INT            NULL,
    NombreCategoria   NVARCHAR(150)  NULL,
    SubCategoria      NVARCHAR(150)  NULL,
    FechaCreacionDW   DATETIME       NOT NULL DEFAULT(GETDATE())
);
GO

------------------------------------------------------------
-- DimFecha
------------------------------------------------------------
CREATE TABLE Dimensiones.DimFecha (
    FechaKey          INT        PRIMARY KEY,   -- formato YYYYMMDD
    Fecha             DATE       NOT NULL,
    Anio              INT        NOT NULL,
    Mes               INT        NOT NULL,
    Dia               INT        NOT NULL,
    NombreMes         NVARCHAR(20) NULL,
    Trimestre         INT          NULL,
    SemanaAnio        INT          NULL,
    NombreDia         NVARCHAR(20) NULL,
    EsFinDeSemana     BIT          NULL
);
GO

------------------------------------------------------------
-- DimProducto
------------------------------------------------------------
CREATE TABLE Dimensiones.DimProducto (
    ProductoKey       INT IDENTITY(1,1) PRIMARY KEY,
    ProductoIdOrigen  INT            NOT NULL,
    CodigoProducto    NVARCHAR(50)   NULL,
    NombreProducto    NVARCHAR(200)  NULL,
    CategoriaKey      INT            NULL,
    Marca             NVARCHAR(100)  NULL,
    UnidadMedida      NVARCHAR(50)   NULL,
    EstadoProducto    NVARCHAR(50)   NULL,
    FechaCreacionDW   DATETIME       NOT NULL DEFAULT(GETDATE())
);
GO

------------------------------------------------------------
-- DimProveedor
------------------------------------------------------------
CREATE TABLE Dimensiones.DimProveedor (
    ProveedorKey      INT IDENTITY(1,1) PRIMARY KEY,
    ProveedorIdOrigen INT            NULL,
    NombreProveedor   NVARCHAR(200)  NULL,
    RNC               NVARCHAR(50)   NULL,
    Ciudad            NVARCHAR(100)  NULL,
    Pais              NVARCHAR(100)  NULL,
    TipoProveedor     NVARCHAR(50)   NULL,
    FechaCreacionDW   DATETIME       NOT NULL DEFAULT(GETDATE())
);
GO

------------------------------------------------------------
-- DimProveedorEntrega
------------------------------------------------------------
CREATE TABLE Dimensiones.DimProveedorEntrega (
    ProveedorEntregaKey INT IDENTITY(1,1) PRIMARY KEY,
    ProveedorKey        INT            NULL,
    MetodoEntrega       NVARCHAR(100)  NULL,
    TiempoEntregaDias   INT            NULL,
    CondicionesEntrega  NVARCHAR(200)  NULL,
    FechaCreacionDW     DATETIME       NOT NULL DEFAULT(GETDATE())
);
GO

------------------------------------------------------------
-- DimSupplierCategory
------------------------------------------------------------
CREATE TABLE Dimensiones.DimSupplierCategory (
    SupplierCategoryKey INT IDENTITY(1,1) PRIMARY KEY,
    CategoriaProveedor  NVARCHAR(150) NULL,
    Descripcion         NVARCHAR(250) NULL,
    FechaCreacionDW     DATETIME      NOT NULL DEFAULT(GETDATE())
);
GO

------------------------------------------------------------
-- FACTS
------------------------------------------------------------

IF OBJECT_ID('Facts.FactInventarioDiario') IS NOT NULL DROP TABLE Facts.FactInventarioDiario;
IF OBJECT_ID('Facts.FactInventarioHistorico') IS NOT NULL DROP TABLE Facts.FactInventarioHistorico;
IF OBJECT_ID('Facts.FactMovimientoStock') IS NOT NULL DROP TABLE Facts.FactMovimientoStock;
IF OBJECT_ID('Facts.FactVentas') IS NOT NULL DROP TABLE Facts.FactVentas;
IF OBJECT_ID('Facts.FactEntregasProveedor') IS NOT NULL DROP TABLE Facts.FactEntregasProveedor;
GO

------------------------------------------------------------
-- FactInventarioDiario
------------------------------------------------------------
CREATE TABLE Facts.FactInventarioDiario (
    InventarioDiarioKey INT IDENTITY(1,1) PRIMARY KEY,
    FechaKey            INT NOT NULL,
    ProductoKey         INT NOT NULL,
    AlmacenKey          INT NOT NULL,

    StockInicial        DECIMAL(18,2) NULL,
    Entradas            DECIMAL(18,2) NULL,
    Salidas             DECIMAL(18,2) NULL,
    StockFinal          DECIMAL(18,2) NULL,
    CostoUnitario       DECIMAL(18,4) NULL,
    ValorInventario     DECIMAL(18,2) NULL,

    CONSTRAINT FK_FactInvDiario_DimFecha
        FOREIGN KEY (FechaKey) REFERENCES Dimensiones.DimFecha(FechaKey),
    CONSTRAINT FK_FactInvDiario_DimProducto
        FOREIGN KEY (ProductoKey) REFERENCES Dimensiones.DimProducto(ProductoKey),
    CONSTRAINT FK_FactInvDiario_DimAlmacen
        FOREIGN KEY (AlmacenKey) REFERENCES Dimensiones.DimAlmacen(AlmacenKey)
);
GO

------------------------------------------------------------
-- FactInventarioHistorico
------------------------------------------------------------
CREATE TABLE Facts.FactInventarioHistorico (
    InventarioHistoricoKey INT IDENTITY(1,1) PRIMARY KEY,
    FechaKey               INT NOT NULL,
    ProductoKey            INT NOT NULL,
    AlmacenKey             INT NOT NULL,

    Stock                  DECIMAL(18,2) NULL,
    CostoUnitario          DECIMAL(18,4) NULL,
    ValorInventario        DECIMAL(18,2) NULL,

    CONSTRAINT FK_FactInvHist_DimFecha
        FOREIGN KEY (FechaKey) REFERENCES Dimensiones.DimFecha(FechaKey),
    CONSTRAINT FK_FactInvHist_DimProducto
        FOREIGN KEY (ProductoKey) REFERENCES Dimensiones.DimProducto(ProductoKey),
    CONSTRAINT FK_FactInvHist_DimAlmacen
        FOREIGN KEY (AlmacenKey) REFERENCES Dimensiones.DimAlmacen(AlmacenKey)
);
GO

------------------------------------------------------------
-- FactMovimientoStock
------------------------------------------------------------
CREATE TABLE Facts.FactMovimientoStock (
    MovimientoStockKey INT IDENTITY(1,1) PRIMARY KEY,
    FechaKey           INT NOT NULL,
    ProductoKey        INT NOT NULL,
    AlmacenKey         INT NOT NULL,

    TipoMovimiento     NVARCHAR(50)  NULL,  -- Entrada/Salida/Ajuste
    Cantidad           DECIMAL(18,2) NULL,
    CostoUnitario      DECIMAL(18,4) NULL,
    ValorMovimiento    DECIMAL(18,2) NULL,
    DocumentoRef       NVARCHAR(100) NULL,

    CONSTRAINT FK_FactMov_DimFecha
        FOREIGN KEY (FechaKey) REFERENCES Dimensiones.DimFecha(FechaKey),
    CONSTRAINT FK_FactMov_DimProducto
        FOREIGN KEY (ProductoKey) REFERENCES Dimensiones.DimProducto(ProductoKey),
    CONSTRAINT FK_FactMov_DimAlmacen
        FOREIGN KEY (AlmacenKey) REFERENCES Dimensiones.DimAlmacen(AlmacenKey)
);
GO

------------------------------------------------------------
-- FactVentas
------------------------------------------------------------
CREATE TABLE Facts.FactVentas (
    VentaKey         INT IDENTITY(1,1) PRIMARY KEY,
    FechaKey         INT NOT NULL,
    ProductoKey      INT NOT NULL,
    AlmacenKey       INT NULL,  -- opcional si se vende desde almacén
    CantidadVendida  DECIMAL(18,2) NOT NULL,
    PrecioUnitario   DECIMAL(18,4) NOT NULL,
    ImporteBruto     DECIMAL(18,2) NOT NULL,
    Descuento        DECIMAL(18,2) NULL,
    ImporteNeto      DECIMAL(18,2) NOT NULL,

    CONSTRAINT FK_FactVenta_DimFecha
        FOREIGN KEY (FechaKey) REFERENCES Dimensiones.DimFecha(FechaKey),
    CONSTRAINT FK_FactVenta_DimProducto
        FOREIGN KEY (ProductoKey) REFERENCES Dimensiones.DimProducto(ProductoKey),
    CONSTRAINT FK_FactVenta_DimAlmacen
        FOREIGN KEY (AlmacenKey) REFERENCES Dimensiones.DimAlmacen(AlmacenKey)
);
GO

------------------------------------------------------------
-- FactEntregasProveedor
------------------------------------------------------------
CREATE TABLE Facts.FactEntregasProveedor (
    EntregaProveedorKey INT IDENTITY(1,1) PRIMARY KEY,
    FechaKey            INT NOT NULL,
    ProveedorKey        INT NOT NULL,
    ProductoKey         INT NOT NULL,

    CantidadEntregada   DECIMAL(18,2) NULL,
    TiempoEntregaDias   INT            NULL,
    EstadoEntrega       NVARCHAR(50)   NULL,  -- A tiempo, Retrasada, etc.

    CONSTRAINT FK_FactEntProv_DimFecha
        FOREIGN KEY (FechaKey) REFERENCES Dimensiones.DimFecha(FechaKey),
    CONSTRAINT FK_FactEntProv_DimProveedor
        FOREIGN KEY (ProveedorKey) REFERENCES Dimensiones.DimProveedor(ProveedorKey),
    CONSTRAINT FK_FactEntProv_DimProducto
        FOREIGN KEY (ProductoKey) REFERENCES Dimensiones.DimProducto(ProductoKey)
);
GO