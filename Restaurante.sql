CREATE DATABASE RestauranteDB;
GO

Use RestauranteDB;
GO


-- ####################################################
--  T A B L A S
-- ####################################################

CREATE TABLE Categorias (
    CategoriaID   INT           IDENTITY(1,1) PRIMARY KEY,
    Nombre        NVARCHAR(100) NOT NULL,
    Descripcion   NVARCHAR(255) NULL,
    FechaCreacion DATETIME      DEFAULT GETDATE()
);
GO

CREATE TABLE Productos (
    ProductoID    INT            IDENTITY(1,1) PRIMARY KEY,
    CategoriaID   INT            NOT NULL,
    Nombre        NVARCHAR(150)  NOT NULL,
    Precio        DECIMAL(10,2)  NOT NULL,
    Disponible    BIT            DEFAULT 1,
    FechaCreacion DATETIME       DEFAULT GETDATE(),
    CONSTRAINT FK_Productos_Categorias FOREIGN KEY (CategoriaID)
        REFERENCES Categorias (CategoriaID)
);
GO

CREATE TABLE Pedidos (
    PedidoID      INT           IDENTITY(1,1) PRIMARY KEY,
    NumeroPedido  NVARCHAR(20)  NOT NULL UNIQUE,
    NombreCliente NVARCHAR(150) NULL,
    Telefono      NVARCHAR(20)  NULL,
    Estado        NVARCHAR(50)  DEFAULT 'Pendiente'
                                CHECK (Estado IN ('Pendiente','En Proceso','Listo','Entregado','Cancelado')),
    Total         DECIMAL(10,2) DEFAULT 0,
    FechaPedido   DATETIME      DEFAULT GETDATE()
);
GO

CREATE TABLE DetallePedido (
    DetalleID   INT            IDENTITY(1,1) PRIMARY KEY,
    PedidoID    INT            NOT NULL,
    ProductoID  INT            NOT NULL,
    Cantidad    INT            NOT NULL CHECK (Cantidad > 0),
    PrecioUni   DECIMAL(10,2)  NOT NULL,
    Subtotal    AS (Cantidad * PrecioUni) PERSISTED,
    CONSTRAINT FK_Detalle_Pedido   FOREIGN KEY (PedidoID)   REFERENCES Pedidos   (PedidoID),
    CONSTRAINT FK_Detalle_Producto FOREIGN KEY (ProductoID) REFERENCES Productos (ProductoID)
);
GO

-- ####################################################
--  D A T O S   I N I C I A L E S
-- ####################################################

INSERT INTO Categorias (Nombre, Descripcion) VALUES
('Hamburguesas', 'Hamburguesas simples, con queso, bacon y más'),
('Papas',        'Papas fritas en diferentes presentaciones'),
('Hot Dog',      'Hot dogs con diferentes toppings'),
('Submarinos',   'Sándwiches submarinos de pollo y cerdo'),
('Alitas',       'Alitas de pollo en salsa BBQ o picante'),
('Nachos',       'Nachos en presentación mini, grande y mixta');
GO

-- Hamburguesas
INSERT INTO Productos (CategoriaID, Nombre, Precio) VALUES
(1, 'Hamburguesa Sencilla',             40.00),
(1, 'Hamburguesa con Queso',            43.00),
(1, 'Hamburguesa con Bacon',            54.00),
(1, 'Hamburguesa Doble',                62.00),
(1, 'Hamburguesa Doble con Bacon',      78.00),
(1, 'Hamburguesa Doble Bacon y Huevo',  95.00),
(1, 'Hamburguesa Triple',               85.00),
(1, 'Hamburguesa Triple con Bacon',    105.00),
(1, 'Hamburguesa Triple Bacon y Huevo',115.00);
GO

-- Papas
INSERT INTO Productos (CategoriaID, Nombre, Precio) VALUES
(2, 'Papas Sencilla',          40.00),
(2, 'Papas Suprema',           60.00),
(2, 'SalchiPapas',             53.00),
(2, 'Papas con Queso Cheddar', 70.00);
GO

