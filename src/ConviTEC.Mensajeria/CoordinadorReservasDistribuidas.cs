using System;
using System.Threading;
using ConviTEC.Estructuras;
using ConviTEC.Modelo;

namespace ConviTEC.Mensajeria
{
    public class ResultadoReservaDistribuida
    {
        public bool TodasAceptadas { get; set; }
        public bool TiempoAgotado { get; set; }
        public string Motivo { get; set; }
        public ListaDinamica<string> SedesAceptadas { get; set; }

        public ResultadoReservaDistribuida()
        {
            TodasAceptadas = false;
            TiempoAgotado = false;
            Motivo = "";
            SedesAceptadas = new ListaDinamica<string>();
        }
    }

    // Estado interno de un pedido que espera respuestas de otras sedes.
    internal class EstadoReservaDistribuida
    {
        public string IdPedido;
        public ListaDinamica<SolicitudReservaMensaje> Solicitudes;
        public ListaDinamica<string> SedesRespondieron;
        public ListaDinamica<string> SedesAceptadas;
        public ListaDinamica<string> Motivos;
        public bool Finalizada;
        public bool Confirmada;
        public ManualResetEventSlim Completo;

        public EstadoReservaDistribuida(string idPedido, ListaDinamica<SolicitudReservaMensaje> solicitudes)
        {
            IdPedido = idPedido;
            Solicitudes = solicitudes;
            SedesRespondieron = new ListaDinamica<string>();
            SedesAceptadas = new ListaDinamica<string>();
            Motivos = new ListaDinamica<string>();
            Finalizada = false;
            Confirmada = false;
            Completo = new ManualResetEventSlim(false);
        }

        public SolicitudReservaMensaje BuscarSolicitud(string codigoSede)
        {
            for (int i = 0; i < Solicitudes.Cantidad; i++)
            {
                if (Solicitudes.Obtener(i).CodigoSedeProveedor == codigoSede)
                {
                    return Solicitudes.Obtener(i);
                }
            }
            return null;
        }
    }

    // Protocolo de reserva en dos fases (versión sencilla):
    // Fase 1: se pide a cada sede proveedora que reserve y se esperan todas las respuestas (con límite de tiempo).
    // Fase 2: quien registra el pedido decide: Confirmar (todas descuentan) o Cancelar (las que reservaron liberan).
    // Si una sede acepta después de que el pedido ya se canceló (respuesta tardía), se le envía la cancelación.
    public class CoordinadorReservasDistribuidas
    {
        private ProcesadorMensajes procesador;
        private TablaHash<EstadoReservaDistribuida> estados;
        private object candado;

        // (idPedido, aceptado, mensaje)
        public event Action<string, bool, string> PedidoResuelto;

        public CoordinadorReservasDistribuidas(ProcesadorMensajes procesador)
        {
            if (procesador == null)
            {
                throw new ArgumentNullException("procesador");
            }
            this.procesador = procesador;
            estados = new TablaHash<EstadoReservaDistribuida>();
            candado = new object();
            procesador.RespuestaReservaRecibida += AlRecibirRespuesta;
        }

        // Fase 1: envía una solicitud por cada sede proveedora.
        public void Iniciar(string idPedido, ListaDinamica<SolicitudReservaMensaje> solicitudes)
        {
            if (idPedido == null || idPedido.Length == 0)
            {
                throw new ArgumentException("El id del pedido es obligatorio.", "idPedido");
            }
            if (solicitudes == null)
            {
                throw new ArgumentNullException("solicitudes");
            }

            EstadoReservaDistribuida estado = new EstadoReservaDistribuida(idPedido, solicitudes);
            lock (candado)
            {
                if (estados.Contiene(idPedido) == true)
                {
                    throw new InvalidOperationException("El pedido ya tiene una reserva distribuida: " + idPedido);
                }
                estados.Insertar(idPedido, estado);
                if (solicitudes.EstaVacia() == true)
                {
                    estado.Completo.Set();
                }
            }

            for (int i = 0; i < solicitudes.Cantidad; i++)
            {
                SolicitudReservaMensaje solicitud = solicitudes.Obtener(i);
                try
                {
                    procesador.SolicitarReserva(idPedido, solicitud.CodigoSedeProveedor, ConversorDetalles.A_Detalles(solicitud.Detalles));
                }
                catch (Exception ex)
                {
                    // No se pudo ni enviar: cuenta como rechazo de esa sede.
                    RegistrarRespuesta(estado, solicitud.CodigoSedeProveedor, false,
                        "No se pudo contactar a la sede " + solicitud.CodigoSedeProveedor + ": " + ex.Message);
                }
            }
        }

