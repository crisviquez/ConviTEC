using System;
using ConviTEC.Estructuras;
using ConviTEC.Grado;
using ConviTEC.Logica;
using ConviTEC.Modelo;

namespace ConviTEC.Mensajeria
{
    public class ResultadoPedido
    {
        public bool Aceptado { get; set; }
        public string Mensaje { get; set; }
        public Pedido Pedido { get; set; }

        public ResultadoPedido(bool aceptado, string mensaje, Pedido pedido)
        {
            Aceptado = aceptado;
            Mensaje = mensaje;
            Pedido = pedido;
        }
    }

    // Registra un pedido de punta a punta:
    // 1. Valida productos, cantidades y destino.
    // 2. Decide qué sede aporta cada producto (primero la local).
    // 3. Reserva en la sede local y pide reservas a las otras sedes por mensajes.
    // 4. Verifica que exista ruta desde la sede hasta el destino (Dijkstra).
    // 5. Si todo está bien confirma (se rebajan los inventarios) y el pedido queda pendiente de entrega.
    //    Si algo falla cancela el pedido completo y libera todas las reservas.
    public class GestorPedidosDistribuidos
    {
        private SedeLocal sedeLocal;
        private InventarioGlobal inventarioGlobal;
        private Grafo grafo;
        private string ubicacionSede;
        private ProcesadorMensajes procesador;
        private CoordinadorReservasDistribuidas coordinador;
        private int tiempoEsperaMs;
        // Los pedidos de esta sede se registran de uno en uno (así los ids no se repiten).
        private object candadoPedidos;

        // procesador y coordinador pueden ser null si la sede trabaja sin mensajería.
        public GestorPedidosDistribuidos(SedeLocal sedeLocal, InventarioGlobal inventarioGlobal, Grafo grafo, string ubicacionSede,
            ProcesadorMensajes procesador, CoordinadorReservasDistribuidas coordinador, int tiempoEsperaMs)
        {
            if (sedeLocal == null)
            {
                throw new ArgumentNullException("sedeLocal");
            }
            if (inventarioGlobal == null)
            {
                throw new ArgumentNullException("inventarioGlobal");
            }
            if (grafo == null)
            {
                throw new ArgumentNullException("grafo");
            }
            if (tiempoEsperaMs <= 0)
            {
                throw new ArgumentException("El tiempo de espera debe ser mayor que cero.", "tiempoEsperaMs");
            }
            this.sedeLocal = sedeLocal;
            this.inventarioGlobal = inventarioGlobal;
            this.grafo = grafo;
            this.ubicacionSede = ubicacionSede;
            this.procesador = procesador;
            this.coordinador = coordinador;
            this.tiempoEsperaMs = tiempoEsperaMs;
            candadoPedidos = new object();
        }

        public event Action EstadoCambiado;

        public ResultadoPedido RealizarPedido(string destino, ListaDinamica<DetallePedido> solicitados)
        {
            lock (candadoPedidos)
            {
                return RealizarPedidoInterno(destino, solicitados);
            }
        }

