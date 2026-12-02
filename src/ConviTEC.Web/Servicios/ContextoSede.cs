using System;
using System.IO;
using ConviTEC.Estructuras;
using ConviTEC.Grado;
using ConviTEC.Logica;
using ConviTEC.Mensajeria;
using ConviTEC.Persistencia;

namespace ConviTEC.Web.Servicios
{
    // Arma todas las piezas de UNA sede al iniciar y las comparte con los controladores.
    // Regla de concurrencia: cualquier lectura o cambio de la sede se hace dentro de lock (Sede).
    public class ContextoSede : IDisposable
    {
        public SedeConfigurada Configuracion { get; private set; }
        public ListaDinamica<SedeConfigurada> SedesRed { get; private set; }
        public SedeLocal Sede { get; private set; }
        public InventarioGlobal Global { get; private set; }
        public Grafo Grafo { get; private set; }
        public GestorPedidosDistribuidos Pedidos { get; private set; }
        public GestorRecorridos Recorridos { get; private set; }
        public ProcesadorMensajes Procesador { get; private set; }
        public ITransporteMensajes Transporte { get; private set; }
        public TransporteHttp TransporteHttp { get; private set; }
        public string EstadoMensajeria { get; private set; }

        private AlmacenSede almacenSede;
        private AlmacenGlobal almacenGlobal;
        private AlmacenRecorridos almacenRecorridos;

        private ContextoSede()
        {
        }

        public static ContextoSede Crear(OpcionesSede opciones)
        {
            ContextoSede contexto = new ContextoSede();

            // 1. Sedes de la red y datos de esta sede.
            contexto.SedesRed = ConfiguracionRed.CargarSedes(opciones.RutaSedes);
            contexto.Configuracion = ConfiguracionRed.Buscar(contexto.SedesRed, opciones.CodigoSede);
            if (contexto.Configuracion == null)
            {
                throw new InvalidOperationException("La sede " + opciones.CodigoSede + " no está en " + opciones.RutaSedes);
            }
            string codigo = contexto.Configuracion.Sede.Codigo;

            // 2. Archivos locales (si la sede es nueva se copia el inventario de ejemplo).
            string carpetaSede = Path.Combine(opciones.CarpetaDatos, codigo);
            bool sembrado = SemillaDatos.SembrarInventario(carpetaSede, Path.Combine(opciones.CarpetaEjemplos, codigo));
            if (sembrado == true)
            {
                Console.WriteLine("[" + codigo + "] Inventario inicial copiado desde datos_ejemplo.");
            }
            contexto.almacenSede = new AlmacenSede(carpetaSede);
            contexto.almacenGlobal = new AlmacenGlobal(carpetaSede);
            contexto.almacenRecorridos = new AlmacenRecorridos(carpetaSede);

            contexto.Sede = contexto.almacenSede.CargarSede(contexto.Configuracion.Sede);
            contexto.Global = contexto.almacenGlobal.Cargar();
            contexto.Global.ActualizarDesdeInventario(codigo, contexto.Sede.Inventario);

            // 3. Grafo de distribución. Los códigos de sede se registran como alias de su vértice.
            contexto.Grafo = Grafo.CargarDesdeJson(opciones.RutaGrafo);
            for (int i = 0; i < contexto.SedesRed.Cantidad; i++)
            {
                SedeConfigurada otra = contexto.SedesRed.Obtener(i);
                if (contexto.Grafo.ContieneVertice(otra.Vertice) == true)
                {
                    contexto.Grafo.RegistrarAlias(otra.Sede.Codigo, otra.Vertice);
                }
                else
                {
                    Console.Error.WriteLine("[" + codigo + "] Aviso: la sede " + otra.Sede.Codigo + " usa el vértice \"" + otra.Vertice + "\" que no está en rutas.json.");
                }
            }
            if (contexto.Grafo.ContieneVertice(contexto.Configuracion.Vertice) == false)
            {
                throw new InvalidOperationException("El vértice de la sede (" + contexto.Configuracion.Vertice + ") no está en rutas.json.");
            }
            contexto.Recorridos = new GestorRecorridos(contexto.Sede, contexto.Grafo, contexto.Configuracion.Vertice, contexto.almacenRecorridos.Cargar());

            // 4. Mensajería.
            CoordinadorReservasDistribuidas coordinador = null;
            contexto.CrearTransporte(opciones);
            if (contexto.Transporte != null)
            {
                contexto.Procesador = new ProcesadorMensajes(contexto.Sede, contexto.Global, contexto.Transporte);
                ListaDinamica<string> codigos = new ListaDinamica<string>();
                for (int i = 0; i < contexto.SedesRed.Cantidad; i++)
                {
                    codigos.Agregar(contexto.SedesRed.Obtener(i).Sede.Codigo);
                }
                contexto.Procesador.EstablecerSedesRed(codigos);
                contexto.Procesador.EstadoCambiado += contexto.Guardar;
                coordinador = new CoordinadorReservasDistribuidas(contexto.Procesador);
                contexto.Procesador.Iniciar();
            }

            contexto.Pedidos = new GestorPedidosDistribuidos(contexto.Sede, contexto.Global, contexto.Grafo, contexto.Configuracion.Vertice,
                contexto.Procesador, coordinador, opciones.TiempoEsperaMs);
            contexto.Pedidos.EstadoCambiado += contexto.Guardar;

            contexto.Guardar();
            return contexto;
        }

