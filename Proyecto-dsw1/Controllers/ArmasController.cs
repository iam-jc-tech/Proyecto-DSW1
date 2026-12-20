using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto_dsw1.Data;

namespace Proyecto_dsw1.Controllers
{
    [Authorize]
    public class ArmasController : Controller
    {
        private readonly AppDbContext _context;

        public ArmasController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Cortas()
        {
            var fichas = await _context.FichaInformativa
                .AsNoTracking()
                .Where(f => f.Activo && f.Tipo == "Corta")
                .OrderBy(f => f.Codigo)
                .ToListAsync();

            return View(fichas);
        }

        [HttpGet]
        public async Task<IActionResult> Largas()
        {
            var fichas = await _context.FichaInformativa
                .AsNoTracking()
                .Where(f => f.Activo && f.Tipo == "Larga")
                .OrderBy(f => f.Codigo)
                .ToListAsync();

            return View(fichas);
        }

        [HttpGet]
        public IActionResult Almacenamiento()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Responsabilidad()
        {
            return View();
        }
    }
}