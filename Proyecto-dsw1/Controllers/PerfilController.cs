using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto_dsw1.Data;
using Proyecto_dsw1.DTOs;
using Proyecto_dsw1.Models;
using System.Security.Claims;

namespace Proyecto_dsw1.Controllers
{
    [Authorize(Roles = "Cliente")]
    public class PerfilController : Controller
    {
        private readonly AppDbContext _context;
        private readonly PasswordHasher<Usuario> _hasher;

        public PerfilController(AppDbContext context)
        {
            _context = context;
            _hasher = new PasswordHasher<Usuario>();
        }

        private async Task<Usuario?> ObtenerUsuario()
        {
            var claim = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(claim, out int id))
                return null;

            return await _context.Usuarios
                .FirstOrDefaultAsync(u =>
                    u.Id == id &&
                    u.activo &&
                    u.RolId == 2);
        }

        private void CargarDatos(Usuario usuario)
        {
            ViewBag.NombreCompleto =
                usuario.nombre + " " + usuario.apellidos;

            ViewBag.Correo = usuario.correo;
            ViewBag.Dni = usuario.documentoIdentidad;

            ViewBag.FechaNacimiento =
                usuario.fechaNacimiento.ToString("dd/MM/yyyy");

            ViewBag.FechaRegistro =
                usuario.fechaRegistro.ToString("dd/MM/yyyy");
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var usuario = await ObtenerUsuario();

            if (usuario == null)
                return Unauthorized();

            CargarDatos(usuario);

            return View(new ActualizarPerfilDto
            {
                nombre = usuario.nombre,
                apellidos = usuario.apellidos,
                celular = usuario.celular
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(
            ActualizarPerfilDto dto)
        {
            var usuario = await ObtenerUsuario();

            if (usuario == null)
                return Unauthorized();

            CargarDatos(usuario);

            if (!ModelState.IsValid)
                return View(dto);

            usuario.nombre = dto.nombre.Trim();
            usuario.apellidos = dto.apellidos.Trim();
            usuario.celular = dto.celular.Trim();

            await _context.SaveChangesAsync();

            var autenticacion =
                await HttpContext.AuthenticateAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme);

            var claims = new List<Claim>
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    usuario.Id.ToString()),

                new Claim(
                    ClaimTypes.Name,
                    usuario.nombre + " " + usuario.apellidos),

                new Claim(
                    ClaimTypes.Email,
                    usuario.correo),

                new Claim(
                    ClaimTypes.Role,
                    "Cliente")
            };

            var identidad = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identidad),
                autenticacion.Properties);

            TempData["Exito"] =
                "Tus datos se actualizaron correctamente.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Seguridad()
        {
            var usuario = await ObtenerUsuario();

            if (usuario == null)
                return Unauthorized();

            CargarDatos(usuario);

            return View(new CambiarClaveDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Seguridad(
            CambiarClaveDto dto)
        {
            var usuario = await ObtenerUsuario();

            if (usuario == null)
                return Unauthorized();

            CargarDatos(usuario);

            if (!ModelState.IsValid)
                return View(dto);

            PasswordVerificationResult resultado;

            try
            {
                resultado = _hasher.VerifyHashedPassword(
                    usuario,
                    usuario.clave,
                    dto.claveActual);
            }
            catch (FormatException)
            {
                resultado = PasswordVerificationResult.Failed;
            }

            if (resultado == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError(
                    nameof(dto.claveActual),
                    "La contraseña actual es incorrecta.");

                return View(dto);
            }

            if (dto.claveActual == dto.nuevaClave)
            {
                ModelState.AddModelError(
                    nameof(dto.nuevaClave),
                    "La nueva contraseña debe ser diferente.");

                return View(dto);
            }

            usuario.clave = _hasher.HashPassword(
                usuario,
                dto.nuevaClave);

            await _context.SaveChangesAsync();

            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            TempData["Exito"] =
                "Contraseña actualizada. Inicia sesión nuevamente.";

            return RedirectToAction("Login", "Home");
        }
    }
}