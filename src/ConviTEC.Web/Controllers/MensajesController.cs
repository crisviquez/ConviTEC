using ConviTEC.Mensajeria;
using ConviTEC.Web.Dtos;
using ConviTEC.Web.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace ConviTEC.Web.Controllers
{
    // Buzón de mensajes entre sedes cuando se usa el transporte HTTP (con RabbitMQ no se usa).
    // Solo encola el mensaje; un hilo de la mensajería lo procesa en orden.
    [ApiController]
    [Route("api/mensajes")]
    public class MensajesController : ControladorBase
    {
        public MensajesController(ContextoSede contexto) : base(contexto)
        {
        }

        [HttpPost]
        public IActionResult Recibir([FromBody] Mensaje mensaje)
        {
            if (Contexto.TransporteHttp == null)
            {
                return StatusCode(503, new ErrorRespuesta("Esta sede no usa el transporte HTTP."));
            }
            if (mensaje == null || mensaje.Tipo == null)
            {
                return Error("Mensaje inválido.");
            }
            Contexto.TransporteHttp.Recibir(mensaje);
            return Accepted();
        }
    }
}
