using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Proyecto_dsw1.Repositories;
using Proyecto_dsw1.Data;

namespace Proyecto_dsw1.Controllers
{
    [Authorize(Roles = "Administrador")]
    [AutoValidateAntiforgeryToken]
    public abstract class CrudController<T> : Controller
        where T : class, new()
    {
        protected readonly IRepository<T> _repository;

        protected CrudController(IRepository<T> repository)
        {
            _repository = repository;
        }

        // =====================================================
        // VISTAS
        // =====================================================

        [HttpGet]
        public virtual IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public virtual IActionResult Create()
        {
            return View(new T());
        }

        [HttpGet]
        public virtual IActionResult Edit(int id)
        {
            return VistaConId(id);
        }

        [HttpGet]
        public virtual IActionResult Details(int id)
        {
            return VistaConId(id);
        }

        [HttpGet]
        public virtual IActionResult Delete(int id)
        {
            return VistaConId(id);
        }

        protected IActionResult VistaConId(int id)
        {
            if (id <= 0)
            {
                return RedirectToAction(nameof(Index));
            }

            var modelo = new T();

            typeof(T).GetProperty("Id")
                ?.SetValue(modelo, id);

            return View(modelo);
        }

        // =====================================================
        // API REST - LISTAR
        // =====================================================

        [HttpGet("api/[controller]")]
        public virtual async Task<IActionResult> Listar()
        {
            var registros = await _repository.ListarAsync();

            return Ok(registros);
        }

        // =====================================================
        // API REST - BUSCAR
        // =====================================================

        [HttpGet("api/[controller]/{id:int}")]
        public virtual async Task<IActionResult> Buscar(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    mensaje = "Identificador no válido"
                });
            }

            var registro = await _repository
                .BuscarPorIdAsync(id);

            if (registro == null)
            {
                return NotFound(new
                {
                    mensaje = "Registro no encontrado"
                });
            }

            return Ok(registro);
        }

        // =====================================================
        // API REST - REGISTRAR
        // =====================================================

        [HttpPost("api/[controller]")]
        public virtual async Task<IActionResult> Registrar(
            [FromBody] T entidad)
        {
            if (entidad == null)
            {
                return BadRequest(new
                {
                    mensaje = "Los datos son obligatorios"
                });
            }

            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var propiedadId = typeof(T).GetProperty("Id");

            if (propiedadId?.PropertyType == typeof(int))
            {
                propiedadId.SetValue(entidad, 0);
            }

            var registro = await _repository
                .RegistrarAsync(entidad);

            return StatusCode(201, registro);
        }

        // =====================================================
        // API REST - ACTUALIZAR
        // =====================================================

        [HttpPut("api/[controller]/{id:int}")]
        public virtual async Task<IActionResult> Actualizar(
            int id,
            [FromBody] T entidad)
        {
            if (id <= 0 || entidad == null)
            {
                return BadRequest(new
                {
                    mensaje = "Datos no válidos"
                });
            }

            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var existente = await _repository
                .BuscarPorIdAsync(id);

            if (existente == null)
            {
                return NotFound(new
                {
                    mensaje = "Registro no encontrado"
                });
            }

            var propiedadId = typeof(T).GetProperty("Id");

            if (propiedadId == null)
            {
                return BadRequest(new
                {
                    mensaje = "La entidad no tiene una propiedad Id"
                });
            }

            propiedadId.SetValue(entidad, id);

            var context = HttpContext.RequestServices
                .GetRequiredService<AppDbContext>();

            context.Entry(existente)
                .CurrentValues.SetValues(entidad);

            await context.SaveChangesAsync();

            return Ok(new
            {
                mensaje = "Registro actualizado correctamente"
            });
        }

        // =====================================================
        // API REST - ELIMINAR
        // =====================================================

        [HttpDelete("api/[controller]/{id:int}")]
        public virtual async Task<IActionResult> Eliminar(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    mensaje = "Identificador no válido"
                });
            }

            var eliminado = await _repository
                .EliminarAsync(id);

            if (!eliminado)
            {
                return NotFound(new
                {
                    mensaje = "Registro no encontrado"
                });
            }

            return Ok(new
            {
                mensaje = "Registro eliminado correctamente"
            });
        }
    }
}