        private void CrearTransporte(OpcionesSede opciones)
        {
            string tipo = opciones.Transporte.ToLowerInvariant();
            string codigo = Configuracion.Sede.Codigo;

            if (tipo == "rabbitmq")
            {
                try
                {
                    Transporte = new RabbitMqMensajero(opciones.RabbitHost, codigo, opciones.RabbitUsuario, opciones.RabbitContrasena);
                    EstadoMensajeria = Transporte.Descripcion;
                }
                catch (Exception ex)
                {
                    Transporte = null;
                    EstadoMensajeria = "Sin conexión con RabbitMQ en " + opciones.RabbitHost + ". La sede trabaja sola (solo inventario local).";
                    Console.Error.WriteLine("[" + codigo + "] " + EstadoMensajeria + " Detalle: " + ex.Message);
                }
            }
            else if (tipo == "http")
            {
                TablaHash<string> urls = new TablaHash<string>();
                for (int i = 0; i < SedesRed.Cantidad; i++)
                {
                    SedeConfigurada sede = SedesRed.Obtener(i);
                    if (sede.Url.Length > 0)
                    {
                        urls.Insertar(sede.Sede.Codigo, sede.Url);
                    }
                }
                TransporteHttp = new TransporteHttp(codigo, urls);
                Transporte = TransporteHttp;
                EstadoMensajeria = Transporte.Descripcion;
            }
            else
            {
                Transporte = null;
                EstadoMensajeria = "Mensajería desactivada. La sede trabaja sola (solo inventario local).";
            }
        }

        public bool MensajeriaConectada
        {
            get { return Transporte != null && Transporte.EstaConectado == true; }
        }

        // Dirección donde escucha esta sede según sedes.json (en todas las interfaces de red).
        public string DireccionEscucha()
        {
            int puerto = 5000;
            Uri direccion;
            if (Uri.TryCreate(Configuracion.Url, UriKind.Absolute, out direccion) == true)
            {
                puerto = direccion.Port;
            }
            return "http://0.0.0.0:" + puerto;
        }

        // Se llama cuando el servidor web ya escucha (para recibir las respuestas de las otras sedes).
        public void AlIniciar()
        {
            if (Procesador != null)
            {
                Procesador.AnunciarInicio();
            }
        }

        // Después de un cambio en el inventario local: actualiza la copia global y avisa a las otras sedes.
        public void AvisarCambioInventario(ListaDinamica<string> codigosProductos)
        {
            if (Procesador != null)
            {
                Procesador.SincronizarProductos(codigosProductos);
            }
            else
            {
                lock (Sede)
                {
                    Global.ActualizarDesdeInventario(Sede.Sede.Codigo, Sede.Inventario);
                }
            }
            Guardar();
        }

        // Escribe inventario, pedidos, ventas, inventario global y recorridos en data/<SEDE>/.
        public void Guardar()
        {
            lock (Sede)
            {
                try
                {
                    almacenSede.GuardarTodo(Sede);
                    almacenGlobal.Guardar(Global);
                    almacenRecorridos.Guardar(Recorridos.ObtenerRecorridos());
                }
                catch (IOException ex)
                {
                    Console.Error.WriteLine("[" + Sede.Sede.Codigo + "] No se pudieron guardar los archivos: " + ex.Message);
                }
            }
        }

        public void AlCerrar()
        {
            Guardar();
            Dispose();
        }

        public void Dispose()
        {
            IDisposable desechable = Transporte as IDisposable;
            if (desechable != null)
            {
                desechable.Dispose();
            }
            Transporte = null;
            TransporteHttp = null;
        }
    }
}
