using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto_dsw1.Data;

namespace Proyecto_dsw1.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class PagosController : Controller
    {
        private readonly AppDbContext _context;

        public PagosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var pagos = await _context.Pago
                .AsNoTracking()
                .Include(p => p.pedido)
                .OrderByDescending(p => p.fechaPago)
                .ToListAsync();

            return View(pagos);
        }

        [HttpGet("api/pagos")]
        public async Task<IActionResult> Listar()
        {
            var pagos = await _context.Pago
                .AsNoTracking()
                .Select(p => new
                {
                    p.Id,
                    p.pedidoId,
                    p.metodoPago,
                    p.codigoTransaccion,
                    p.monto,
                    p.estadoPago,
                    p.fechaPago
                })
                .ToListAsync();

            return Ok(pagos);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var pago = await _context.Pago
                .AsNoTracking()
                .Include(p => p.pedido)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pago == null)
                return NotFound();

            return View("Edit", pago);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            return RedirectToAction(nameof(Details),
                new { id });
        }
    }
}