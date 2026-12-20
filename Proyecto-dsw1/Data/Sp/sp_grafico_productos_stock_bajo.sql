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
