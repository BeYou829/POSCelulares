using Microsoft.AspNetCore.Mvc;

namespace POSCelulares.Controllers
{
    public class ProductosController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
