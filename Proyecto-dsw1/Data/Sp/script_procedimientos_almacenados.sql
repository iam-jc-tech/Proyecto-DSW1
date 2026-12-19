-- Procedimientos almacenados de Productos (ProteccionTotal)
-- Ejecutar sobre la base de datos bd_dsw1 (también se crean solos con Update-Database)
-- Si la base bd_dsw1 todavía no existe, el script se detiene aquí.
-- (Antes seguía y creaba los procedimientos en la base master por error.)
IF DB_ID('bd_dsw1') IS NULL
BEGIN
	RAISERROR('La base bd_dsw1 no existe. Ejecuta primero el proyecto (F5) para crearla.', 16, 1);
	SET NOEXEC ON;
END
GO

USE bd_dsw1;
GO

IF OBJECT_ID('dbo.sp_listar_productos_paginados', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_listar_productos_paginados;
GO

CREATE PROCEDURE sp_listar_productos_paginados
(
	@pageSize INT = 5, /* Cantidad de elementos por página */
	@page INT = 1      /* Índice de la página */
)
AS
BEGIN
	SET NOCOUNT ON /* Desactiva el conteo de filas AFECTADAS */
	DECLARE @inicio INT = (@page - 1) * @pageSize /* Variable inicio de página */
	SELECT p.Id, p.categoriaId, p.sku, p.nombre, p.descripcion, p.precio, p.stock,
	       p.imagenUrl, p.advertenciaLegal, p.activo, p.fechaRegistro,
	       c.nombre AS categoriaNombre
	FROM Producto p
	INNER JOIN Categoria c ON c.Id = p.categoriaId
	ORDER BY p.nombre
	OFFSET @inicio ROWS            /* Inicio de la paginación */
	FETCH NEXT @pageSize ROWS ONLY; /* Elementos paginados */
	SELECT COUNT(*) FROM Producto;  /* Total de registros */
END
GO

IF OBJECT_ID('dbo.sp_buscar_productos_paginados', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_buscar_productos_paginados;
GO

CREATE PROCEDURE sp_buscar_productos_paginados
(
	@pageSize INT = 5,              /* Cantidad de elementos por página */
	@page INT = 1,                  /* Índice de la página */
	@nombre NVARCHAR(80) = ''       /* Texto a buscar en nombre o SKU */
)
AS
BEGIN
	SET NOCOUNT ON
	DECLARE @inicio INT = (@page - 1) * @pageSize
	SELECT p.Id, p.categoriaId, p.sku, p.nombre, p.descripcion, p.precio, p.stock,
	       p.imagenUrl, p.advertenciaLegal, p.activo, p.fechaRegistro,
	       c.nombre AS categoriaNombre
	FROM Producto p
	INNER JOIN Categoria c ON c.Id = p.categoriaId
	WHERE p.nombre LIKE '%' + @nombre + '%' OR p.sku LIKE '%' + @nombre + '%'
	ORDER BY p.nombre
	OFFSET @inicio ROWS
	FETCH NEXT @pageSize ROWS ONLY;
	SELECT COUNT(*) FROM Producto p
	WHERE p.nombre LIKE '%' + @nombre + '%' OR p.sku LIKE '%' + @nombre + '%';
END
GO

IF OBJECT_ID('dbo.sp_obtener_producto', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_obtener_producto;
GO

CREATE PROCEDURE sp_obtener_producto
(
	@Id INT
)
AS
BEGIN
	SET NOCOUNT ON
	SELECT p.Id, p.categoriaId, p.sku, p.nombre, p.descripcion, p.precio, p.stock,
	       p.imagenUrl, p.advertenciaLegal, p.activo, p.fechaRegistro,
	       c.nombre AS categoriaNombre
	FROM Producto p
	INNER JOIN Categoria c ON c.Id = p.categoriaId
	WHERE p.Id = @Id
END
GO

IF OBJECT_ID('dbo.sp_agregar_producto', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_agregar_producto;
GO

CREATE PROCEDURE sp_agregar_producto
(
	@categoriaId INT,
	@sku NVARCHAR(20),
	@nombre NVARCHAR(80),
	@descripcion NVARCHAR(500),
	@precio DECIMAL(10,2),
	@stock INT,
	@imagenUrl NVARCHAR(250) = NULL,
	@advertenciaLegal NVARCHAR(200) = NULL,
	@activo BIT = 1
)
AS
BEGIN
	SET NOCOUNT ON
	INSERT INTO Producto(categoriaId, sku, nombre, descripcion, precio, stock,
	                     imagenUrl, advertenciaLegal, activo, fechaRegistro)
	VALUES (@categoriaId, @sku, @nombre, @descripcion, @precio, @stock,
	        ISNULL(@imagenUrl, ''), ISNULL(@advertenciaLegal, ''), @activo, GETDATE());
	SELECT CAST(SCOPE_IDENTITY() AS INT); /* Devuelve el Id generado */
END
GO

IF OBJECT_ID('dbo.sp_actualizar_producto', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_actualizar_producto;
GO

CREATE PROCEDURE sp_actualizar_producto
(
	@Id INT,
	@categoriaId INT,
	@sku NVARCHAR(20),
	@nombre NVARCHAR(80),
	@descripcion NVARCHAR(500),
	@precio DECIMAL(10,2),
	@stock INT,
	@imagenUrl NVARCHAR(250) = NULL,
	@advertenciaLegal NVARCHAR(200) = NULL,
	@activo BIT = 1
)
AS
BEGIN
	UPDATE Producto SET
		categoriaId = @categoriaId,
		sku = @sku,
		nombre = @nombre,
		descripcion = @descripcion,
		precio = @precio,
		stock = @stock,
		imagenUrl = ISNULL(@imagenUrl, ''),
		advertenciaLegal = ISNULL(@advertenciaLegal, ''),
		activo = @activo
	WHERE Id = @Id
END
GO

IF OBJECT_ID('dbo.sp_eliminar_producto', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_eliminar_producto;
GO

CREATE PROCEDURE sp_eliminar_producto
(
	@Id INT
)
AS
BEGIN
	DELETE FROM Producto WHERE Id = @Id
END
GO

-- =====================================================
-- Procedimientos almacenados para los GRÁFICOS
-- (módulo Productos y módulo Pedidos)
-- =====================================================

IF OBJECT_ID('dbo.sp_grafico_productos_por_categoria', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_grafico_productos_por_categoria;
GO

CREATE PROCEDURE sp_grafico_productos_por_categoria
AS
BEGIN
	SET NOCOUNT ON
	/* Cantidad de productos y stock total por categoría */
	SELECT c.nombre AS etiqueta,
	       COUNT(p.Id) AS cantidad,
	       CAST(ISNULL(SUM(p.stock), 0) AS DECIMAL(12,2)) AS total
	FROM Categoria c
	LEFT JOIN Producto p ON p.categoriaId = c.Id
	GROUP BY c.Id, c.nombre
	ORDER BY c.Id
END
GO

IF OBJECT_ID('dbo.sp_grafico_productos_mas_vendidos', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_grafico_productos_mas_vendidos;
GO

CREATE PROCEDURE sp_grafico_productos_mas_vendidos
(
	@top INT = 5 /* Cantidad de productos a mostrar */
)
AS
BEGIN
	SET NOCOUNT ON
	/* Productos con más unidades vendidas (según DetallePedido) */
	SELECT TOP (@top)
	       p.nombre AS etiqueta,
	       SUM(d.cantidad) AS cantidad,
	       CAST(SUM(d.subtotal) AS DECIMAL(12,2)) AS total
	FROM DetallePedido d
	INNER JOIN Producto p ON p.Id = d.productoId
	INNER JOIN Pedido pe ON pe.Id = d.pedidoId
	WHERE pe.estado <> 'Cancelado'
	GROUP BY p.Id, p.nombre
	ORDER BY SUM(d.cantidad) DESC
END
GO

IF OBJECT_ID('dbo.sp_grafico_productos_stock_bajo', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_grafico_productos_stock_bajo;
GO

CREATE PROCEDURE sp_grafico_productos_stock_bajo
(
	@top INT = 10 /* Cantidad de productos a mostrar */
)
AS
BEGIN
	SET NOCOUNT ON
	/* Productos activos con menos stock */
	SELECT TOP (@top)
	       p.nombre AS etiqueta,
	       p.stock AS cantidad,
	       CAST(p.precio AS DECIMAL(12,2)) AS total
	FROM Producto p
	WHERE p.activo = 1
	ORDER BY p.stock ASC, p.nombre
END
GO

IF OBJECT_ID('dbo.sp_grafico_pedidos_por_estado', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_grafico_pedidos_por_estado;
GO

CREATE PROCEDURE sp_grafico_pedidos_por_estado
AS
BEGIN
	SET NOCOUNT ON
	/* Cantidad de pedidos y monto por estado */
	SELECT pe.estado AS etiqueta,
	       COUNT(*) AS cantidad,
	       CAST(SUM(pe.total) AS DECIMAL(12,2)) AS total
	FROM Pedido pe
	GROUP BY pe.estado
	ORDER BY COUNT(*) DESC
END
GO

IF OBJECT_ID('dbo.sp_grafico_pedidos_por_mes', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_grafico_pedidos_por_mes;
GO

CREATE PROCEDURE sp_grafico_pedidos_por_mes
(
	@meses INT = 6 /* Últimos N meses */
)
AS
BEGIN
	SET NOCOUNT ON
	DECLARE @desde DATE = DATEADD(MONTH, -(@meses - 1),
	        DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))
	/* Pedidos y ventas por mes (sin contar cancelados en el monto) */
	SELECT CONCAT(YEAR(pe.fechaPedido), '-',
	              RIGHT('0' + CAST(MONTH(pe.fechaPedido) AS VARCHAR(2)), 2)) AS etiqueta,
	       COUNT(*) AS cantidad,
	       CAST(ISNULL(SUM(CASE WHEN pe.estado <> 'Cancelado' THEN pe.total END), 0)
	            AS DECIMAL(12,2)) AS total
	FROM Pedido pe
	WHERE pe.fechaPedido >= @desde
	GROUP BY YEAR(pe.fechaPedido), MONTH(pe.fechaPedido)
	ORDER BY YEAR(pe.fechaPedido), MONTH(pe.fechaPedido)
END
GO