        private ResultadoPedido RealizarPedidoInterno(string destino, ListaDinamica<DetallePedido> solicitados)
        {
            // ---------- 1. Validaciones que no reservan nada ----------
            if (destino == null || destino.Trim().Length == 0)
            {
                return new ResultadoPedido(false, "Debe indicar el punto de entrega.", null);
            }
            if (grafo.ContieneVertice(destino) == false)
            {
                return new ResultadoPedido(false, "El destino \"" + destino + "\" no existe en la red de distribución.", null);
            }
            if (ubicacionSede == null || grafo.ContieneVertice(ubicacionSede) == false)
            {
                return new ResultadoPedido(false, "La sede no tiene una ubicación válida en el grafo; revise sedes.json.", null);
            }
            string destinoOficial = grafo.ObtenerNombreOficial(destino);

            ListaDinamica<DetallePedido> detalles = null;
            AsignacionProveedores asignacion = null;
            Pedido pedido = null;
            lock (sedeLocal)
            {
                AsignadorProveedores asignador = new AsignadorProveedores(sedeLocal.Sede.Codigo, sedeLocal.Inventario, inventarioGlobal);
                try
                {
                    detalles = asignador.NormalizarSolicitud(solicitados);
                }
                catch (ArgumentException ex)
                {
                    return new ResultadoPedido(false, LimpiarMensaje(ex.Message), null);
                }

                pedido = new Pedido(sedeLocal.Pedidos.GenerarId(sedeLocal.Sede.Codigo), sedeLocal.Sede.Codigo, destinoOficial);
                for (int i = 0; i < detalles.Cantidad; i++)
                {
                    pedido.Detalles.Agregar(detalles.Obtener(i));
                }

                // ---------- 2. Qué sede aporta cada producto ----------
                asignacion = asignador.Asignar(detalles);
                if (asignacion.Completa == false)
                {
                    pedido.Motivo = asignacion.Motivo;
                    sedeLocal.RegistrarPedidoCancelado(pedido, new ListaDinamica<DetallePedido>());
                    AvisarCambio();
                    return new ResultadoPedido(false, "Pedido rechazado. " + asignacion.Motivo, pedido);
                }
                for (int i = 0; i < asignacion.Sedes.Cantidad; i++)
                {
                    pedido.AgregarSedeParticipante(asignacion.Sedes.Obtener(i));
                }
            }

            // ---------- 3a. Reserva local ----------
            ListaDinamica<DetallePedido> detallesLocales = asignacion.ObtenerDetallesDe(sedeLocal.Sede.Codigo);
            lock (sedeLocal)
            {
                if (detallesLocales.EstaVacia() == false && sedeLocal.ReservarDetalles(detallesLocales) == false)
                {
                    pedido.Motivo = "El inventario local cambió y ya no alcanza para el pedido.";
                    sedeLocal.RegistrarPedidoCancelado(pedido, new ListaDinamica<DetallePedido>());
                    AvisarCambio();
                    return new ResultadoPedido(false, "Pedido rechazado. " + pedido.Motivo, pedido);
                }
            }

            // ---------- 3b. Reservas en otras sedes (mensajes) ----------
            ListaDinamica<SolicitudReservaMensaje> solicitudes = CrearSolicitudesRemotas(pedido.Id, asignacion);
            bool usaOtrasSedes = solicitudes.EstaVacia() == false;
            string motivoFallo = null;

            if (usaOtrasSedes == true && coordinador == null)
            {
                motivoFallo = "El pedido necesita productos de otras sedes, pero la mensajería no está disponible.";
            }
            else if (usaOtrasSedes == true)
            {
                coordinador.Iniciar(pedido.Id, solicitudes);
                ResultadoReservaDistribuida reservas = coordinador.EsperarRespuestas(pedido.Id, tiempoEsperaMs);
                if (reservas.TodasAceptadas == false)
                {
                    motivoFallo = "No se pudo reservar en todas las sedes. " + reservas.Motivo;
                }
            }

            // ---------- 4. Verificar la ruta hacia el destino ----------
            if (motivoFallo == null)
            {
                ResultadoDijkstra rutas = grafo.Dijkstra(ubicacionSede);
                if (rutas.EsAlcanzable(destinoOficial) == false)
                {
                    motivoFallo = "No existe una ruta desde " + grafo.ObtenerNombreOficial(ubicacionSede) + " hasta " + destinoOficial
                        + ": el destino está en otra parte de la red que los vehículos de esta sede no pueden alcanzar.";
                }
            }

            // ---------- 5. Confirmar o cancelar todo ----------
            if (motivoFallo != null)
            {
                pedido.Motivo = motivoFallo;
                lock (sedeLocal)
                {
                    sedeLocal.RegistrarPedidoCancelado(pedido, detallesLocales);
                }
                if (usaOtrasSedes == true && coordinador != null)
                {
                    coordinador.Cancelar(pedido.Id, motivoFallo);
                }
                SincronizarLocales(detallesLocales);
                AvisarCambio();
                return new ResultadoPedido(false, "Pedido cancelado. " + motivoFallo + " Se liberaron las reservas.", pedido);
            }

            lock (sedeLocal)
            {
                sedeLocal.AceptarPedido(pedido, detallesLocales);
            }
            if (usaOtrasSedes == true)
            {
                coordinador.Confirmar(pedido.Id);
            }
            SincronizarLocales(detallesLocales);
            AvisarCambio();

            string mensaje = "Pedido " + pedido.Id + " aceptado. Destino: " + destinoOficial + ". Sedes participantes: " + UnirSedes(pedido.SedesParticipantes) + ".";
            return new ResultadoPedido(true, mensaje, pedido);
        }

        private ListaDinamica<SolicitudReservaMensaje> CrearSolicitudesRemotas(string idPedido, AsignacionProveedores asignacion)
        {
            ListaDinamica<SolicitudReservaMensaje> solicitudes = new ListaDinamica<SolicitudReservaMensaje>();
            for (int i = 0; i < asignacion.Sedes.Cantidad; i++)
            {
                string sede = asignacion.Sedes.Obtener(i);
                if (sede != sedeLocal.Sede.Codigo)
                {
                    SolicitudReservaMensaje solicitud = new SolicitudReservaMensaje();
                    solicitud.IdPedido = idPedido;
                    solicitud.CodigoSedeSolicitante = sedeLocal.Sede.Codigo;
                    solicitud.CodigoSedeProveedor = sede;
                    solicitud.Detalles = ConversorDetalles.A_Mensajes(asignacion.DetallesPorSede.Obtener(i));
                    solicitudes.Agregar(solicitud);
                }
            }
            return solicitudes;
        }

        // Actualiza la copia global propia y avisa a las otras sedes (si hay mensajería).
        private void SincronizarLocales(ListaDinamica<DetallePedido> detallesLocales)
        {
            if (detallesLocales.EstaVacia() == true)
            {
                return;
            }
            if (procesador != null)
            {
                procesador.SincronizarDetalles(detallesLocales);
                return;
            }
            lock (sedeLocal)
            {
                inventarioGlobal.ActualizarDesdeInventario(sedeLocal.Sede.Codigo, sedeLocal.Inventario);
            }
        }

        private string UnirSedes(ListaDinamica<string> sedes)
        {
            string texto = "";
            for (int i = 0; i < sedes.Cantidad; i++)
            {
                if (i > 0)
                {
                    texto = texto + ", ";
                }
                texto = texto + sedes.Obtener(i);
            }
            return texto;
        }

        // Quita el "(Parameter 'x')" que .NET agrega al mensaje de ArgumentException.
        private string LimpiarMensaje(string mensaje)
        {
            int posicion = mensaje.IndexOf(" (Parameter");
            if (posicion > 0)
            {
                return mensaje.Substring(0, posicion);
            }
            return mensaje;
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
