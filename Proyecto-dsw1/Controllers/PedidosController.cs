using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto_dsw1.Data;

namespace Proyecto_dsw1.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class PedidosController : Controller
    {
        private readonly AppDbContext _context;

        public PedidosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var pedidos = await _context.Pedido
                .AsNoTracking()
                .Include(p => p.usuario)
                .OrderByDescending(p => p.fechaPedido)
                .ThenByDescending(p => p.Id)
                .ToListAsync();

            return View(pedidos);
        }

        [HttpGet("api/pedidos")]
        public async Task<IActionResult> Listar()
        {
            var pedidos = await _context.Pedido
                .AsNoTracking()
                .OrderByDescending(p => p.fechaPedido)
                .ThenByDescending(p => p.Id)
                .Select(p => new
                {
                    p.Id,
                    p.numeroPedido,
                    p.usuarioId,
                    p.fechaPedido,
                    p.total,
                    p.estado,
                    p.aceptaTerminosLegales
                })
                .ToListAsync();

            return Ok(pedidos);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var pedido = await _context.Pedido
                .AsNoTracking()
                .Include(p => p.usuario)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pedido == null)
                return NotFound();

            return View("Edit", pedido);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            return RedirectToAction(nameof(Details),
                new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarcarEntregado(int id)
        {
            var pedido = await _context.Pedido
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pedido == null)
            {
                return NotFound();
            }

            if (pedido.estado == "Entregado")
            {
                TempData["Mensaje"] =
                    "El pedido ya se encuentra entregado.";

                return RedirectToAction(nameof(Details),
                    new { id });
            }

            if (pedido.estado != "Pendiente" &&
                pedido.estado != "Pagado" &&
                pedido.estado != "Enviado")
            {
                TempData["Error"] =
                    "No se puede entregar un pedido con este estado.";

                return RedirectToAction(nameof(Details),
                    new { id });
            }

            pedido.estado = "Entregado";

            await _context.SaveChangesAsync();

            TempData["Mensaje"] =
                "El pedido fue marcado como entregado correctamente.";

            return RedirectToAction(nameof(Details),
                new { id });
        }
    }
}