using System;

namespace ConviTEC.Mensajeria
{
    // Lo único que la lógica de mensajes necesita del medio de transporte.
    // Implementaciones: RabbitMqMensajero (principal), TransporteHttp (alternativa sin broker)
    // y TransporteMemoria (pruebas automáticas).
    public interface ITransporteMensajes
    {
        string CodigoSede { get; }
        string Descripcion { get; }
        bool EstaConectado { get; }

        // Lanza una excepción si el mensaje no se pudo entregar al medio.
        void Publicar<T>(string tipo, T contenido, string codigoSedeDestino);

        // Los mensajes recibidos se entregan de uno en uno y en orden de llegada.
        void IniciarConsumidor(Action<Mensaje> alRecibir);
    }
}
