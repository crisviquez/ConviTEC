using ConviTEC.Web.Dtos;
using ConviTEC.Web.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace ConviTEC.Web.Controllers
{
    // Comparte el contexto de la sede y la forma de responder errores en todos los controladores.
    public abstract class ControladorBase : ControllerBase
    {
        protected ContextoSede Contexto { get; private set; }

        protected ControladorBase(ContextoSede contexto)
        {
            Contexto = contexto;
        }

        protected IActionResult Error(string mensaje)
        {
            return BadRequest(new ErrorRespuesta(LimpiarMensaje(mensaje)));
        }

        // Quita el "(Parameter 'x')" que .NET agrega al mensaje de ArgumentException.
        protected string LimpiarMensaje(string mensaje)
        {
            if (mensaje == null)
            {
                return "";
            }
            int posicion = mensaje.IndexOf(" (Parameter");
            if (posicion > 0)
            {
                return mensaje.Substring(0, posicion);
            }
            return mensaje;
        }
    }
}