        // Espera hasta que todas las sedes respondan o se acabe el tiempo.
        public ResultadoReservaDistribuida EsperarRespuestas(string idPedido, int milisegundos)
        {
            EstadoReservaDistribuida estado = ObtenerEstado(idPedido);
            bool completo = estado.Completo.Wait(milisegundos);

            ResultadoReservaDistribuida resultado = new ResultadoReservaDistribuida();
            lock (candado)
            {
                for (int i = 0; i < estado.SedesAceptadas.Cantidad; i++)
                {
                    resultado.SedesAceptadas.Agregar(estado.SedesAceptadas.Obtener(i));
                }

                if (completo == false)
                {
                    resultado.TiempoAgotado = true;
                    resultado.TodasAceptadas = false;
                    resultado.Motivo = "Sin respuesta de: " + SedesSinRespuesta(estado) + " (tiempo agotado).";
                }
                else if (estado.SedesAceptadas.Cantidad == estado.Solicitudes.Cantidad)
                {
                    resultado.TodasAceptadas = true;
                    resultado.Motivo = "Todas las sedes reservaron.";
                }
                else
                {
                    resultado.TodasAceptadas = false;
                    resultado.Motivo = UnirMotivos(estado);
                }
            }
            return resultado;
        }

        // Fase 2 (éxito): las sedes que reservaron descuentan las unidades.
        public void Confirmar(string idPedido)
        {
            EstadoReservaDistribuida estado = ObtenerEstado(idPedido);
            ListaDinamica<SolicitudReservaMensaje> aConfirmar = new ListaDinamica<SolicitudReservaMensaje>();
            lock (candado)
            {
                if (estado.Finalizada == true)
                {
                    throw new InvalidOperationException("La reserva del pedido ya fue resuelta: " + idPedido);
                }
                estado.Finalizada = true;
                estado.Confirmada = true;
                for (int i = 0; i < estado.SedesAceptadas.Cantidad; i++)
                {
                    aConfirmar.Agregar(estado.BuscarSolicitud(estado.SedesAceptadas.Obtener(i)));
                }
            }

            for (int i = 0; i < aConfirmar.Cantidad; i++)
            {
                SolicitudReservaMensaje solicitud = aConfirmar.Obtener(i);
                procesador.ConfirmarReserva(idPedido, solicitud.CodigoSedeProveedor, ConversorDetalles.A_Detalles(solicitud.Detalles));
            }
            AvisarResultado(idPedido, true, "Pedido confirmado en todas las sedes participantes.");
        }

        // Fase 2 (fracaso): las sedes que sí reservaron liberan las unidades.
        public void Cancelar(string idPedido, string motivo)
        {
            EstadoReservaDistribuida estado = ObtenerEstado(idPedido);
            ListaDinamica<SolicitudReservaMensaje> aCancelar = new ListaDinamica<SolicitudReservaMensaje>();
            lock (candado)
            {
                if (estado.Finalizada == true)
                {
                    return;
                }
                estado.Finalizada = true;
                estado.Confirmada = false;
                for (int i = 0; i < estado.SedesAceptadas.Cantidad; i++)
                {
                    aCancelar.Agregar(estado.BuscarSolicitud(estado.SedesAceptadas.Obtener(i)));
                }
            }

            for (int i = 0; i < aCancelar.Cantidad; i++)
            {
                SolicitudReservaMensaje solicitud = aCancelar.Obtener(i);
                EnviarCancelacionSinFallar(idPedido, solicitud.CodigoSedeProveedor, solicitud.Detalles);
            }
            AvisarResultado(idPedido, false, motivo);
        }

