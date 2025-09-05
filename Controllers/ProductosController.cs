using Microsoft.AspNetCore.Mvc;
using POSCelulares.Abstractions.Interfaces.Services;
using POSCelulares.Models.Categoria;
using POSCelulares.Models.Producto;

namespace POSCelulares.Controllers
{
    public class ProductosController(ICategoriaService categoriaService, IProductoService productoService) : Controller
    {
        private readonly ICategoriaService _categoriaService = categoriaService;
        private readonly IProductoService _productoService = productoService;

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var categories = await _categoriaService.GetAllAsync();
            if (categories.Success && categories.Value != null)
            {
                ViewBag.Categories = categories.Value;
                ViewBag.CategoriesCount = categories.Value?.Count;
            }
            else
            {
                ViewBag.Categories = new List<CategoriaDTO>() { new() { Id = 0, Nombre = "N/A" } };
                ViewBag.CategoriesCount = 1;
            }

            var products = await _productoService.GetAllAsync();
            var totalProductsvalue = await _productoService.GetProductsTotalValue();
            ViewBag.ProductsCount = products.Success && products.Value != null ? products.Value?.Count : 0;
            ViewBag.ProductsTotal = totalProductsvalue.Success ? totalProductsvalue.Value : 0;

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(SaveProductoDTO entity)
        {
            var result = await _productoService.AddAsync(entity);
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Edit(SaveProductoDTO entity)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _productoService.UpdateAsync(entity.Id, entity);
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Export(string formato)
        {
            var fileBytes = await _productoService.GenerarReporteAsync(formato);

            string contentType;
            string fileName;

            switch (formato.ToLower())
            {
                case "csv":
                    contentType = "text/csv";
                    fileName = "products.csv";
                    break;

                case "excel":
                    contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    fileName = "products.xlsx";
                    break;

                case "pdf":
                    contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    fileName = "products.pdf";
                    break;

                default:
                    return BadRequest("Formato no soportado");
            }

            return File(fileBytes, contentType, fileName);
        }
        [HttpGet]
        public async Task<IActionResult> Search(string filter)
        {
            var products = await _productoService.GetProductsFilterBy(filter);
            return products.Success && products.Value != null ? Json(products.Value) : Json(string.Empty);
        }
    }
}
