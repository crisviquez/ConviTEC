using ConviTEC.Estructuras;
using ConviTEC.Mensajeria;
using ConviTEC.Modelo;
using ConviTEC.Web.Dtos;
using ConviTEC.Web.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace ConviTEC.Web.Controllers
{
    [ApiController]
    [Route("api/pedidos")]
    public class PedidosController : ControladorBase
    {
        public PedidosController(ContextoSede contexto) : base(contexto)
        {
        }

        // Historial: todos los pedidos de la sede sin importar su estado.
        [HttpGet]
        public IActionResult Historial()
        {
            lock (Contexto.Sede)
            {
                return Ok(Convertidor.Pedidos(Contexto.Sede.Pedidos.ObtenerHistorial(), Contexto.Global));
            }
        }

        [HttpGet("pendientes")]
        public IActionResult Pendientes()
        {
            lock (Contexto.Sede)
            {
                return Ok(Convertidor.Pedidos(Contexto.Sede.Pedidos.ObtenerPendientes(), Contexto.Global));
            }
        }

        // Realizar un pedido. Siempre responde 200 con Aceptado true/false y la explicación.
        [HttpPost]
        public IActionResult Realizar([FromBody] PedidoSolicitud solicitud)
        {
            if (solicitud == null)
            {
                return Error("Faltan los datos del pedido.");
            }

            ListaDinamica<DetallePedido> solicitados = new ListaDinamica<DetallePedido>();
            if (solicitud.Productos != null)
            {
                for (int i = 0; i < solicitud.Productos.Length; i++)
                {
                    LineaPedidoSolicitud linea = solicitud.Productos[i];
                    if (linea != null)
                    {
                        solicitados.Agregar(new DetallePedido(linea.CodigoProducto, linea.Cantidad, 0));
                    }
                }
            }

            ResultadoPedido resultado = Contexto.Pedidos.RealizarPedido(solicitud.Destino, solicitados);

            ResultadoPedidoRespuesta dto = new ResultadoPedidoRespuesta();
            dto.Aceptado = resultado.Aceptado;
            dto.Mensaje = resultado.Mensaje;
            if (resultado.Pedido != null)
            {
                lock (Contexto.Sede)
                {
                    dto.Pedido = Convertidor.Pedido(resultado.Pedido, Contexto.Global);
                }
            }
            return Ok(dto);
        }
    }
}
