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
