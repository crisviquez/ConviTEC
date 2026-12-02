using System;
using System.Text.Json;
using ConviTEC.Estructuras;
using ConviTEC.Logica;
using ConviTEC.Modelo;

namespace ConviTEC.Mensajeria
{
    // Traduce mensajes recibidos a operaciones de la sede local y envía los mensajes de esta sede.
    // La sede proveedora siempre modifica su propio inventario; nunca se toca el inventario de otra sede.
    // Todo cambio sobre la sede o el inventario global se hace dentro de lock (sedeLocal),
    // que es el mismo candado que usa la API web.
    public class ProcesadorMensajes
    {
        private SedeLocal sedeLocal;
        private InventarioGlobal inventarioGlobal;
        private ITransporteMensajes mensajero;
        private ListaDinamica<string> sedesRed;

        public event Action<RespuestaReservaMensaje> RespuestaReservaRecibida;

        // Se avisa después de cada cambio para que la aplicación guarde los archivos.
        public event Action EstadoCambiado;

        public ProcesadorMensajes(SedeLocal sedeLocal, InventarioGlobal inventarioGlobal, ITransporteMensajes mensajero)
        {
            if (sedeLocal == null)
            {
                throw new ArgumentNullException("sedeLocal");
            }
            if (inventarioGlobal == null)
            {
                throw new ArgumentNullException("inventarioGlobal");
            }
            if (mensajero == null)
            {
                throw new ArgumentNullException("mensajero");
            }
            this.sedeLocal = sedeLocal;
            this.inventarioGlobal = inventarioGlobal;
            this.mensajero = mensajero;
            sedesRed = new ListaDinamica<string>();
        }

        public string CodigoSedeLocal
        {
            get { return sedeLocal.Sede.Codigo; }
        }

        // Códigos de todas las sedes de la red (vienen de sedes.json, no están quemados en el código).
        public void EstablecerSedesRed(ListaDinamica<string> codigos)
        {
            if (codigos == null)
            {
                throw new ArgumentNullException("codigos");
            }
            sedesRed = new ListaDinamica<string>();
            for (int i = 0; i < codigos.Cantidad; i++)
            {
                string codigo = codigos.Obtener(i);
                if (codigo != null && codigo.Length > 0 && sedesRed.BuscarIndice(codigo) < 0)
                {
                    sedesRed.Agregar(codigo);
                }
            }
        }

        public void Iniciar()
        {
            mensajero.IniciarConsumidor(Procesar);
        }

        // ---------- Envío ----------

        public void SolicitarReserva(string idPedido, string codigoSedeProveedor, ListaDinamica<DetallePedido> detalles)
        {
            if (idPedido == null || idPedido.Trim().Length == 0)
            {
                throw new ArgumentException("El id del pedido es obligatorio.", "idPedido");
            }
            if (codigoSedeProveedor == null || codigoSedeProveedor.Trim().Length == 0)
            {
                throw new ArgumentException("La sede proveedora es obligatoria.", "codigoSedeProveedor");
            }
            SolicitudReservaMensaje solicitud = new SolicitudReservaMensaje();
            solicitud.IdPedido = idPedido;
            solicitud.CodigoSedeSolicitante = sedeLocal.Sede.Codigo;
            solicitud.CodigoSedeProveedor = codigoSedeProveedor;
            solicitud.Detalles = ConversorDetalles.A_Mensajes(detalles);
            mensajero.Publicar(TiposMensaje.SolicitarReserva, solicitud, codigoSedeProveedor);
        }

        public void ConfirmarReserva(string idPedido, string codigoSedeProveedor, ListaDinamica<DetallePedido> detalles)
        {
            ConfirmarReservaMensaje confirmacion = new ConfirmarReservaMensaje();
            confirmacion.IdPedido = idPedido;
            confirmacion.CodigoSedeSolicitante = sedeLocal.Sede.Codigo;
            confirmacion.CodigoSedeProveedor = codigoSedeProveedor;
            confirmacion.Detalles = ConversorDetalles.A_Mensajes(detalles);
            mensajero.Publicar(TiposMensaje.ConfirmarReserva, confirmacion, codigoSedeProveedor);
        }