-- Hot Dog
INSERT INTO Productos (CategoriaID, Nombre, Precio) VALUES
(3, 'Hot Dog Sencillo', 30.00),
(3, 'Hot Dog con Queso',36.00),
(3, 'Hot Dog con Bacon',47.00),
(3, 'Hot Dog Supremo',  57.00);
GO

-- Submarinos
INSERT INTO Productos (CategoriaID, Nombre, Precio) VALUES
(4, 'Submarino de Pollo', 63.00),
(4, 'Submarino de Cerdo', 63.00);
GO

-- Alitas
INSERT INTO Productos (CategoriaID, Nombre, Precio) VALUES
(5, 'Alitas Salsa BBQ',    150.00),
(5, 'Alitas Salsa Picante',150.00);
GO

-- Nachos
INSERT INTO Productos (CategoriaID, Nombre, Precio) VALUES
(6, 'Mini Nachos',                       140.00),
(6, 'Nachos Grande',                     240.00),
(6, 'Nachos Mixtos (Pollo, Cerdo, Res)', 340.00);
GO

-- ####################################################
--  V I S T A
-- ####################################################

CREATE VIEW vw_MenuCompleto AS
SELECT
    c.Nombre  AS Categoria,
    p.ProductoID,
    p.Nombre  AS Producto,
    p.Precio,
    p.Disponible
FROM Productos  p
JOIN Categorias c ON p.CategoriaID = c.CategoriaID;
GO

-- ####################################################
--  C R U D  -  C A T E G O R I A S
-- ####################################################

-- CREATE
CREATE PROCEDURE sp_InsertarCategoria
    @Nombre      NVARCHAR(100),
    @Descripcion NVARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM Categorias WHERE Nombre = @Nombre)
    BEGIN RAISERROR('Ya existe una categoría con ese nombre.', 16, 1); RETURN; END
    INSERT INTO Categorias (Nombre, Descripcion) VALUES (@Nombre, @Descripcion);
    SELECT SCOPE_IDENTITY() AS CategoriaID;
END;
GO

-- READ (todas)
CREATE PROCEDURE sp_ObtenerCategorias
AS
BEGIN
    SET NOCOUNT ON;
    SELECT CategoriaID, Nombre, Descripcion, FechaCreacion
    FROM   Categorias ORDER BY Nombre;
END;
GO

-- READ (por ID)
CREATE PROCEDURE sp_ObtenerCategoriaPorID
    @CategoriaID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT CategoriaID, Nombre, Descripcion, FechaCreacion
    FROM   Categorias WHERE CategoriaID = @CategoriaID;
END;
GO

-- UPDATE
CREATE PROCEDURE sp_ActualizarCategoria
    @CategoriaID INT,
    @Nombre      NVARCHAR(100),
    @Descripcion NVARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM Categorias WHERE CategoriaID = @CategoriaID)
    BEGIN RAISERROR('Categoría no encontrada.', 16, 1); RETURN; END
    UPDATE Categorias SET Nombre = @Nombre, Descripcion = @Descripcion
    WHERE  CategoriaID = @CategoriaID;
    SELECT @@ROWCOUNT AS FilasAfectadas;
END;
GO

-- DELETE
CREATE PROCEDURE sp_EliminarCategoria
    @CategoriaID INT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM Productos WHERE CategoriaID = @CategoriaID)
    BEGIN RAISERROR('No se puede eliminar: la categoría tiene productos asociados.', 16, 1); RETURN; END
    DELETE FROM Categorias WHERE CategoriaID = @CategoriaID;
    SELECT @@ROWCOUNT AS FilasEliminadas;
END;
GO

-- ####################################################
--  C R U D  -  P R O D U C T O S
-- ####################################################

