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
