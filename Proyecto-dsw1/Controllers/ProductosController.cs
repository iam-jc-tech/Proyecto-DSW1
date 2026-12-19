using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Proyecto_dsw1.Models;
using Proyecto_dsw1.Repositories;

namespace Proyecto_dsw1.Controllers
{
    // Vistas: /Productos   |   API: api/productos
    public class ProductosController : CrudController<Producto>
    {
        private readonly ProductoRepository _productoRepository;
        private readonly GraficoRepository _graficoRepository;

        public ProductosController(
            IRepository<Producto> repository,
            ProductoRepository productoRepository,
            GraficoRepository graficoRepository)
            : base(repository)
        {
            _productoRepository = productoRepository;
            _graficoRepository = graficoRepository;
        }

        // =====================================================
        // GRÁFICOS DE PRODUCTOS
        // Vista: /Productos/Graficos  (dibuja con Chart.js)
        // API:   GET api/productos/graficos  (datos desde SP)
        // =====================================================

        [HttpGet]
        public IActionResult Graficos()
        {
            return View();
        }

        [HttpGet("api/productos/graficos")]
        public async Task<IActionResult> DatosGraficos()
        {
            var porCategoria = await _graficoRepository.ProductosPorCategoriaSP();
            var masVendidos = await _graficoRepository.ProductosMasVendidosSP(5);
            var stockBajo = await _graficoRepository.ProductosStockBajoSP(10);

            return Ok(new
            {
                porCategoria,
                masVendidos,
                stockBajo
            });
        }

        // El Index genérico (vía JavaScript) se reemplaza por el Index paginado con SP
        [NonAction]
        public override IActionResult Index()
        {
            return RedirectToAction(nameof(Index), new { page = 1 });
        }

        // GET: Productos?page=1&nombre=...
        // Paginación con procedimiento almacenado
        [HttpGet]
        public async Task<IActionResult> Index(int page = 1, string? nombre = null)
        {
            int pageSize = 5;
            if (page < 1) page = 1;

            var (productos, totalRegistros) = await _productoRepository
                .ObtenerProductosPaginadosSP(page, pageSize, nombre);

            ViewBag.PaginaActual = page;
            ViewBag.TotalPaginas = (int)Math.Ceiling((double)totalRegistros / pageSize);
            ViewBag.TotalRegistros = totalRegistros;
            ViewBag.Nombre = nombre;

            return View(productos);
        }

        // =====================================================
        // API REST - LISTAR PAGINADO (procedimiento almacenado)
        // GET api/productos/paginado?page=1&pageSize=5&nombre=
        // =====================================================

        [AllowAnonymous]
        [HttpGet("api/productos/paginado")]
        public async Task<IActionResult> ListarPaginado(
            int page = 1, int pageSize = 5, string? nombre = null)
        {
            if (page < 1 || pageSize < 1 || pageSize > 100)
            {
                return BadRequest(new
                {
                    mensaje = "page debe ser >= 1 y pageSize entre 1 y 100"
                });
            }

            var (productos, totalRegistros) = await _productoRepository
                .ObtenerProductosPaginadosSP(page, pageSize, nombre);

            return Ok(new
            {
                productos,
                totalRegistros,
                paginaActual = page,
                totalPaginas = (int)Math.Ceiling((double)totalRegistros / pageSize)
            });
        }

        // =====================================================
        // API REST - REGISTRAR CON PROCEDIMIENTO ALMACENADO
        // POST api/productos/sp
        // =====================================================

        [HttpPost("api/productos/sp")]
        public async Task<IActionResult> RegistrarSP([FromBody] Producto producto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            await _productoRepository.AgregarProductoSP(producto);

            return CreatedAtAction(
                nameof(Buscar),
                new { id = producto.Id },
                producto);
        }
    }
}