-- CREATE
CREATE PROCEDURE sp_InsertarProducto
    @CategoriaID INT,
    @Nombre      NVARCHAR(150),
    @Precio      DECIMAL(10,2),
    @Disponible  BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM Categorias WHERE CategoriaID = @CategoriaID)
    BEGIN RAISERROR('La categoría especificada no existe.', 16, 1); RETURN; END
    IF @Precio <= 0
    BEGIN RAISERROR('El precio debe ser mayor a 0.', 16, 1); RETURN; END
    INSERT INTO Productos (CategoriaID, Nombre, Precio, Disponible)
    VALUES (@CategoriaID, @Nombre, @Precio, @Disponible);
    SELECT SCOPE_IDENTITY() AS ProductoID;
END;
GO

-- READ (todos)
CREATE PROCEDURE sp_ObtenerProductos
    @SoloDisponibles BIT = 0
AS
BEGIN
    SET NOCOUNT ON;
    SELECT p.ProductoID, c.Nombre AS Categoria, p.Nombre AS Producto,
           p.Precio, p.Disponible, p.FechaCreacion
    FROM   Productos p JOIN Categorias c ON p.CategoriaID = c.CategoriaID
    WHERE  (@SoloDisponibles = 0 OR p.Disponible = 1)
    ORDER  BY c.Nombre, p.Nombre;
END;
GO

-- READ (por ID)
CREATE PROCEDURE sp_ObtenerProductoPorID
    @ProductoID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT p.ProductoID, p.CategoriaID, c.Nombre AS Categoria,
           p.Nombre AS Producto, p.Precio, p.Disponible, p.FechaCreacion
    FROM   Productos p JOIN Categorias c ON p.CategoriaID = c.CategoriaID
    WHERE  p.ProductoID = @ProductoID;
END;
GO

-- READ (por categoría)
CREATE PROCEDURE sp_ObtenerProductosPorCategoria
    @CategoriaID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ProductoID, Nombre, Precio, Disponible
    FROM   Productos WHERE CategoriaID = @CategoriaID ORDER BY Nombre;
END;
GO

-- UPDATE (completo)
CREATE PROCEDURE sp_ActualizarProducto
    @ProductoID  INT,
    @CategoriaID INT,
    @Nombre      NVARCHAR(150),
    @Precio      DECIMAL(10,2),
    @Disponible  BIT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM Productos WHERE ProductoID = @ProductoID)
    BEGIN RAISERROR('Producto no encontrado.', 16, 1); RETURN; END
    IF @Precio <= 0
    BEGIN RAISERROR('El precio debe ser mayor a 0.', 16, 1); RETURN; END
    UPDATE Productos
    SET CategoriaID = @CategoriaID, Nombre = @Nombre,
        Precio = @Precio, Disponible = @Disponible
    WHERE ProductoID = @ProductoID;
    SELECT @@ROWCOUNT AS FilasAfectadas;
END;
GO

-- UPDATE (solo precio)
CREATE PROCEDURE sp_ActualizarPrecioProducto
    @ProductoID  INT,
    @NuevoPrecio DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON;
    IF @NuevoPrecio <= 0
    BEGIN RAISERROR('El precio debe ser mayor a 0.', 16, 1); RETURN; END
    UPDATE Productos SET Precio = @NuevoPrecio WHERE ProductoID = @ProductoID;
    SELECT @@ROWCOUNT AS FilasAfectadas;
END;
GO

-- UPDATE (disponibilidad)
CREATE PROCEDURE sp_CambiarDisponibilidadProducto
    @ProductoID INT,
    @Disponible BIT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Productos SET Disponible = @Disponible WHERE ProductoID = @ProductoID;
    SELECT @@ROWCOUNT AS FilasAfectadas;
END;
GO

-- DELETE
CREATE PROCEDURE sp_EliminarProducto
    @ProductoID INT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM DetallePedido WHERE ProductoID = @ProductoID)
    BEGIN
        UPDATE Productos SET Disponible = 0 WHERE ProductoID = @ProductoID;
        PRINT 'El producto tiene pedidos asociados. Se marcó como no disponible.';
        RETURN;
    END
    DELETE FROM Productos WHERE ProductoID = @ProductoID;
    SELECT @@ROWCOUNT AS FilasEliminadas;
