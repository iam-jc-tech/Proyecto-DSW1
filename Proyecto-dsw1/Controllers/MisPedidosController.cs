using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto_dsw1.Data;
using System.Security.Claims;

namespace Proyecto_dsw1.Controllers
{
    [Authorize(Roles = "Cliente")]
    public class MisPedidosController : Controller
    {
        private readonly AppDbContext _context;

        public MisPedidosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var claim = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(claim, out int usuarioId))
            {
                return Unauthorized();
            }

            var pedidos = await _context.Pedido
                .AsNoTracking()
                .Where(p => p.usuarioId == usuarioId)
                .OrderByDescending(p => p.fechaPedido)
                .ThenByDescending(p => p.Id)
                .ToListAsync();

            return View(pedidos);
        }

        [HttpGet]
        public async Task<IActionResult> Detalle(int id)
        {
            var claim = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(claim, out int usuarioId))
            {
                return Unauthorized();
            }

            var pedido = await _context.Pedido
                .AsNoTracking()
                .Include(p => p.direccionEnvio)
                .FirstOrDefaultAsync(p =>
                    p.Id == id &&
                    p.usuarioId == usuarioId);

            if (pedido == null)
            {
                return NotFound();
            }

            ViewBag.Detalles = await _context.DetallePedido
                .AsNoTracking()
                .Include(d => d.producto)
                .Where(d => d.pedidoId == id)
                .ToListAsync();

            ViewBag.Pago = await _context.Pago
                .AsNoTracking()
                .Where(p => p.pedidoId == id)
                .OrderByDescending(p => p.Id)
                .FirstOrDefaultAsync();

            return View(pedido);
        }
    }
}