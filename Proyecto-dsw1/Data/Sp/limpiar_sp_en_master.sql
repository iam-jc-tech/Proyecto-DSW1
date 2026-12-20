-- OPCIONAL: borra los procedimientos que se crearon por error en la base master
-- (pasa si se ejecutó el script antes de que existiera bd_dsw1).
-- Esos procedimientos causaban el error: Invalid object name 'sp_agregar_producto'.
USE master;
GO
IF OBJECT_ID('dbo.sp_listar_productos_paginados', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_listar_productos_paginados;
IF OBJECT_ID('dbo.sp_buscar_productos_paginados', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_buscar_productos_paginados;
IF OBJECT_ID('dbo.sp_obtener_producto', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_obtener_producto;
IF OBJECT_ID('dbo.sp_agregar_producto', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_agregar_producto;
IF OBJECT_ID('dbo.sp_actualizar_producto', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_actualizar_producto;
IF OBJECT_ID('dbo.sp_eliminar_producto', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_eliminar_producto;
IF OBJECT_ID('dbo.sp_grafico_productos_por_categoria', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_grafico_productos_por_categoria;
IF OBJECT_ID('dbo.sp_grafico_productos_mas_vendidos', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_grafico_productos_mas_vendidos;
IF OBJECT_ID('dbo.sp_grafico_productos_stock_bajo', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_grafico_productos_stock_bajo;
IF OBJECT_ID('dbo.sp_grafico_pedidos_por_estado', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_grafico_pedidos_por_estado;
IF OBJECT_ID('dbo.sp_grafico_pedidos_por_mes', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_grafico_pedidos_por_mes;
GO