END;
GO

-- ####################################################
--  C R U D  -  P E D I D O S
-- ####################################################

-- CREATE
CREATE PROCEDURE sp_CrearPedido
    @NombreCliente NVARCHAR(150) = NULL,
    @Telefono      NVARCHAR(20)  = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @NumeroPedido NVARCHAR(20);
    SET @NumeroPedido = 'PED-' + FORMAT(GETDATE(), 'yyyyMMddHHmmss');
    INSERT INTO Pedidos (NumeroPedido, NombreCliente, Telefono)
    VALUES (@NumeroPedido, @NombreCliente, @Telefono);
    SELECT SCOPE_IDENTITY() AS PedidoID, @NumeroPedido AS NumeroPedido;
END;
GO

-- READ (todos / filtrar por estado)
CREATE PROCEDURE sp_ObtenerPedidos
    @Estado NVARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT PedidoID, NumeroPedido, NombreCliente,
           Telefono, Estado, Total, FechaPedido
    FROM   Pedidos
    WHERE  (@Estado IS NULL OR Estado = @Estado)
    ORDER  BY FechaPedido DESC;
END;
GO

-- READ (por ID — cabecera + detalle)
CREATE PROCEDURE sp_ObtenerPedidoPorID
    @PedidoID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT PedidoID, NumeroPedido, NombreCliente,
           Telefono, Estado, Total, FechaPedido
    FROM   Pedidos WHERE PedidoID = @PedidoID;

    SELECT d.DetalleID, c.Nombre AS Categoria, pr.Nombre AS Producto,
           d.Cantidad, d.PrecioUni, d.Subtotal
    FROM   DetallePedido d
    JOIN   Productos  pr ON d.ProductoID   = pr.ProductoID
    JOIN   Categorias c  ON pr.CategoriaID = c.CategoriaID
    WHERE  d.PedidoID = @PedidoID
    ORDER  BY c.Nombre, pr.Nombre;
END;
GO

-- UPDATE (estado)
CREATE PROCEDURE sp_ActualizarEstadoPedido
    @PedidoID INT,
    @Estado   NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    IF @Estado NOT IN ('Pendiente','En Proceso','Listo','Entregado','Cancelado')
    BEGIN RAISERROR('Estado inválido. Use: Pendiente, En Proceso, Listo, Entregado, Cancelado.', 16, 1); RETURN; END
    UPDATE Pedidos SET Estado = @Estado WHERE PedidoID = @PedidoID;
    SELECT @@ROWCOUNT AS FilasAfectadas;
END;
GO

-- UPDATE (datos del cliente)
CREATE PROCEDURE sp_ActualizarClientePedido
    @PedidoID      INT,
    @NombreCliente NVARCHAR(150),
    @Telefono      NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Pedidos
    SET NombreCliente = @NombreCliente, Telefono = @Telefono
    WHERE PedidoID = @PedidoID AND Estado = 'Pendiente';
    IF @@ROWCOUNT = 0
        RAISERROR('No se actualizó. El pedido no existe o ya fue procesado.', 16, 1);
    ELSE
        SELECT @@ROWCOUNT AS FilasAfectadas;
END;
GO

-- DELETE
CREATE PROCEDURE sp_EliminarPedido
    @PedidoID INT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM Pedidos WHERE PedidoID = @PedidoID AND Estado = 'Cancelado')
    BEGIN RAISERROR('Solo se pueden eliminar pedidos con estado Cancelado.', 16, 1); RETURN; END
    DELETE FROM DetallePedido WHERE PedidoID = @PedidoID;
    DELETE FROM Pedidos        WHERE PedidoID = @PedidoID;
    SELECT @@ROWCOUNT AS FilasEliminadas;
END;
GO

-- ####################################################
--  C R U D  -  D E T A L L E   P E D I D O
-- ####################################################