        public void CancelarReserva(string idPedido, string codigoSedeProveedor, ListaDinamica<DetallePedido> detalles)
        {
            CancelarReservaMensaje cancelacion = new CancelarReservaMensaje();
            cancelacion.IdPedido = idPedido;
            cancelacion.CodigoSedeSolicitante = sedeLocal.Sede.Codigo;
            cancelacion.CodigoSedeProveedor = codigoSedeProveedor;
            cancelacion.Detalles = ConversorDetalles.A_Mensajes(detalles);
            mensajero.Publicar(TiposMensaje.CancelarReserva, cancelacion, codigoSedeProveedor);
        }

        // Al arrancar: se envía el inventario propio a todas y se les pide el suyo.
        public void AnunciarInicio()
        {
            PublicarInventarioCompleto(null);
            SolicitarSincronizacionMensaje solicitud = new SolicitarSincronizacionMensaje();
            solicitud.CodigoSedeSolicitante = sedeLocal.Sede.Codigo;
            for (int i = 0; i < sedesRed.Cantidad; i++)
            {
                string destino = sedesRed.Obtener(i);
                if (destino != sedeLocal.Sede.Codigo)
                {
                    PublicarSinFallar(TiposMensaje.SolicitarSincronizacion, solicitud, destino);
                }
            }
        }

        // destino null = todas las demás sedes.
        public void PublicarInventarioCompleto(string destino)
        {
            ListaDinamica<SincronizarInventarioMensaje> mensajes = new ListaDinamica<SincronizarInventarioMensaje>();
            lock (sedeLocal)
            {
                ListaDinamica<ItemInventario> items = sedeLocal.Inventario.ListarOrdenado();
                for (int i = 0; i < items.Cantidad; i++)
                {
                    mensajes.Agregar(CrearSincronizacion(items.Obtener(i)));
                }
            }
            for (int i = 0; i < mensajes.Cantidad; i++)
            {
                if (destino == null)
                {
                    EnviarATodas(TiposMensaje.SincronizarInventario, mensajes.Obtener(i));
                }
                else
                {
                    PublicarSinFallar(TiposMensaje.SincronizarInventario, mensajes.Obtener(i), destino);
                }
            }
        }

        // Avisa a las demás sedes la nueva cantidad disponible de los productos indicados.
        public void SincronizarProductos(ListaDinamica<string> codigosProductos)
        {
            if (codigosProductos == null)
            {
                return;
            }
            ListaDinamica<SincronizarInventarioMensaje> mensajes = new ListaDinamica<SincronizarInventarioMensaje>();
            lock (sedeLocal)
            {
                for (int i = 0; i < codigosProductos.Cantidad; i++)
                {
                    ItemInventario item = sedeLocal.Inventario.Consultar(codigosProductos.Obtener(i));
                    if (item != null)
                    {
                        inventarioGlobal.ActualizarExistencia(item.Producto, sedeLocal.Sede.Codigo, item.Disponible);
                        mensajes.Agregar(CrearSincronizacion(item));
                    }
                }
            }
            for (int i = 0; i < mensajes.Cantidad; i++)
            {
                EnviarATodas(TiposMensaje.SincronizarInventario, mensajes.Obtener(i));
            }
        }

        public void SincronizarDetalles(ListaDinamica<DetallePedido> detalles)
        {
            ListaDinamica<string> codigos = new ListaDinamica<string>();
            for (int i = 0; i < detalles.Cantidad; i++)
            {
                string codigo = detalles.Obtener(i).CodigoProducto;
                if (codigos.BuscarIndice(codigo) < 0)
                {
                    codigos.Agregar(codigo);
                }
            }
            SincronizarProductos(codigos);
        }

