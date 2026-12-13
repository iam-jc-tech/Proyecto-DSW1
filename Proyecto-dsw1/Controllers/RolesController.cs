using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto_dsw1.Data;

namespace Proyecto_dsw1.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class RolesController : Controller
    {
        private readonly AppDbContext _context;

        public RolesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("api/roles")]
        public async Task<IActionResult> Listar()
        {
            var roles = await _context.Roles
                .AsNoTracking()
                .OrderBy(r => r.Id)
                .Select(r => new
                {
                    r.Id,
                    r.Nombre
                })
                .ToListAsync();

            return Ok(roles);
        }

        [HttpGet("api/roles/{id:int}")]
        public async Task<IActionResult> Buscar(int id)
        {
            var rol = await _context.Roles
                .AsNoTracking()
                .Where(r => r.Id == id)
                .Select(r => new
                {
                    r.Id,
                    r.Nombre
                })
                .FirstOrDefaultAsync();

            if (rol == null)
            {
                return NotFound(new
                {
                    mensaje = "Rol no encontrado."
                });
            }

            return Ok(rol);
        }
    }
}