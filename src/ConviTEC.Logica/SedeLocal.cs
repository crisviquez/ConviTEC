using System;
using ConviTEC.Modelo;

namespace ConviTEC.Logica
{
    // Agrupa todo lo local de una sede para que la API y la mensajería usen un solo objeto.
    public class SedeLocal
    {
        public Sede Sede { get; set; }
        public InventarioLocal Inventario { get; set; }
        public GestorPedidos Pedidos { get; set; }
        public RegistroVentas Ventas { get; set; }
        public Estadisticas Estadisticas { get; set; }

        public SedeLocal(Sede sede)
            : this(sede, new InventarioLocal(), new GestorPedidos(), new RegistroVentas())
        {
        }

        public SedeLocal(Sede sede, InventarioLocal inventario, GestorPedidos pedidos, RegistroVentas ventas)
        {
            if (sede == null)
            {
                throw new ArgumentNullException("sede");
            }
            Sede = sede;
            Inventario = inventario;
            Pedidos = pedidos;
            Ventas = ventas;
            Estadisticas = new Estadisticas(ventas, pedidos);
        }

        // Pasa el pedido a entregado y registra sus ventas.
        public Pedido EntregarPedido(string idPedido, int tiempoTraslado)
        {
            Pedido pedido = Pedidos.MarcarEntregado(idPedido, tiempoTraslado);
            Ventas.RegistrarPedidoEntregado(pedido, DateTime.Now);
            return pedido;
        }
    }
}