-- CREATE
CREATE PROCEDURE sp_InsertarDetallePedido
    @PedidoID   INT,
    @ProductoID INT,
    @Cantidad   INT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM Pedidos WHERE PedidoID = @PedidoID)
    BEGIN RAISERROR('El pedido no existe.', 16, 1); RETURN; END
    IF NOT EXISTS (SELECT 1 FROM Productos WHERE ProductoID = @ProductoID AND Disponible = 1)
    BEGIN RAISERROR('El producto no existe o no está disponible.', 16, 1); RETURN; END
    IF @Cantidad <= 0
    BEGIN RAISERROR('La cantidad debe ser mayor a 0.', 16, 1); RETURN; END

    DECLARE @Precio DECIMAL(10,2);
    SELECT @Precio = Precio FROM Productos WHERE ProductoID = @ProductoID;

    IF EXISTS (SELECT 1 FROM DetallePedido WHERE PedidoID = @PedidoID AND ProductoID = @ProductoID)
        UPDATE DetallePedido SET Cantidad = Cantidad + @Cantidad
        WHERE PedidoID = @PedidoID AND ProductoID = @ProductoID;
    ELSE
        INSERT INTO DetallePedido (PedidoID, ProductoID, Cantidad, PrecioUni)
        VALUES (@PedidoID, @ProductoID, @Cantidad, @Precio);

    UPDATE Pedidos
    SET Total = (SELECT SUM(Subtotal) FROM DetallePedido WHERE PedidoID = @PedidoID)
    WHERE PedidoID = @PedidoID;

    SELECT SCOPE_IDENTITY() AS DetalleID;
END;
GO

-- READ
CREATE PROCEDURE sp_ObtenerDetallePedido
    @PedidoID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT d.DetalleID, pr.ProductoID, c.Nombre AS Categoria,
           pr.Nombre AS Producto, d.Cantidad, d.PrecioUni, d.Subtotal
    FROM   DetallePedido d
    JOIN   Productos  pr ON d.ProductoID   = pr.ProductoID
    JOIN   Categorias c  ON pr.CategoriaID = c.CategoriaID
    WHERE  d.PedidoID = @PedidoID
    ORDER  BY c.Nombre, pr.Nombre;
END;
GO

-- UPDATE (cantidad)
CREATE PROCEDURE sp_ActualizarCantidadDetalle
    @DetalleID INT,
    @Cantidad  INT
AS
BEGIN
    SET NOCOUNT ON;
    IF @Cantidad <= 0
    BEGIN RAISERROR('La cantidad debe ser mayor a 0.', 16, 1); RETURN; END

    DECLARE @PedidoID INT;
    SELECT @PedidoID = PedidoID FROM DetallePedido WHERE DetalleID = @DetalleID;
    IF @PedidoID IS NULL
    BEGIN RAISERROR('Línea de detalle no encontrada.', 16, 1); RETURN; END

    UPDATE DetallePedido SET Cantidad = @Cantidad WHERE DetalleID = @DetalleID;
    UPDATE Pedidos
    SET Total = (SELECT SUM(Subtotal) FROM DetallePedido WHERE PedidoID = @PedidoID)
    WHERE PedidoID = @PedidoID;
    SELECT @@ROWCOUNT AS FilasAfectadas;
END;
GO

-- DELETE
CREATE PROCEDURE sp_EliminarDetallePedido
    @DetalleID INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @PedidoID INT;
    SELECT @PedidoID = PedidoID FROM DetallePedido WHERE DetalleID = @DetalleID;
    IF @PedidoID IS NULL
    BEGIN RAISERROR('Línea de detalle no encontrada.', 16, 1); RETURN; END

    DELETE FROM DetallePedido WHERE DetalleID = @DetalleID;
    UPDATE Pedidos
    SET Total = ISNULL((SELECT SUM(Subtotal) FROM DetallePedido WHERE PedidoID = @PedidoID), 0)
    WHERE PedidoID = @PedidoID;
    SELECT @@ROWCOUNT AS FilasEliminadas;
END;
GO


select * from Categorias