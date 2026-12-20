using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto_dsw1.Data;

namespace Proyecto_dsw1.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class PanelController : Controller
    {
        private readonly AppDbContext _context;

        public PanelController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // USUARIOS

            ViewBag.TotalUsuarios =
                await _context.Usuarios.CountAsync();

            ViewBag.TotalClientes =
                await _context.Usuarios
                    .CountAsync(u => u.RolId == 2);

            ViewBag.TotalAdministradores =
                await _context.Usuarios
                    .CountAsync(u => u.RolId == 1);

            ViewBag.UsuariosActivos =
                await _context.Usuarios
                    .CountAsync(u => u.activo);

            ViewBag.UsuariosInactivos =
                await _context.Usuarios
                    .CountAsync(u => !u.activo);

            // PRODUCTOS Y CATEGORÍAS

            ViewBag.TotalProductos =
                await _context.Producto.CountAsync();

            ViewBag.TotalCategorias =
                await _context.Categoria.CountAsync();

            ViewBag.ProductosActivos =
                await _context.Producto
                    .CountAsync(p => p.activo);

            ViewBag.StockBajo =
                await _context.Producto
                    .CountAsync(p =>
                        p.activo && p.stock <= 5);

            ViewBag.ProductosStockBajo =
                await _context.Producto
                    .AsNoTracking()
                    .Where(p => p.activo && p.stock <= 5)
                    .OrderBy(p => p.stock)
                    .Take(5)
                    .ToListAsync();

            // PEDIDOS

            ViewBag.TotalPedidos =
                await _context.Pedido.CountAsync();

            ViewBag.PedidosPendientes =
                await _context.Pedido
                    .CountAsync(p => p.estado == "Pendiente");

            ViewBag.PedidosPagados =
                await _context.Pedido
                    .CountAsync(p => p.estado == "Pagado");

            ViewBag.PedidosEnviados =
                await _context.Pedido
                    .CountAsync(p => p.estado == "Enviado");

            ViewBag.PedidosEntregados =
                await _context.Pedido
                    .CountAsync(p => p.estado == "Entregado");

            ViewBag.PedidosCancelados =
                await _context.Pedido
                    .CountAsync(p => p.estado == "Cancelado");

            // PAGOS

            ViewBag.TotalPagos =
                await _context.Pago.CountAsync();

            ViewBag.TotalIngresos =
                await _context.Pago
                    .Where(p => p.estadoPago == "Pagado")
                    .SumAsync(p => (decimal?)p.monto) ?? 0m;

            // ÚLTIMOS PEDIDOS

            ViewBag.UltimosPedidos =
                await _context.Pedido
                    .AsNoTracking()
                    .Include(p => p.usuario)
                    .OrderByDescending(p => p.fechaPedido)
                    .Take(5)
                    .ToListAsync();

            // ÚLTIMOS USUARIOS

            ViewBag.UltimosUsuarios =
                await _context.Usuarios
                    .AsNoTracking()
                    .Include(u => u.Rol)
                    .OrderByDescending(u => u.fechaRegistro)
                    .Take(5)
                    .ToListAsync();

            // GRÁFICO DE REGISTROS

            var usuarios = await _context.Usuarios
                .AsNoTracking()
                .Select(u => u.fechaRegistro)
                .ToListAsync();

            var meses = new List<string>();
            var registros = new List<int>();

            var cultura =
                new System.Globalization.CultureInfo("es-PE");

            var ahora = DateTime.UtcNow.AddHours(-5);

            for (int i = 5; i >= 0; i--)
            {
                var mes = ahora.AddMonths(-i);

                meses.Add(mes.ToString("MMM", cultura));

                registros.Add(usuarios.Count(fecha =>
                    fecha.AddHours(-5).Month == mes.Month &&
                    fecha.AddHours(-5).Year == mes.Year));
            }

            ViewBag.Meses = meses;
            ViewBag.Registros = registros;

            return View("~/Views/Panel/Resumen.cshtml");
        }
    }
}