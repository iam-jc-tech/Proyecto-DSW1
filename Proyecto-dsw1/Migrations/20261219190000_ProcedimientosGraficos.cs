using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Proyecto_dsw1.Migrations
{
    /// <inheritdoc />
    public partial class ProcedimientosGraficos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Crea los procedimientos almacenados de los gráficos (Data/Sp/sp_grafico_*.sql)
            // Se borra y se vuelve a crear: funciona en cualquier versión de SQL Server
            // (CREATE OR ALTER no existe en SQL Server 2014/LocalDB antiguo)
            migrationBuilder.Sql("IF OBJECT_ID('dbo.sp_grafico_productos_por_categoria', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_grafico_productos_por_categoria;");
            migrationBuilder.Sql(@"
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
END");

            // Se borra y se vuelve a crear: funciona en cualquier versión de SQL Server
            // (CREATE OR ALTER no existe en SQL Server 2014/LocalDB antiguo)
            migrationBuilder.Sql("IF OBJECT_ID('dbo.sp_grafico_productos_mas_vendidos', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_grafico_productos_mas_vendidos;");
            migrationBuilder.Sql(@"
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
END");

            // Se borra y se vuelve a crear: funciona en cualquier versión de SQL Server
            // (CREATE OR ALTER no existe en SQL Server 2014/LocalDB antiguo)
            migrationBuilder.Sql("IF OBJECT_ID('dbo.sp_grafico_productos_stock_bajo', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_grafico_productos_stock_bajo;");
            migrationBuilder.Sql(@"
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
END");

            // Se borra y se vuelve a crear: funciona en cualquier versión de SQL Server
            // (CREATE OR ALTER no existe en SQL Server 2014/LocalDB antiguo)
            migrationBuilder.Sql("IF OBJECT_ID('dbo.sp_grafico_pedidos_por_estado', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_grafico_pedidos_por_estado;");
            migrationBuilder.Sql(@"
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
END");

            // Se borra y se vuelve a crear: funciona en cualquier versión de SQL Server
            // (CREATE OR ALTER no existe en SQL Server 2014/LocalDB antiguo)
            migrationBuilder.Sql("IF OBJECT_ID('dbo.sp_grafico_pedidos_por_mes', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_grafico_pedidos_por_mes;");
            migrationBuilder.Sql(@"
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
END");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("IF OBJECT_ID('dbo.sp_grafico_productos_por_categoria', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_grafico_productos_por_categoria;");
            migrationBuilder.Sql("IF OBJECT_ID('dbo.sp_grafico_productos_mas_vendidos', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_grafico_productos_mas_vendidos;");
            migrationBuilder.Sql("IF OBJECT_ID('dbo.sp_grafico_productos_stock_bajo', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_grafico_productos_stock_bajo;");
            migrationBuilder.Sql("IF OBJECT_ID('dbo.sp_grafico_pedidos_por_estado', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_grafico_pedidos_por_estado;");
            migrationBuilder.Sql("IF OBJECT_ID('dbo.sp_grafico_pedidos_por_mes', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_grafico_pedidos_por_mes;");
        }
    }
}
