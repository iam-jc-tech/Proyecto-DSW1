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
