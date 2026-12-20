using System.Data;
using Microsoft.Data.SqlClient;
using Proyecto_dsw1.DTOs;

namespace Proyecto_dsw1.Repositories
{
    // Repositorio de los gráficos de Productos y Pedidos.
    // Igual que ProductoRepository: ADO.NET + procedimientos almacenados
    // (los scripts están en Data/Sp/sp_grafico_*.sql)
    public class GraficoRepository
    {
        private readonly string _connectionString;

        public GraficoRepository(IConfiguration configuracion)
        {
            _connectionString = configuracion.GetConnectionString("DefaultConnection")!;
        }

        // ===================== PRODUCTOS =====================

        // Cantidad de productos y stock por categoría
        public Task<List<GraficoItemDto>> ProductosPorCategoriaSP()
            => EjecutarSP("dbo.sp_grafico_productos_por_categoria");

        // Productos más vendidos (unidades)
        public Task<List<GraficoItemDto>> ProductosMasVendidosSP(int top = 5)
            => EjecutarSP("dbo.sp_grafico_productos_mas_vendidos",
                new SqlParameter("@top", top));

        // Productos con menos stock
        public Task<List<GraficoItemDto>> ProductosStockBajoSP(int top = 10)
            => EjecutarSP("dbo.sp_grafico_productos_stock_bajo",
                new SqlParameter("@top", top));

        // ===================== PEDIDOS =====================

        // Cantidad de pedidos por estado
        public Task<List<GraficoItemDto>> PedidosPorEstadoSP()
            => EjecutarSP("dbo.sp_grafico_pedidos_por_estado");

        // Pedidos y ventas de los últimos N meses (rellena con 0 los meses sin pedidos)
        public async Task<List<GraficoItemDto>> PedidosPorMesSP(int meses = 6)
        {
            var datos = await EjecutarSP("dbo.sp_grafico_pedidos_por_mes",
                new SqlParameter("@meses", meses));

            var cultura = new System.Globalization.CultureInfo("es-PE");
            var hoy = DateTime.Today;
            var resultado = new List<GraficoItemDto>();

            for (int i = meses - 1; i >= 0; i--)
            {
                var mes = hoy.AddMonths(-i);
                string clave = mes.ToString("yyyy-MM");
                var fila = datos.FirstOrDefault(d => d.etiqueta == clave);

                resultado.Add(new GraficoItemDto
                {
                    etiqueta = mes.ToString("MMM yyyy", cultura),
                    cantidad = fila?.cantidad ?? 0,
                    total = fila?.total ?? 0m
                });
            }

            return resultado;
        }

        // Ejecuta un SP que devuelve: etiqueta, cantidad, total
        private async Task<List<GraficoItemDto>> EjecutarSP(
            string nombreSP, params SqlParameter[] parametros)
        {
            var lista = new List<GraficoItemDto>();

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(nombreSP, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddRange(parametros);

                await conn.OpenAsync();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        lista.Add(new GraficoItemDto
                        {
                            etiqueta = reader.IsDBNull(0) ? "" : reader.GetString(0),
                            cantidad = reader.IsDBNull(1) ? 0 : Convert.ToInt32(reader.GetValue(1)),
                            total = reader.IsDBNull(2) ? 0m : Convert.ToDecimal(reader.GetValue(2))
                        });
                    }
                }
            }

            return lista;
        }
    }
}
