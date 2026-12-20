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
