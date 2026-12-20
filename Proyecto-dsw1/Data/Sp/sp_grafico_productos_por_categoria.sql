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
