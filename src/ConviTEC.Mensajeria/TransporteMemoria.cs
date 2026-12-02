using System;
using System.Text.Json;
using ConviTEC.Estructuras;

namespace ConviTEC.Mensajeria
{
    // "Red" en memoria para las pruebas: conecta varios TransporteMemoria dentro del mismo proceso.
    // El mensaje se serializa a JSON igual que por la red, así que nadie comparte objetos.
    public class BusMemoria
    {
        private TablaHash<TransporteMemoria> sedes;

        public BusMemoria()
        {
            sedes = new TablaHash<TransporteMemoria>();
        }

        public void Registrar(TransporteMemoria transporte)
        {
            if (transporte == null)
            {
                throw new ArgumentNullException("transporte");
            }
            sedes.Insertar(transporte.CodigoSede, transporte);
        }

        // Si la sede destino no está registrada o está apagada, el mensaje se pierde (simula una caída).
        public void Entregar(string codigoSedeDestino, string json)
        {
            TransporteMemoria destino = sedes.Obtener(codigoSedeDestino);
            if (destino == null)
            {
                return;
            }
            destino.Recibir(json);
        }
    }

    // Entrega síncrona: el mensaje se procesa en el mismo hilo de quien lo publica.
    public class TransporteMemoria : ITransporteMensajes
    {
        private BusMemoria bus;
        private string codigoSede;
        private Action<Mensaje> alRecibir;
        private bool encendido;

        public TransporteMemoria(BusMemoria bus, string codigoSede)
        {
            if (bus == null)
            {
                throw new ArgumentNullException("bus");
            }
            if (codigoSede == null || codigoSede.Length == 0)
            {
                throw new ArgumentException("El código de sede es obligatorio.", "codigoSede");
            }
            this.bus = bus;
            this.codigoSede = codigoSede;
            encendido = true;
            bus.Registrar(this);
        }

        public string CodigoSede
        {
            get { return codigoSede; }
        }

        public string Descripcion
        {
            get { return "Memoria (pruebas)"; }
        }

        public bool EstaConectado
        {
            get { return encendido; }
        }

        // Simula que la sede se apaga: deja de recibir mensajes.
        public void Apagar()
        {
            encendido = false;
        }

        public void Encender()
        {
            encendido = true;
        }

        public void Publicar<T>(string tipo, T contenido, string codigoSedeDestino)
        {
            Mensaje mensaje = new Mensaje();
            mensaje.Tipo = tipo;
            mensaje.CodigoSedeEmisor = codigoSede;
            mensaje.Contenido = JsonSerializer.Serialize(contenido);
            bus.Entregar(codigoSedeDestino, JsonSerializer.Serialize(mensaje));
        }

        public void IniciarConsumidor(Action<Mensaje> alRecibir)
        {
            if (alRecibir == null)
            {
                throw new ArgumentNullException("alRecibir");
            }
            this.alRecibir = alRecibir;
        }

        internal void Recibir(string json)
        {
            if (encendido == false || alRecibir == null)
            {
                return;
            }
            alRecibir(JsonSerializer.Deserialize<Mensaje>(json));
        }
    }
}
