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
    [Authorize(Roles = "Administrador")]
    public class UsuariosController : Controller
    {
        private readonly AppDbContext _context;
        private readonly PasswordHasher<Usuario> _passwordHasher;

        public UsuariosController(AppDbContext context)
        {
            _context = context;
            _passwordHasher = new PasswordHasher<Usuario>();
        }

        // ==========================================
        // VISTAS ADMINISTRATIVAS
        // ==========================================

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new RegistrarUsuarioDto
            {
                fechaNacimiento = DateTime.Today.AddYears(-18)
            });
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (id <= 0)
                return RedirectToAction(nameof(Index));

            return View(new ActualizarUsuarioDto
            {
                Id = id
            });
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            if (id <= 0)
                return RedirectToAction(nameof(Index));

            return View(new Usuario
            {
                Id = id
            });
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            if (id <= 0)
                return RedirectToAction(nameof(Index));

            return View(new Usuario
            {
                Id = id
            });
        }

        // ==========================================
        // LISTAR USUARIOS
        // ==========================================

        [HttpGet("api/usuarios")]
        public async Task<IActionResult> Listar()
        {
            var usuarios = await _context.Usuarios
                .AsNoTracking()
                .Select(u => new
                {
                    u.Id,
                    u.nombre,
                    u.apellidos,
                    u.correo,
                    u.documentoIdentidad,
                    u.celular,
                    u.fechaNacimiento,
                    u.RolId,
                    rol = u.Rol != null ? u.Rol.Nombre : "",
                    u.activo,
                    u.correoVerificado,
                    u.ultimoAcceso,
                    u.fechaRegistro
                })
                .ToListAsync();

            return Ok(usuarios);
        }

        // ==========================================
        // BUSCAR USUARIO
        // ==========================================

        [HttpGet("api/usuarios/{id:int}")]
        public async Task<IActionResult> Buscar(int id)
        {
            var usuario = await _context.Usuarios
                .AsNoTracking()
                .Where(u => u.Id == id)
                .Select(u => new
                {
                    u.Id,
                    u.nombre,
                    u.apellidos,
                    u.correo,
                    u.documentoIdentidad,
                    u.celular,
                    u.fechaNacimiento,
                    u.RolId,
                    rol = u.Rol != null ? u.Rol.Nombre : "",
                    u.activo,
                    u.correoVerificado,
                    u.ultimoAcceso,
                    u.fechaRegistro
                })
                .FirstOrDefaultAsync();

            if (usuario == null)
            {
                return NotFound(new
                {
                    mensaje = "Usuario no encontrado"
                });
            }

            return Ok(usuario);
        }

        // ==========================================
        // ACTUALIZAR USUARIO
        // ==========================================

        [HttpPut("api/usuarios/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Actualizar(
            int id, [FromBody] ActualizarUsuarioDto dto)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            var usuario = await _context.Usuarios.FindAsync(id);

            if (usuario == null)
            {
                return NotFound(new
                {
                    mensaje = "Usuario no encontrado"
                });
            }

            var correo = dto.correo.Trim().ToLowerInvariant();
            var dni = dto.documentoIdentidad.Trim();

            bool correoEnUso = await _context.Usuarios
                .AnyAsync(u => u.correo == correo && u.Id != id);

            if (correoEnUso)
            {
                return Conflict(new
                {
                    mensaje = "El correo ya está registrado"
                });
            }

            bool dniEnUso = await _context.Usuarios
                .AnyAsync(u =>
                    u.documentoIdentidad == dni && u.Id != id);

            if (dniEnUso)
            {
                return Conflict(new
                {
                    mensaje = "El DNI ya está registrado"
                });
            }

            // El rol elegido debe existir en la tabla Rol
            if (!await _context.Roles.AnyAsync(r => r.Id == dto.RolId))
            {
                return BadRequest(new
                {
                    mensaje = "El rol seleccionado no existe"
                });
            }

            // No dejar el sistema sin administradores activos
            if (usuario.RolId == 1 && (dto.RolId != 1 || !dto.activo))
            {
                int otrosAdmins = await _context.Usuarios
                    .CountAsync(u => u.RolId == 1 && u.activo && u.Id != id);

                if (otrosAdmins == 0)
                {
                    return BadRequest(new
                    {
                        mensaje = "Debe quedar al menos un administrador activo"
                    });
                }
            }

            if (usuario.correo != correo)
            {
                usuario.correoVerificado = false;
            }

            usuario.nombre = dto.nombre.Trim();
            usuario.apellidos = dto.apellidos.Trim();
            usuario.correo = correo;
            usuario.documentoIdentidad = dni;
            usuario.celular = dto.celular.Trim();
            usuario.fechaNacimiento = dto.fechaNacimiento;
            usuario.activo = dto.activo;
            usuario.RolId = dto.RolId;

            if (!string.IsNullOrWhiteSpace(dto.clave))
            {
                usuario.clave = _passwordHasher.HashPassword(
                    usuario, dto.clave);
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Conflict(new
                {
                    mensaje = "No se pudo actualizar el usuario"
                });
            }

            return Ok(new
            {
                mensaje = "Usuario actualizado correctamente"
            });
        }

        // ==========================================
        // DESACTIVAR USUARIO
        // ==========================================

        [HttpDelete("api/usuarios/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);

            if (usuario == null)
            {
                return NotFound(new
                {
                    mensaje = "Usuario no encontrado"
                });
            }

            if (usuario.RolId == 1)
            {
                return BadRequest(new
                {
                    mensaje = "No se puede desactivar una cuenta administrativa"
                });
            }

            // Desactivación lógica.
            // Se conserva el registro en la base de datos.
            usuario.activo = false;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                mensaje = "Usuario desactivado correctamente"
            });
        }

        // ==========================================
        // INICIAR SESIÓN
        // ==========================================

        [AllowAnonymous]
        [HttpPost("api/usuarios/login")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(
            [FromBody] LoginDto dto)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            var correo = dto.correo.Trim().ToLowerInvariant();

            var usuario = await _context.Usuarios
                .Include(u => u.Rol)
                .FirstOrDefaultAsync(u => u.correo == correo);

            if (usuario == null || !usuario.activo)
            {
                return Unauthorized(new
                {
                    mensaje = "Correo o contraseña incorrectos"
                });
            }

            PasswordVerificationResult resultado;

            try
            {
                resultado = _passwordHasher.VerifyHashedPassword(
                    usuario,
                    usuario.clave,
                    dto.clave);
            }
            catch (FormatException)
            {
                resultado = PasswordVerificationResult.Failed;
            }

            if (resultado == PasswordVerificationResult.Failed)
            {
                return Unauthorized(new
                {
                    mensaje = "Correo o contraseña incorrectos"
                });
            }

            if (usuario.Rol == null ||
                (usuario.Rol.Nombre != "Administrador" &&
                 usuario.Rol.Nombre != "Cliente"))
            {
                return Unauthorized(new
                {
                    mensaje = "La cuenta no tiene un rol válido"
                });
            }

            if (resultado ==
                PasswordVerificationResult.SuccessRehashNeeded)
            {
                usuario.clave = _passwordHasher.HashPassword(
                    usuario, dto.clave);
            }

            usuario.ultimoAcceso = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var claims = new List<Claim>
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    usuario.Id.ToString()),

                new Claim(
                    ClaimTypes.Name,
                    $"{usuario.nombre} {usuario.apellidos}"),

                new Claim(
                    ClaimTypes.Email,
                    usuario.correo),

                new Claim(
                    ClaimTypes.Role,
                    usuario.Rol.Nombre)
            };

            var identidad = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identidad);

            var propiedades = new AuthenticationProperties
            {
                IsPersistent = dto.recordarSesion,
                AllowRefresh = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(30)
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                propiedades);

            string redireccion = usuario.RolId == 1
                ? "/Panel/Index"
                : "/Home/Index";

            return Ok(new
            {
                mensaje = "Inicio de sesión correcto",
                usuario.Id,
                usuario.nombre,
                usuario.apellidos,
                usuario.RolId,
                rol = usuario.Rol.Nombre,
                redireccion
            });
        }

        // ==========================================
        // CREAR USUARIO DESDE EL PANEL (elige el rol)
        // ==========================================

        [HttpPost("api/usuarios")]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> Crear(
            [FromBody] RegistrarUsuarioDto dto)
            => GuardarUsuario(dto, dto.RolId);

        // ==========================================
        // REGISTRAR NUEVO CLIENTE (registro público: siempre Cliente)
        // ==========================================

        [AllowAnonymous]
        [HttpPost("api/usuarios/registrar")]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> Registrar(
            [FromBody] RegistrarUsuarioDto dto)
            => GuardarUsuario(dto, 2);

        private async Task<IActionResult> GuardarUsuario(
            RegistrarUsuarioDto dto, int rolId)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            var correo = dto.correo.Trim().ToLowerInvariant();
            var dni = dto.documentoIdentidad.Trim();

            bool correoExiste = await _context.Usuarios
                .AnyAsync(u => u.correo == correo);

            if (correoExiste)
            {
                return Conflict(new
                {
                    mensaje = "El correo ya está registrado"
                });
            }

            bool dniExiste = await _context.Usuarios
                .AnyAsync(u => u.documentoIdentidad == dni);

            if (dniExiste)
            {
                return Conflict(new
                {
                    mensaje = "El DNI ya está registrado"
                });
            }

            // El rol debe existir en la tabla Rol
            if (!await _context.Roles.AnyAsync(r => r.Id == rolId))
            {
                return BadRequest(new
                {
                    mensaje = "El rol seleccionado no existe"
                });
            }

            var usuario = new Usuario
            {
                nombre = dto.nombre.Trim(),
                apellidos = dto.apellidos.Trim(),
                correo = correo,
                documentoIdentidad = dni,
                celular = dto.celular.Trim(),
                fechaNacimiento = dto.fechaNacimiento,
                RolId = rolId,
                activo = true,
                correoVerificado = false,
                ultimoAcceso = null,
                fechaRegistro = DateTime.UtcNow
            };

            usuario.clave = _passwordHasher.HashPassword(
                usuario,
                dto.clave);

            _context.Usuarios.Add(usuario);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Conflict(new
                {
                    mensaje = "No se pudo registrar la cuenta"
                });
            }

            return StatusCode(201, new
            {
                mensaje = "Cuenta creada correctamente",
                usuario.Id,
                usuario.nombre,
                usuario.apellidos,
                usuario.correo,
                usuario.RolId,
                rol = rolId == 1 ? "Administrador" : "Cliente",
                redireccion = "/Home/Login"
            });
        }
    }
}