using ACTIVIDAD_17_DE_MARZO_C__WEB.Models;
using Microsoft.AspNetCore.Mvc;

namespace ACTIVIDAD_17_DE_MARZO_C__WEB.Controllers
{
    public class ProductoController : Controller
    {
        private readonly IWebHostEnvironment _env;
        producto _producto = new producto();

        public ProductoController(IWebHostEnvironment env)
        {
            _env = env;
            producto.EstablecerRutaArchivo(Path.Combine(_env.ContentRootPath,"productos.json"));
        }

        public IActionResult Index()
        {   var listaProductos = _producto.obtenerTodos();
            return View(listaProductos);
        }
    }
}
