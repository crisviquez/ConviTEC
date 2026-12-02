using System;
using ConviTEC.Estructuras;
using ConviTEC.Grado;
using ConviTEC.Modelo;
using ConviTEC.Web.Dtos;
using ConviTEC.Web.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace ConviTEC.Web.Controllers
{
    // Distribución de pedidos: entregas pendientes, siguiente punto (Dijkstra) y recorridos de las salidas.
    [ApiController]
    [Route("api/entregas")]
    public class EntregasController : ControladorBase
    {
        public EntregasController(ContextoSede contexto) : base(contexto)
        {
        }

        // Estado actual: ubicación del vehículo, recorrido en curso, siguiente punto y pendientes.
        [HttpGet]
        public IActionResult Estado()
        {
            lock (Contexto.Sede)
            {
                GestorRecorridos recorridos = Contexto.Recorridos;
                EstadoEntregasRespuesta dto = new EstadoEntregasRespuesta();
                dto.UbicacionActual = recorridos.UbicacionActual;
                dto.ProximaSalida = GestorRecorridos.ProximaSalida(DateTime.Now);
                dto.RecorridoActual = Convertidor.Recorrido(recorridos.RecorridoActual);
                dto.Siguiente = Convertidor.Parada(recorridos.CalcularSiguiente(), Contexto.Global);
                dto.Pendientes = Convertidor.Pedidos(Contexto.Sede.Pedidos.ObtenerPendientes(), Contexto.Global);
                return Ok(dto);
            }
        }

        // Vista previa del recorrido completo desde la ubicación actual.
        [HttpGet("plan")]
        public IActionResult Plan()
        {
            lock (Contexto.Sede)
            {
                ResultadoPlanEntrega plan = Contexto.Recorridos.PlanCompleto();
                return Ok(Convertidor.Plan(Contexto.Recorridos.UbicacionActual, plan, Contexto.Global));
            }
        }

        [HttpGet("recorridos")]
        public IActionResult Recorridos()
        {
            lock (Contexto.Sede)
            {
                ListaDinamica<RecorridoEntrega> lista = Contexto.Recorridos.ObtenerRecorridos();
                RecorridoRespuesta[] resultado = new RecorridoRespuesta[lista.Cantidad];
                for (int i = 0; i < lista.Cantidad; i++)
                {
                    resultado[i] = Convertidor.Recorrido(lista.Obtener(i));
                }
                return Ok(resultado);
            }
        }

        [HttpPost("iniciar")]
        public IActionResult Iniciar()
        {
            RecorridoRespuesta dto = null;
            try
            {
                lock (Contexto.Sede)
                {
                    RecorridoEntrega recorrido = Contexto.Recorridos.IniciarRecorrido(DateTime.Now);
                    dto = Convertidor.Recorrido(recorrido);
                }
            }
            catch (InvalidOperationException ex)
            {
                return Error(ex.Message);
            }
            Contexto.Guardar();
            return Ok(dto);
        }

        // Entrega en el destino más cercano y recalcula desde la nueva ubicación.
        [HttpPost("entregar")]
        public IActionResult Entregar()
        {
            EntregaRespuesta dto = new EntregaRespuesta();
            try
            {
                lock (Contexto.Sede)
                {
                    RecorridoEntrega recorrido = Contexto.Recorridos.RecorridoActual;
                    ParadaRealizada parada = Contexto.Recorridos.EntregarSiguiente(DateTime.Now);
                    dto.Parada = Convertidor.ParadaRealizada(parada);
                    dto.Recorrido = Convertidor.Recorrido(recorrido);
                    if (parada == null)
                    {
                        dto.Mensaje = "No quedaban destinos alcanzables. Recorrido finalizado en " + recorrido.TiempoTotal + " minutos.";
                    }
                    else if (recorrido.Estado == EstadoRecorrido.Finalizado)
                    {
                        dto.Mensaje = "Entregado en " + parada.Destino + ". Recorrido finalizado: tiempo total " + recorrido.TiempoTotal + " minutos.";
                    }
                    else
                    {
                        dto.Mensaje = "Entregado en " + parada.Destino + " (" + parada.IdsPedidos.Cantidad + " pedido(s)). Tiempo acumulado: " + parada.MinutosAcumulados + " min.";
                    }
                }
            }
            catch (InvalidOperationException ex)
            {
                return Error(ex.Message);
            }
            Contexto.Guardar();
            return Ok(dto);
        }

        [HttpPost("finalizar")]
        public IActionResult Finalizar()
        {
            RecorridoRespuesta dto = null;
            try
            {
                lock (Contexto.Sede)
                {
                    dto = Convertidor.Recorrido(Contexto.Recorridos.FinalizarRecorrido(DateTime.Now));
                }
            }
            catch (InvalidOperationException ex)
            {
                return Error(ex.Message);
            }
            Contexto.Guardar();
            return Ok(dto);
        }
    }
}
