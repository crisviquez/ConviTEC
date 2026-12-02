using System;
using ConviTEC.Estructuras;

namespace ConviTEC.Modelo
{
    public enum EstadoPedido
    {
        Pendiente,
        Entregado,
        Cancelado
    }

    public class Pedido
    {
        public string Id { get; set; }
        public DateTime FechaCreacion { get; set; }
        public EstadoPedido Estado { get; set; }
        public string CodigoSedeOrigen { get; set; }
        public string CodigoDestino { get; set; }
        public ListaDinamica<DetallePedido> Detalles { get; set; }

        // Minutos de traslado asignados al pedido (se llena al entregarlo).
        public int TiempoTraslado { get; set; }

        // Códigos de las sedes que aportaron productos al pedido.
        public ListaDinamica<string> SedesParticipantes { get; set; }

        // Explicación de por qué se rechazó o canceló el pedido (vacío si fue aceptado).
        public string Motivo { get; set; }

        public Pedido(string id, string codigoSedeOrigen, string codigoDestino)
        {
            Id = id;
            CodigoSedeOrigen = codigoSedeOrigen;
            CodigoDestino = codigoDestino;
            FechaCreacion = DateTime.Now;
            Estado = EstadoPedido.Pendiente;
            Detalles = new ListaDinamica<DetallePedido>();
            TiempoTraslado = 0;
            SedesParticipantes = new ListaDinamica<string>();
            Motivo = "";
        }

        public decimal MontoTotal
        {
            get
            {
                decimal total = 0;
                for (int i = 0; i < Detalles.Cantidad; i++)
                {
                    total += Detalles.Obtener(i).MontoTotal;
                }
                return total;
            }
        }

        // No agrega la sede si ya estaba registrada.
        public void AgregarSedeParticipante(string codigoSede)
        {
            if (codigoSede == null || codigoSede.Length == 0)
            {
                throw new ArgumentException("El código de sede no puede estar vacío.", "codigoSede");
            }
            if (SedesParticipantes.BuscarIndice(codigoSede) < 0)
            {
                SedesParticipantes.Agregar(codigoSede);
            }
        }
    }
}