        // ---------- Recepción ----------

        public void Procesar(Mensaje mensaje)
        {
            if (mensaje == null)
            {
                throw new ArgumentNullException("mensaje");
            }

            if (mensaje.Tipo == TiposMensaje.SincronizarInventario)
            {
                ProcesarSincronizacion(JsonSerializer.Deserialize<SincronizarInventarioMensaje>(mensaje.Contenido));
            }
            else if (mensaje.Tipo == TiposMensaje.SolicitarSincronizacion)
            {
                SolicitarSincronizacionMensaje solicitud = JsonSerializer.Deserialize<SolicitarSincronizacionMensaje>(mensaje.Contenido);
                if (solicitud != null && solicitud.CodigoSedeSolicitante != null)
                {
                    PublicarInventarioCompleto(solicitud.CodigoSedeSolicitante);
                }
            }
            else if (mensaje.Tipo == TiposMensaje.SolicitarReserva)
            {
                ProcesarSolicitudReserva(JsonSerializer.Deserialize<SolicitudReservaMensaje>(mensaje.Contenido));
            }
            else if (mensaje.Tipo == TiposMensaje.RespuestaReserva)
            {
                RespuestaReservaMensaje respuesta = JsonSerializer.Deserialize<RespuestaReservaMensaje>(mensaje.Contenido);
                Action<RespuestaReservaMensaje> manejador = RespuestaReservaRecibida;
                if (manejador != null && respuesta != null)
                {
                    manejador(respuesta);
                }
            }
            else if (mensaje.Tipo == TiposMensaje.ConfirmarReserva)
            {
                ProcesarConfirmacion(JsonSerializer.Deserialize<ConfirmarReservaMensaje>(mensaje.Contenido));
            }
            else if (mensaje.Tipo == TiposMensaje.CancelarReserva)
            {
                ProcesarCancelacion(JsonSerializer.Deserialize<CancelarReservaMensaje>(mensaje.Contenido));
            }
            else
            {
                throw new InvalidOperationException("Tipo de mensaje desconocido: " + mensaje.Tipo);
            }
        }

        // Punto de entrada de SincronizarInventario: actualiza la copia local del inventario global.
        private void ProcesarSincronizacion(SincronizarInventarioMensaje mensaje)
        {
            if (mensaje == null || mensaje.CodigoProducto == null || mensaje.CodigoSede == null)
            {
                throw new InvalidOperationException("Mensaje de sincronización inválido.");
            }
            // La propia sede ya conoce su inventario real.
            if (mensaje.CodigoSede == sedeLocal.Sede.Codigo)
            {
                return;
            }
            int disponible = mensaje.Disponible;
            if (disponible < 0)
            {
                disponible = 0;
            }
            Producto producto = new Producto(mensaje.CodigoProducto, mensaje.Nombre, mensaje.Descripcion, mensaje.Categoria, mensaje.Precio);
            lock (sedeLocal)
            {
                inventarioGlobal.ActualizarExistencia(producto, mensaje.CodigoSede, disponible);
            }
            AvisarCambio();
        }

