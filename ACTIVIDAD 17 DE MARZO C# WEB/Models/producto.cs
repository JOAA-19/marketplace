using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text.Json.Serialization;

namespace ACTIVIDAD_17_DE_MARZO_C__WEB.Models
{
    public class producto
    {
        public int id { get; set; }
        public string nombre { get; set; }
        public string descripcion { get; set; }
        public int precio { get; set; }
        private string _rutaArchivo { get; set; }

        internal static void EstablecerRutaArchivo(string v)
        {
            throw new NotImplementedException();
        }

        public void establecerRutaArchivo(string rutaArchivo)
        {
            _rutaArchivo = rutaArchivo;
        }
        public List<producto> obtenerTodos()
        {
            if (!File.Exists(_rutaArchivo))
            {
                return new List<producto>();
            }
            var productosJson = File.ReadAllText(_rutaArchivo);
            return JsonConvert.DeserializeObject<List<producto>>(productosJson) ??
                new List<producto>();
        }
        public IActionResult details(int id)
        {
            var productos = obtenerTodos();
            var producto = productos.FirstOrDefault(p => p.id == id);
            if (producto == null)
            {
                return new NotFoundResult();
            }
            return new JsonResult(producto);
        }
        public producto obtenerporId(int id)
        {
            var listaproductos = obtenerTodos();
            return view(listaproductos);
        }

        private producto view(List<producto> listaproductos)
        {
            throw new NotImplementedException();
        }
        public void actualizar (producto producto)
        {
            var lista = obtenerTodos();

        }
    }
}