        private void AlRecibirRespuesta(RespuestaReservaMensaje respuesta)
        {
            if (respuesta == null || respuesta.IdPedido == null)
            {
                return;
            }

            EstadoReservaDistribuida estado = null;
            bool cancelarTardia = false;
            lock (candado)
            {
                estado = estados.Obtener(respuesta.IdPedido);
                if (estado == null || estado.Finalizada == true)
                {
                    // Pedido desconocido (por ejemplo, la sede se reinició) o ya resuelto sin esta sede.
                    if (respuesta.Aceptada == true && (estado == null || estado.SedesAceptadas.BuscarIndice(respuesta.CodigoSedeProveedor) < 0))
                    {
                        cancelarTardia = true;
                    }
                }
            }

            if (cancelarTardia == true)
            {
                EnviarCancelacionSinFallar(respuesta.IdPedido, respuesta.CodigoSedeProveedor, respuesta.Detalles);
                return;
            }
            if (estado == null || estado.Finalizada == true)
            {
                return;
            }
            RegistrarRespuesta(estado, respuesta.CodigoSedeProveedor, respuesta.Aceptada, respuesta.Motivo);
        }

        private void RegistrarRespuesta(EstadoReservaDistribuida estado, string codigoSede, bool aceptada, string motivo)
        {
            lock (candado)
            {
                // Respuestas repetidas o de sedes a las que no se les pidió nada se ignoran.
                if (estado.SedesRespondieron.BuscarIndice(codigoSede) >= 0 || estado.BuscarSolicitud(codigoSede) == null)
                {
                    return;
                }
                estado.SedesRespondieron.Agregar(codigoSede);
                if (aceptada == true)
                {
                    estado.SedesAceptadas.Agregar(codigoSede);
                }
                else
                {
                    estado.Motivos.Agregar(motivo);
                }
                if (estado.SedesRespondieron.Cantidad == estado.Solicitudes.Cantidad)
                {
                    estado.Completo.Set();
                }
            }
        }

        private void EnviarCancelacionSinFallar(string idPedido, string codigoSede, DetalleMensaje[] detalles)
        {
            try
            {
                procesador.CancelarReserva(idPedido, codigoSede, ConversorDetalles.A_Detalles(detalles));
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("[Mensajería] No se pudo cancelar la reserva de " + idPedido + " en " + codigoSede + ": " + ex.Message);
            }
        }

        private EstadoReservaDistribuida ObtenerEstado(string idPedido)
        {
            lock (candado)
            {
                EstadoReservaDistribuida estado = estados.Obtener(idPedido);
                if (estado == null)
                {
                    throw new InvalidOperationException("No hay reserva distribuida para el pedido: " + idPedido);
                }
                return estado;
            }
        }

        private string SedesSinRespuesta(EstadoReservaDistribuida estado)
        {
            string texto = "";
            for (int i = 0; i < estado.Solicitudes.Cantidad; i++)
            {
                string sede = estado.Solicitudes.Obtener(i).CodigoSedeProveedor;
                if (estado.SedesRespondieron.BuscarIndice(sede) < 0)
                {
                    if (texto.Length > 0)
                    {
                        texto = texto + ", ";
                    }
                    texto = texto + sede;
                }
            }
            return texto;
        }

        private string UnirMotivos(EstadoReservaDistribuida estado)
        {
            string texto = "";
            for (int i = 0; i < estado.Motivos.Cantidad; i++)
            {
                if (texto.Length > 0)
                {
                    texto = texto + " ";
                }
                texto = texto + estado.Motivos.Obtener(i);
            }
            return texto;
        }

        private void AvisarResultado(string idPedido, bool aceptado, string mensaje)
        {
            Action<string, bool, string> manejador = PedidoResuelto;
            if (manejador != null)
            {
                manejador(idPedido, aceptado, mensaje);
            }
        }
    }
}
