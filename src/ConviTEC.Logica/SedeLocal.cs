using System;
using ConviTEC.Estructuras;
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

        // ---------- Pedidos contra el inventario local ----------
        // Cada sede solo reserva la parte del pedido que le corresponde (por eso reciben detalles).

        // Reserva todos los detalles o ninguno. Devuelve false si falta stock o el producto no existe.
        public bool ReservarDetalles(ListaDinamica<DetallePedido> detalles)
        {
            if (detalles == null)
            {
                throw new ArgumentNullException("detalles");
            }

            ListaDinamica<DetallePedido> reservados = new ListaDinamica<DetallePedido>();
            for (int i = 0; i < detalles.Cantidad; i++)
            {
                DetallePedido detalle = detalles.Obtener(i);
                bool reservo = false;
                try
                {
                    if (Inventario.Consultar(detalle.CodigoProducto) != null)
                    {
                        reservo = Inventario.Reservar(detalle.CodigoProducto, detalle.Cantidad);
                    }
                }
                catch (ArgumentException)
                {
                    LiberarDetalles(reservados);
                    throw;
                }

                if (reservo == false)
                {
                    LiberarDetalles(reservados);
                    return false;
                }
                reservados.Agregar(detalle);
            }
            return true;
        }

        public void LiberarDetalles(ListaDinamica<DetallePedido> detalles)
        {
            if (detalles == null)
            {
                throw new ArgumentNullException("detalles");
            }
            for (int i = 0; i < detalles.Cantidad; i++)
            {
                DetallePedido detalle = detalles.Obtener(i);
                Inventario.LiberarReserva(detalle.CodigoProducto, detalle.Cantidad);
            }
        }

        public void ConfirmarDetalles(ListaDinamica<DetallePedido> detalles)
        {
            if (detalles == null)
            {
                throw new ArgumentNullException("detalles");
            }
            for (int i = 0; i < detalles.Cantidad; i++)
            {
                DetallePedido detalle = detalles.Obtener(i);
                Inventario.ConfirmarReserva(detalle.CodigoProducto, detalle.Cantidad);
            }
        }

        // Pedido aceptado: rebaja el inventario reservado y lo guarda como pendiente.
        public void AceptarPedido(Pedido pedido, ListaDinamica<DetallePedido> detallesLocales)
        {
            if (pedido == null)
            {
                throw new ArgumentNullException("pedido");
            }
            if (pedido.Estado != EstadoPedido.Pendiente)
            {
                throw new InvalidOperationException("Solo se aceptan pedidos pendientes.");
            }
            Pedidos.Agregar(pedido);
            ConfirmarDetalles(detallesLocales);
        }

        // Pedido rechazado (sin ruta o sin stock): se libera lo reservado y queda en el historial.
        public void RegistrarPedidoCancelado(Pedido pedido, ListaDinamica<DetallePedido> detallesReservados)
        {
            if (pedido == null)
            {
                throw new ArgumentNullException("pedido");
            }
            pedido.Estado = EstadoPedido.Cancelado;
            Pedidos.Agregar(pedido);
            LiberarDetalles(detallesReservados);
        }

        // ---------- Venta directa en mostrador ----------

        public Venta VenderDirecto(string codigoProducto, int cantidad, DateTime fecha)
        {
            ItemInventario item = Inventario.Consultar(codigoProducto);
            if (item == null)
            {
                throw new ArgumentException("El producto no existe en esta sede: " + codigoProducto, "codigoProducto");
            }

            Venta venta = new Venta(Sede.Codigo, codigoProducto, cantidad, item.Producto.Precio, fecha);
            Inventario.Descontar(codigoProducto, cantidad);
            try
            {
                Ventas.Registrar(venta);
            }
            catch (ArgumentException)
            {
                // Si la venta no se pudo registrar, se devuelven las unidades.
                Inventario.AgregarUnidades(codigoProducto, cantidad);
                throw;
            }
            return venta;
        }
    }
}
