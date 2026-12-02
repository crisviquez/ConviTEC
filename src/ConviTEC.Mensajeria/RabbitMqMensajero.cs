using System;
using System.Text;
using System.Text.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace ConviTEC.Mensajeria
{
    // Adaptador de transporte. Cada sede consume su propia cola durable ("sede.LIB", "sede.SJO", ...)
    // y publica en la cola de la sede destino por medio de un exchange directo.
    // Si una sede está apagada, sus mensajes esperan en su cola hasta que vuelva.
    public class RabbitMqMensajero : ITransporteMensajes, IDisposable
    {
        private const string Exchange = "convitec.sedes";
        private IConnection conexion;
        private IModel canalConsumidor;
        private string codigoSede;
        private string host;
        private Action<Mensaje> alRecibir;
        private object candadoPublicar;

        public RabbitMqMensajero(string host, string codigoSede, string usuario = "guest", string contrasena = "guest")
        {
            if (host == null || host.Trim().Length == 0)
            {
                throw new ArgumentException("El host de RabbitMQ es obligatorio.", "host");
            }
            if (codigoSede == null || codigoSede.Trim().Length == 0)
            {
                throw new ArgumentException("El código de sede es obligatorio.", "codigoSede");
            }
            this.codigoSede = codigoSede;
            this.host = host;
            candadoPublicar = new object();

            ConnectionFactory fabrica = new ConnectionFactory();
            fabrica.HostName = host;
            fabrica.UserName = usuario;
            fabrica.Password = contrasena;
            fabrica.DispatchConsumersAsync = false;
            fabrica.AutomaticRecoveryEnabled = true;
            conexion = fabrica.CreateConnection("ConviTEC-" + codigoSede);
        }

        public string CodigoSede
        {
            get { return codigoSede; }
        }

        public string Descripcion
        {
            get { return "RabbitMQ (" + host + ")"; }
        }

        public bool EstaConectado
        {
            get { return conexion != null && conexion.IsOpen == true; }
        }

        public void Publicar<T>(string tipo, T contenido, string codigoSedeDestino)
        {
            if (codigoSedeDestino == null || codigoSedeDestino.Trim().Length == 0)
            {
                throw new ArgumentException("La sede destino es obligatoria.", "codigoSedeDestino");
            }
            if (conexion == null)
            {
                throw new InvalidOperationException("La conexión con RabbitMQ está cerrada.");
            }

            Mensaje mensaje = new Mensaje();
            mensaje.Tipo = tipo;
            mensaje.CodigoSedeEmisor = codigoSede;
            mensaje.Contenido = JsonSerializer.Serialize(contenido);
            byte[] cuerpo = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(mensaje));

            lock (candadoPublicar)
            {
                using (IModel canal = conexion.CreateModel())
                {
                    canal.ExchangeDeclare(Exchange, ExchangeType.Direct, true, false, null);
                    // Se declara también la cola destino para que el mensaje no se pierda si esa sede aún no arrancó.
                    string colaDestino = ClaveSede(codigoSedeDestino);
                    canal.QueueDeclare(colaDestino, true, false, false, null);
                    canal.QueueBind(colaDestino, Exchange, colaDestino);

                    IBasicProperties propiedades = canal.CreateBasicProperties();
                    propiedades.Persistent = true;
                    canal.BasicPublish(Exchange, colaDestino, propiedades, cuerpo);
                }
            }
        }

        public void IniciarConsumidor(Action<Mensaje> alRecibir)
        {
            if (alRecibir == null)
            {
                throw new ArgumentNullException("alRecibir");
            }
            if (canalConsumidor != null)
            {
                throw new InvalidOperationException("El consumidor ya fue iniciado.");
            }
            this.alRecibir = alRecibir;

            canalConsumidor = conexion.CreateModel();
            canalConsumidor.ExchangeDeclare(Exchange, ExchangeType.Direct, true, false, null);
            string cola = ClaveSede(codigoSede);
            canalConsumidor.QueueDeclare(cola, true, false, false, null);
            canalConsumidor.QueueBind(cola, Exchange, cola);
            // Un mensaje a la vez: las reservas se atienden en orden.
            canalConsumidor.BasicQos(0, 1, false);

            EventingBasicConsumer consumidor = new EventingBasicConsumer(canalConsumidor);
            consumidor.Received += AlLlegarMensaje;
            canalConsumidor.BasicConsume(cola, false, consumidor);
        }

        private void AlLlegarMensaje(object emisor, BasicDeliverEventArgs evento)
        {
            try
            {
                string json = Encoding.UTF8.GetString(evento.Body.ToArray());
                Mensaje mensaje = JsonSerializer.Deserialize<Mensaje>(json);
                alRecibir(mensaje);
                canalConsumidor.BasicAck(evento.DeliveryTag, false);
            }
            catch (Exception ex)
            {
                // No se reencola: un mensaje dañado se repetiría para siempre.
                Console.Error.WriteLine("[Mensajería] Error procesando mensaje: " + ex.Message);
                canalConsumidor.BasicNack(evento.DeliveryTag, false, false);
            }
        }

        private string ClaveSede(string codigo)
        {
            return "sede." + codigo;
        }

        public void Dispose()
        {
            if (canalConsumidor != null)
            {
                canalConsumidor.Close();
                canalConsumidor.Dispose();
                canalConsumidor = null;
            }
            if (conexion != null)
            {
                conexion.Close();
                conexion.Dispose();
                conexion = null;
            }
        }
    }
}
