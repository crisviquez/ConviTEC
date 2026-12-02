using System;
using ConviTEC.Estructuras;
using ConviTEC.Modelo;

namespace ConviTEC.Mensajeria
{
    public static class TiposMensaje
    {
        public const string SincronizarInventario = "SincronizarInventario";
        public const string SolicitarSincronizacion = "SolicitarSincronizacion";
        public const string SolicitarReserva = "SolicitarReserva";
        public const string RespuestaReserva = "RespuestaReserva";
        public const string ConfirmarReserva = "ConfirmarReserva";
        public const string CancelarReserva = "CancelarReserva";
    }

    // Envoltorio común para transportar mensajes JSON (por RabbitMQ, HTTP o en memoria).
    public class Mensaje
    {
        public string Tipo { get; set; }
        public string CodigoSedeEmisor { get; set; }
        public string Contenido { get; set; }
    }

    // Los DTO de mensajes usan arreglos (permitidos) en lugar de colecciones nativas.
    public class DetalleMensaje
    {
        public string CodigoProducto { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
    }

    public class SincronizarInventarioMensaje
    {
        public string CodigoSede { get; set; }
        public string CodigoProducto { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Categoria { get; set; }
        public decimal Precio { get; set; }
        public int Disponible { get; set; }
    }

    // Una sede que arranca pide a las demás que le envíen su inventario.
    public class SolicitarSincronizacionMensaje
    {
        public string CodigoSedeSolicitante { get; set; }
    }

    public class SolicitudReservaMensaje
    {
        public string IdPedido { get; set; }
        public string CodigoSedeSolicitante { get; set; }
        public string CodigoSedeProveedor { get; set; }
        public DetalleMensaje[] Detalles { get; set; }
    }

    // Detalles viaja de vuelta para poder cancelar una reserva que llega tarde.
    public class RespuestaReservaMensaje
    {
        public string IdPedido { get; set; }
        public string CodigoSedeProveedor { get; set; }
        public string CodigoSedeSolicitante { get; set; }
        public bool Aceptada { get; set; }
        public string Motivo { get; set; }
        public DetalleMensaje[] Detalles { get; set; }
    }

    public class ConfirmarReservaMensaje
    {
        public string IdPedido { get; set; }
        public string CodigoSedeSolicitante { get; set; }
        public string CodigoSedeProveedor { get; set; }
        public DetalleMensaje[] Detalles { get; set; }
    }

    public class CancelarReservaMensaje
    {
        public string IdPedido { get; set; }
        public string CodigoSedeSolicitante { get; set; }
        public string CodigoSedeProveedor { get; set; }
        public DetalleMensaje[] Detalles { get; set; }
    }

    public static class ConversorDetalles
    {
        public static DetalleMensaje[] A_Mensajes(ListaDinamica<DetallePedido> detalles)
        {
            if (detalles == null)
            {
                throw new ArgumentNullException("detalles");
            }
            DetalleMensaje[] resultado = new DetalleMensaje[detalles.Cantidad];
            for (int i = 0; i < detalles.Cantidad; i++)
            {
                DetallePedido detalle = detalles.Obtener(i);
                DetalleMensaje mensaje = new DetalleMensaje();
                mensaje.CodigoProducto = detalle.CodigoProducto;
                mensaje.Cantidad = detalle.Cantidad;
                mensaje.PrecioUnitario = detalle.PrecioUnitario;
                resultado[i] = mensaje;
            }
            return resultado;
        }

        public static ListaDinamica<DetallePedido> A_Detalles(DetalleMensaje[] mensajes)
        {
            ListaDinamica<DetallePedido> resultado = new ListaDinamica<DetallePedido>();
            if (mensajes == null)
            {
                return resultado;
            }
            for (int i = 0; i < mensajes.Length; i++)
            {
                DetalleMensaje detalle = mensajes[i];
                if (detalle != null)
                {
                    resultado.Agregar(new DetallePedido(detalle.CodigoProducto, detalle.Cantidad, detalle.PrecioUnitario));
                }
            }
            return resultado;
        }
    }
}
