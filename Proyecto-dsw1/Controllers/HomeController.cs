using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto_dsw1.Data;
using Proyecto_dsw1.Models;
using System.Diagnostics;

namespace Proyecto_dsw1.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            if (User.IsInRole("Administrador"))
            {
                return RedirectToAction("Index", "Panel");
            }

            ViewBag.Categorias = await _context.Categoria
                .AsNoTracking()
                .OrderBy(c => c.Id)
                .ToListAsync();

            var productos = await _context.Producto
                .AsNoTracking()
                .Include(p => p.categoria)
                .Where(p => p.activo)
                .OrderBy(p => p.categoriaId)
                .ThenBy(p => p.Id)
                .ToListAsync();

            return View(productos);
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                if (User.IsInRole("Administrador"))
                {
                    return RedirectToAction("Index", "Panel");
                }

                return RedirectToAction(nameof(Index));
            }

            return View();
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Registro()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction(nameof(Index));
            }

            return View();
        }

        [HttpGet]
        public IActionResult Armas()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Contacto()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult RecuperarClave()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult RestablecerClave()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult AccesoDenegado()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CerrarSesion()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction(nameof(Login));
        }

        [AllowAnonymous]
        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id
                    ?? HttpContext.TraceIdentifier
            });
        }
    }
}