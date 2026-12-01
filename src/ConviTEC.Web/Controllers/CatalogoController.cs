using ConviTEC.Estructuras;
using ConviTEC.Modelo;
using ConviTEC.Web.Dtos;
using ConviTEC.Web.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace ConviTEC.Web.Controllers
{
    // Catálogo global: todos los productos de ConviTEC y lo disponible en cada sede
    // (según la última sincronización recibida por mensajes).
    [ApiController]
    [Route("api/catalogo")]
    public class CatalogoController : ControladorBase
    {
        public CatalogoController(ContextoSede contexto) : base(contexto)
        {
        }

        [HttpGet]
        public IActionResult Listar()
        {
            lock (Contexto.Sede)
            {
                ListaDinamica<ProductoGlobal> catalogo = Contexto.Global.ListarCatalogo();
                ProductoGlobalRespuesta[] resultado = new ProductoGlobalRespuesta[catalogo.Cantidad];
                for (int i = 0; i < catalogo.Cantidad; i++)
                {
                    resultado[i] = Convertidor.ProductoGlobal(catalogo.Obtener(i));
                }
                return Ok(resultado);
            }
        }
    }
}
