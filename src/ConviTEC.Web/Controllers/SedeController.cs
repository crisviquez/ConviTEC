using System;
using ConviTEC.Grado;
using ConviTEC.Persistencia;
using ConviTEC.Web.Dtos;
using ConviTEC.Web.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace ConviTEC.Web.Controllers
{
    [ApiController]
    [Route("api/sede")]
    public class SedeController : ControladorBase
    {
        public SedeController(ContextoSede contexto) : base(contexto)
        {
        }

        // Datos de la sede que atiende esta instancia y estado de la mensajería.
        [HttpGet]
        public IActionResult Obtener()
        {
            SedeInfoRespuesta dto = new SedeInfoRespuesta();
            dto.Codigo = Contexto.Configuracion.Sede.Codigo;
            dto.Nombre = Contexto.Configuracion.Sede.Nombre;
            dto.Ubicacion = Contexto.Configuracion.Sede.Ubicacion;
            dto.Vertice = Contexto.Recorridos.UbicacionSede;
            dto.Mensajeria = Contexto.EstadoMensajeria;
            dto.MensajeriaConectada = Contexto.MensajeriaConectada;
            dto.ProximaSalida = GestorRecorridos.ProximaSalida(DateTime.Now);
            dto.Sedes = new SedeResumenRespuesta[Contexto.SedesRed.Cantidad];
            for (int i = 0; i < Contexto.SedesRed.Cantidad; i++)
            {
                SedeConfigurada sede = Contexto.SedesRed.Obtener(i);
                SedeResumenRespuesta resumen = new SedeResumenRespuesta();
                resumen.Codigo = sede.Sede.Codigo;
                resumen.Nombre = sede.Sede.Nombre;
                resumen.Ubicacion = sede.Sede.Ubicacion;
                resumen.Vertice = sede.Vertice;
                resumen.Url = sede.Url;
                dto.Sedes[i] = resumen;
            }
            return Ok(dto);
        }
    }
}
