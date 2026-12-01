using ConviTEC.Estructuras;
using ConviTEC.Modelo;
using ConviTEC.Web.Dtos;
using ConviTEC.Web.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace ConviTEC.Web.Controllers
{
    [ApiController]
    [Route("api/estadisticas")]
    public class EstadisticasController : ControladorBase
    {
        public EstadisticasController(ContextoSede contexto) : base(contexto)
        {
        }

        // Producto con mayores ingresos (unidades vendidas x precio unitario).
        [HttpGet("estrella")]
        public IActionResult ProductoEstrella()
        {
            lock (Contexto.Sede)
            {
                IngresoProducto estrella = Contexto.Sede.Estadisticas.ProductoEstrella();
                EstrellaRespuesta dto = new EstrellaRespuesta();
                if (estrella == null)
                {
                    dto.HayVentas = false;
                    return Ok(dto);
                }
                dto.HayVentas = true;
                dto.CodigoProducto = estrella.CodigoProducto;
                dto.Nombre = Convertidor.NombreProducto(Contexto.Global, estrella.CodigoProducto);
                dto.UnidadesVendidas = estrella.UnidadesVendidas;
                dto.Ingreso = estrella.Ingreso;
                return Ok(dto);
            }
        }

        // Pedidos entregados con menor rendimiento (monto / minutos de traslado), del peor al mejor.
        [HttpGet("peores")]
        public IActionResult PeoresPedidos([FromQuery] int cantidad = 5)
        {
            if (cantidad <= 0)
            {
                return Error("La cantidad debe ser mayor que cero.");
            }
            lock (Contexto.Sede)
            {
                ListaDinamica<RendimientoPedido> peores = Contexto.Sede.Estadisticas.PeoresPedidos(cantidad);
                RendimientoRespuesta[] resultado = new RendimientoRespuesta[peores.Cantidad];
                for (int i = 0; i < peores.Cantidad; i++)
                {
                    resultado[i] = Convertidor.Rendimiento(peores.Obtener(i));
                }
                return Ok(resultado);
            }
        }
    }
}
