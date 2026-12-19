-- Procedimientos almacenados de Productos (ProteccionTotal)
-- Ejecutar sobre la base de datos bd_dsw1 (también se crean solos con Update-Database)
USE bd_dsw1;
GO

CREATE OR ALTER PROCEDURE sp_listar_productos_paginados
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

CREATE OR ALTER PROCEDURE sp_buscar_productos_paginados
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

CREATE OR ALTER PROCEDURE sp_obtener_producto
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

CREATE OR ALTER PROCEDURE sp_agregar_producto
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

CREATE OR ALTER PROCEDURE sp_actualizar_producto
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

CREATE OR ALTER PROCEDURE sp_eliminar_producto
(
	@Id INT
)
AS
BEGIN
	DELETE FROM Producto WHERE Id = @Id
END
GO
