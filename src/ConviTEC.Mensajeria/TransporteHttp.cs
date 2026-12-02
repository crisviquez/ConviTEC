using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using ConviTEC.Estructuras;

namespace ConviTEC.Mensajeria
{
    // Se lanza sin intentar la conexión cuando la sede falló hace poco.
    public class SedeNoDisponibleException : InvalidOperationException
    {
        public SedeNoDisponibleException(string mensaje) : base(mensaje)
        {
        }
    }

    // Alternativa a RabbitMQ para cuando no hay broker instalado: cada sede envía el mensaje
    // por HTTP POST a /api/mensajes de la sede destino. Sigue siendo paso de mensajes:
    // ninguna sede lee los datos de otra, solo recibe mensajes.
    // Los mensajes que llegan se guardan en una Cola propia y un hilo los procesa de uno en uno.
    public class TransporteHttp : ITransporteMensajes, IDisposable
    {
        private const int SegundosSedeCaida = 15;
        private static HttpClient cliente = CrearCliente();

        private string codigoSede;
        private TablaHash<string> urlsSedes;
        // Sede -> momento desde el que se puede volver a intentar (default(DateTime) si nunca falló).
        private TablaHash<DateTime> sedesCaidas;
        private object candadoCaidas;
        private Cola<Mensaje> recibidos;
        private object candado;
        private Thread trabajador;
        private Action<Mensaje> alRecibir;
        private bool activo;

        // urlsSedes: código de sede -> dirección base, por ejemplo "SJO" -> "http://localhost:5003".
        public TransporteHttp(string codigoSede, TablaHash<string> urlsSedes)
        {
            if (codigoSede == null || codigoSede.Trim().Length == 0)
            {
                throw new ArgumentException("El código de sede es obligatorio.", "codigoSede");
            }
            if (urlsSedes == null)
            {
                throw new ArgumentNullException("urlsSedes");
            }
            this.codigoSede = codigoSede;
            this.urlsSedes = urlsSedes;
            sedesCaidas = new TablaHash<DateTime>();
            candadoCaidas = new object();
            recibidos = new Cola<Mensaje>();
            candado = new object();
            activo = false;
        }

        public string CodigoSede
        {
            get { return codigoSede; }
        }

        public string Descripcion
        {
            get { return "HTTP directo entre sedes"; }
        }

        public bool EstaConectado
        {
            get { return activo; }
        }

        public void Publicar<T>(string tipo, T contenido, string codigoSedeDestino)
        {
            if (codigoSedeDestino == null || codigoSedeDestino.Trim().Length == 0)
            {
                throw new ArgumentException("La sede destino es obligatoria.", "codigoSedeDestino");
            }
            string url = urlsSedes.Obtener(codigoSedeDestino);
            if (url == null || url.Length == 0)
            {
                throw new InvalidOperationException("No hay dirección configurada para la sede " + codigoSedeDestino);
            }

            Mensaje mensaje = new Mensaje();
            mensaje.Tipo = tipo;
            mensaje.CodigoSedeEmisor = codigoSede;
            mensaje.Contenido = JsonSerializer.Serialize(contenido);
            string json = JsonSerializer.Serialize(mensaje);

            // Si la sede falló hace poco, no se vuelve a intentar todavía: conectar a una sede apagada
            // tarda varios segundos y retrasaría las respuestas de reserva.
            DateTime reintentarDesde;
            lock (candadoCaidas)
            {
                reintentarDesde = sedesCaidas.Obtener(codigoSedeDestino);
            }
            if (reintentarDesde > DateTime.Now)
            {
                throw new SedeNoDisponibleException("La sede " + codigoSedeDestino + " no está disponible (falló hace poco).");
            }

            HttpRequestMessage solicitud = new HttpRequestMessage(HttpMethod.Post, url.TrimEnd('/') + "/api/mensajes");
            solicitud.Content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage respuesta = null;
            try
            {
                respuesta = cliente.Send(solicitud);
            }
            catch (HttpRequestException ex)
            {
                MarcarCaida(codigoSedeDestino);
                throw new InvalidOperationException("No se pudo contactar a la sede " + codigoSedeDestino + ": " + ex.Message, ex);
            }
            catch (TaskCanceledException ex)
            {
                MarcarCaida(codigoSedeDestino);
                throw new InvalidOperationException("La sede " + codigoSedeDestino + " no respondió a tiempo.", ex);
            }

            lock (candadoCaidas)
            {
                sedesCaidas.Eliminar(codigoSedeDestino);
            }
            if (respuesta.IsSuccessStatusCode == false)
            {
                throw new InvalidOperationException("La sede " + codigoSedeDestino + " respondió con error " + (int)respuesta.StatusCode);
            }
        }

        public void IniciarConsumidor(Action<Mensaje> alRecibir)
        {
            if (alRecibir == null)
            {
                throw new ArgumentNullException("alRecibir");
            }
            if (trabajador != null)
            {
                throw new InvalidOperationException("El consumidor ya fue iniciado.");
            }
            this.alRecibir = alRecibir;
            activo = true;
            trabajador = new Thread(ProcesarCola);
            trabajador.IsBackground = true;
            trabajador.Name = "Mensajes-" + codigoSede;
            trabajador.Start();
        }

        // La API web llama a este método cuando otra sede le envía un mensaje.
        public void Recibir(Mensaje mensaje)
        {
            if (mensaje == null)
            {
                throw new ArgumentNullException("mensaje");
            }
            lock (candado)
            {
                recibidos.Encolar(mensaje);
                Monitor.Pulse(candado);
            }
        }

        private void ProcesarCola()
        {
            while (activo == true)
            {
                Mensaje mensaje = null;
                lock (candado)
                {
                    while (recibidos.EstaVacia() == true && activo == true)
                    {
                        Monitor.Wait(candado);
                    }
                    if (activo == false)
                    {
                        return;
                    }
                    mensaje = recibidos.Desencolar();
                }

                try
                {
                    alRecibir(mensaje);
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine("[Mensajería] Error procesando " + mensaje.Tipo + ": " + ex.Message);
                }
            }
        }

        private void MarcarCaida(string codigoSedeDestino)
        {
            lock (candadoCaidas)
            {
                sedesCaidas.Insertar(codigoSedeDestino, DateTime.Now.AddSeconds(SegundosSedeCaida));
            }
        }

        private static HttpClient CrearCliente()
        {
            HttpClient nuevo = new HttpClient();
            nuevo.Timeout = TimeSpan.FromSeconds(5);
            return nuevo;
        }

        public void Dispose()
        {
            lock (candado)
            {
                activo = false;
                Monitor.PulseAll(candado);
            }
        }
    }
}
