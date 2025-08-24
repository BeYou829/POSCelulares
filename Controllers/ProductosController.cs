using Microsoft.AspNetCore.Mvc;
using POSCelulares.Abstractions.Interfaces.Services;
using POSCelulares.Models.Categoria;
using POSCelulares.Shared;

namespace POSCelulares.Controllers
{
    public class ProductosController(ICategoriaService categoriaService) : Controller
    {
        public async Task<IActionResult> Index()
        {
            Result<ICollection<CategoriaDTO>> result = await categoriaService.GetAllAsync();
            
            if (result.Success)
            {
                ViewBag.Categories = result.Value; // ahora sí es ICollection<CategoriaDTO>
            }
            else
            {
                ViewBag.Categories = new List<CategoriaDTO>(); // fallback si falla
                TempData["Error"] = result.Message;
            }
            return View();
        }
    }
}
