using System;

namespace ConviTEC.Web.Dtos
{
    // Lo que la API devuelve al frontend (se serializa a JSON).

    public class ErrorRespuesta
    {
        public string Mensaje { get; set; }

        public ErrorRespuesta(string mensaje)
        {
            Mensaje = mensaje;
        }
    }

    public class SedeResumenRespuesta
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Ubicacion { get; set; }
        public string Vertice { get; set; }
        public string Url { get; set; }
    }

    public class SedeInfoRespuesta
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Ubicacion { get; set; }
        public string Vertice { get; set; }
        public string Mensajeria { get; set; }
        public bool MensajeriaConectada { get; set; }
        public string ProximaSalida { get; set; }
        public SedeResumenRespuesta[] Sedes { get; set; }
    }

    public class ItemInventarioRespuesta
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Categoria { get; set; }
        public decimal Precio { get; set; }
        public int Cantidad { get; set; }
        public int Reservada { get; set; }
        public int Disponible { get; set; }
    }

    public class ExistenciaRespuesta
    {
        public string CodigoSede { get; set; }
        public int Cantidad { get; set; }
    }

    public class ProductoGlobalRespuesta
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Categoria { get; set; }
        public decimal Precio { get; set; }
        public int Total { get; set; }
        public ExistenciaRespuesta[] Existencias { get; set; }
    }

    public class DetalleRespuesta
    {
        public string CodigoProducto { get; set; }
        public string Nombre { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Monto { get; set; }
    }

    public class PedidoRespuesta
    {
        public string Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Estado { get; set; }
        public string Destino { get; set; }
        public string[] SedesParticipantes { get; set; }
        public DetalleRespuesta[] Detalles { get; set; }
        public decimal MontoTotal { get; set; }
        public int TiempoTraslado { get; set; }
        public string Motivo { get; set; }
    }

    public class ResultadoPedidoRespuesta
    {
        public bool Aceptado { get; set; }
        public string Mensaje { get; set; }
        public PedidoRespuesta Pedido { get; set; }
    }

    public class VentaRespuesta
    {
        public DateTime Fecha { get; set; }
        public string IdPedido { get; set; }
        public string CodigoProducto { get; set; }
        public string Nombre { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal MontoTotal { get; set; }
    }

    public class HistorialVentasRespuesta
    {
        public VentaRespuesta[] Ventas { get; set; }
        public decimal TotalIngresos { get; set; }
    }

    public class EstrellaRespuesta
    {
        public bool HayVentas { get; set; }
        public string CodigoProducto { get; set; }
        public string Nombre { get; set; }
        public int UnidadesVendidas { get; set; }
        public decimal Ingreso { get; set; }
    }

    public class RendimientoRespuesta
    {
        public string IdPedido { get; set; }
        public string Destino { get; set; }
        public decimal Monto { get; set; }
        public int TiempoTraslado { get; set; }
        public decimal Rendimiento { get; set; }
        public bool SinTraslado { get; set; }
    }

    public class AristaRespuesta
    {
        public string Origen { get; set; }
        public string Destino { get; set; }
        public int Minutos { get; set; }
    }

    public class VerticeSedeRespuesta
    {
        public string Codigo { get; set; }
        public string Vertice { get; set; }
    }

    public class GrafoRespuesta
    {
        public string UbicacionSede { get; set; }
        public string[] Vertices { get; set; }
        public AristaRespuesta[] Aristas { get; set; }
        public VerticeSedeRespuesta[] Sedes { get; set; }
    }

    public class DestinoRespuesta
    {
        public string Nombre { get; set; }
        public bool Alcanzable { get; set; }
        public int Minutos { get; set; }
        public bool EsSede { get; set; }
    }

    public class CaminoRespuesta
    {
        public string Origen { get; set; }
        public string Destino { get; set; }
        public bool Alcanzable { get; set; }
        public int Minutos { get; set; }
        public string[] Camino { get; set; }
    }

    public class ParadaRespuesta
    {
        public string Destino { get; set; }
        public int Minutos { get; set; }
        public int MinutosAcumulados { get; set; }
        public string[] Camino { get; set; }
        public PedidoRespuesta[] Pedidos { get; set; }
    }

    public class PlanRespuesta
    {
        public string Origen { get; set; }
        public ParadaRespuesta[] Paradas { get; set; }
        public int TiempoTotal { get; set; }
        public PedidoRespuesta[] Inalcanzables { get; set; }
    }

    public class ParadaRealizadaRespuesta
    {
        public string Destino { get; set; }
        public int Minutos { get; set; }
        public int MinutosAcumulados { get; set; }
        public DateTime Fecha { get; set; }
        public string[] Camino { get; set; }
        public string[] IdsPedidos { get; set; }
    }

    public class RecorridoRespuesta
    {
        public string Id { get; set; }
        public string Salida { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public string Estado { get; set; }
        public string UbicacionInicial { get; set; }
        public string UbicacionActual { get; set; }
        public int TiempoTotal { get; set; }
        public int PedidosEntregados { get; set; }
        public ParadaRealizadaRespuesta[] Paradas { get; set; }
    }

    public class EstadoEntregasRespuesta
    {
        public string UbicacionActual { get; set; }
        public string ProximaSalida { get; set; }
        public RecorridoRespuesta RecorridoActual { get; set; }
        public ParadaRespuesta Siguiente { get; set; }
        public PedidoRespuesta[] Pendientes { get; set; }
    }

    public class EntregaRespuesta
    {
        public string Mensaje { get; set; }
        public ParadaRealizadaRespuesta Parada { get; set; }
        public RecorridoRespuesta Recorrido { get; set; }
    }

    public class OperacionRespuesta
    {
        public string Mensaje { get; set; }

        public OperacionRespuesta(string mensaje)
        {
            Mensaje = mensaje;
        }
    }
}
