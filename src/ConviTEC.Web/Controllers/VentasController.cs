using ConviTEC.Estructuras;
using ConviTEC.Modelo;
using ConviTEC.Web.Dtos;
using ConviTEC.Web.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace ConviTEC.Web.Controllers
{
    [ApiController]
    [Route("api/ventas")]
    public class VentasController : ControladorBase
    {
        public VentasController(ContextoSede contexto) : base(contexto)
        {
        }

        // Historial de ventas de la sede: productos, cantidades, precios, fechas y montos.
        [HttpGet]
        public IActionResult Historial()
        {
            lock (Contexto.Sede)
            {
                ListaDinamica<Venta> ventas = Contexto.Sede.Ventas.ObtenerTodas();
                HistorialVentasRespuesta dto = new HistorialVentasRespuesta();
                dto.Ventas = new VentaRespuesta[ventas.Cantidad];
                for (int i = 0; i < ventas.Cantidad; i++)
                {
                    dto.Ventas[i] = Convertidor.Venta(ventas.Obtener(i), Contexto.Global);
                }
                dto.TotalIngresos = Contexto.Sede.Ventas.TotalIngresos();
                return Ok(dto);
            }
        }
    }
}