        private void ProcesarSolicitudReserva(SolicitudReservaMensaje mensaje)
        {
            if (mensaje == null || mensaje.CodigoSedeSolicitante == null)
            {
                throw new InvalidOperationException("Solicitud de reserva inválida.");
            }

            ListaDinamica<DetallePedido> detalles = ConversorDetalles.A_Detalles(mensaje.Detalles);
            bool aceptada = false;
            string motivo = "";
            lock (sedeLocal)
            {
                try
                {
                    if (detalles.EstaVacia() == true)
                    {
                        motivo = "La solicitud no tiene productos.";
                    }
                    else
                    {
                        aceptada = sedeLocal.ReservarDetalles(detalles);
                        if (aceptada == false)
                        {
                            motivo = "La sede " + sedeLocal.Sede.Codigo + " no tiene disponibilidad suficiente para todos los productos.";
                        }
                    }
                }
                catch (ArgumentException ex)
                {
                    aceptada = false;
                    motivo = "Solicitud inválida: " + ex.Message;
                }
            }

            if (aceptada == true)
            {
                motivo = "Reserva realizada.";
            }

            // Primero la respuesta (quien pidió está esperando) y después la sincronización a las demás.
            RespuestaReservaMensaje respuesta = new RespuestaReservaMensaje();
            respuesta.IdPedido = mensaje.IdPedido;
            respuesta.CodigoSedeProveedor = sedeLocal.Sede.Codigo;
            respuesta.CodigoSedeSolicitante = mensaje.CodigoSedeSolicitante;
            respuesta.Aceptada = aceptada;
            respuesta.Motivo = motivo;
            respuesta.Detalles = mensaje.Detalles;
            mensajero.Publicar(TiposMensaje.RespuestaReserva, respuesta, mensaje.CodigoSedeSolicitante);

            if (aceptada == true)
            {
                SincronizarDetalles(detalles);
                AvisarCambio();
            }
        }

        private void ProcesarConfirmacion(ConfirmarReservaMensaje mensaje)
        {
            if (mensaje == null)
            {
                throw new InvalidOperationException("Confirmación de reserva inválida.");
            }
            ListaDinamica<DetallePedido> detalles = ConversorDetalles.A_Detalles(mensaje.Detalles);
            lock (sedeLocal)
            {
                sedeLocal.ConfirmarDetalles(detalles);
            }
            SincronizarDetalles(detalles);
            AvisarCambio();
        }

        private void ProcesarCancelacion(CancelarReservaMensaje mensaje)
        {
            if (mensaje == null)
            {
                throw new InvalidOperationException("Cancelación de reserva inválida.");
            }
            ListaDinamica<DetallePedido> detalles = ConversorDetalles.A_Detalles(mensaje.Detalles);
            lock (sedeLocal)
            {
                sedeLocal.LiberarDetalles(detalles);
            }
            SincronizarDetalles(detalles);
            AvisarCambio();
        }

        // ---------- Auxiliares ----------

        private SincronizarInventarioMensaje CrearSincronizacion(ItemInventario item)
        {
            SincronizarInventarioMensaje sincronizacion = new SincronizarInventarioMensaje();
            sincronizacion.CodigoSede = sedeLocal.Sede.Codigo;
            sincronizacion.CodigoProducto = item.Producto.Codigo;
            sincronizacion.Nombre = item.Producto.Nombre;
            sincronizacion.Descripcion = item.Producto.Descripcion;
            sincronizacion.Categoria = item.Producto.Categoria;
            sincronizacion.Precio = item.Producto.Precio;
            sincronizacion.Disponible = item.Disponible;
            return sincronizacion;
        }

        // La sincronización se envía a las demás sedes; el emisor ya tiene su inventario local.
        private void EnviarATodas<T>(string tipo, T contenido)
        {
            for (int i = 0; i < sedesRed.Cantidad; i++)
            {
                string destino = sedesRed.Obtener(i);
                if (destino != sedeLocal.Sede.Codigo)
                {
                    PublicarSinFallar(tipo, contenido, destino);
                }
            }
        }

        // Una sede apagada no debe impedir que las demás reciban la sincronización.
        private void PublicarSinFallar<T>(string tipo, T contenido, string destino)
        {
            try
            {
                mensajero.Publicar(tipo, contenido, destino);
            }
            catch (SedeNoDisponibleException)
            {
                // Ya se avisó en la consola cuando esa sede falló la primera vez.
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("[Mensajería] No se pudo enviar " + tipo + " a " + destino + ": " + ex.Message);
            }
        }

        private void AvisarCambio()
        {
            Action manejador = EstadoCambiado;
            if (manejador != null)
            {
                manejador();
            }
        }
    }
}
