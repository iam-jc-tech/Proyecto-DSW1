using System.Data;
using Microsoft.Data.SqlClient;
using Proyecto_dsw1.Models;

namespace Proyecto_dsw1.Repositories
{
    // Repositorio de Productos con ADO.NET y procedimientos almacenados
    // (los scripts de los SP están en Data/Sp)
    public class ProductoRepository
    {
        private readonly string _connectionString;

        public ProductoRepository(IConfiguration configuracion)
        {
            _connectionString = configuracion.GetConnectionString("DefaultConnection")!;
        }

        // Listar productos paginados (si se envía nombre, busca por nombre o SKU)
        public async Task<(List<Producto> productos, int totalRegistros)> ObtenerProductosPaginadosSP(
            int page, int pageSize, string? nombre = null)
        {
            var lista = new List<Producto>();
            bool buscar = !string.IsNullOrWhiteSpace(nombre);
            var sql = buscar ? "dbo.sp_buscar_productos_paginados" : "dbo.sp_listar_productos_paginados";

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@page", page);
                cmd.Parameters.AddWithValue("@pageSize", pageSize);
                if (buscar)
                {
                    cmd.Parameters.AddWithValue("@nombre", nombre!.Trim());
                }

                await conn.OpenAsync();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        lista.Add(Mapear(reader));
                    }

                    await reader.NextResultAsync();
                    int total = 0;
                    if (await reader.ReadAsync())
                    {
                        total = reader.GetInt32(0);
                    }
                    return (lista, total);
                }
            }
        }

        // Obtener un producto por Id
        public async Task<Producto?> ObtenerProductoSP(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("dbo.sp_obtener_producto", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);
                await conn.OpenAsync();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    return await reader.ReadAsync() ? Mapear(reader) : null;
                }
            }
        }

        // Insertar producto con procedimiento almacenado (devuelve el Id generado)
        public async Task<int> AgregarProductoSP(Producto producto)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("dbo.sp_agregar_producto", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                AgregarParametros(cmd, producto);
                await conn.OpenAsync();
                producto.Id = Convert.ToInt32(await cmd.ExecuteScalarAsync());
                return producto.Id;
            }
        }

        // Actualizar producto con procedimiento almacenado
        public async Task<bool> ActualizarProductoSP(Producto producto)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("dbo.sp_actualizar_producto", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", producto.Id);
                AgregarParametros(cmd, producto);
                await conn.OpenAsync();
                return await cmd.ExecuteNonQueryAsync() > 0;
            }
        }

        // Eliminar producto con procedimiento almacenado
        public async Task<bool> EliminarProductoSP(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("dbo.sp_eliminar_producto", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);
                await conn.OpenAsync();
                return await cmd.ExecuteNonQueryAsync() > 0;
            }
        }

        private static void AgregarParametros(SqlCommand cmd, Producto p)
        {
            cmd.Parameters.AddWithValue("@categoriaId", p.categoriaId);
            cmd.Parameters.AddWithValue("@sku", p.sku);
            cmd.Parameters.AddWithValue("@nombre", p.nombre);
            cmd.Parameters.AddWithValue("@descripcion", p.descripcion);
            cmd.Parameters.AddWithValue("@precio", p.precio);
            cmd.Parameters.AddWithValue("@stock", p.stock);
            cmd.Parameters.AddWithValue("@imagenUrl", (object?)p.imagenUrl ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@advertenciaLegal", (object?)p.advertenciaLegal ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@activo", p.activo);
        }

        private static Producto Mapear(SqlDataReader r)
        {
            return new Producto
            {
                Id = r.GetInt32(0),
                categoriaId = r.GetInt32(1),
                sku = r.GetString(2),
                nombre = r.GetString(3),
                descripcion = r.GetString(4),
                precio = r.GetDecimal(5),
                stock = r.GetInt32(6),
                imagenUrl = r.GetString(7),
                advertenciaLegal = r.GetString(8),
                activo = r.GetBoolean(9),
                fechaRegistro = r.GetDateTime(10),
                categoria = new Categoria
                {
                    Id = r.GetInt32(1),
                    nombre = r.GetString(11)
                }
            };
        }
    }
}
