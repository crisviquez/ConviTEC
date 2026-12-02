using System;
using ConviTEC.Estructuras;
using ConviTEC.Modelo;

namespace ConviTEC.Logica
{
    public class RegistroVentas
    {
        private ListaDinamica<Venta> ventas;

        public RegistroVentas()
        {
            ventas = new ListaDinamica<Venta>();
        }

        public int Cantidad
        {
            get { return ventas.Cantidad; }
        }

        public void Registrar(Venta venta)
        {
            if (venta == null)
            {
                throw new ArgumentNullException("venta");
            }
            if (venta.CodigoProducto == null || venta.CodigoProducto.Length == 0)
            {
                throw new ArgumentException("La venta necesita un código de producto.", "venta");
            }
            if (venta.Cantidad <= 0)
            {
                throw new ArgumentException("La cantidad vendida debe ser mayor que cero.", "venta");
            }
            if (venta.PrecioUnitario < 0)
            {
                throw new ArgumentException("El precio no puede ser negativo.", "venta");
            }
            ventas.Agregar(venta);
        }

        // Crea una venta por cada producto del pedido entregado.
        public void RegistrarPedidoEntregado(Pedido pedido, DateTime fecha)
        {
            if (pedido == null)
            {
                throw new ArgumentNullException("pedido");
            }
            if (pedido.Estado != EstadoPedido.Entregado)
            {
                throw new InvalidOperationException("Solo se registran ventas de pedidos entregados.");
            }

            for (int i = 0; i < pedido.Detalles.Cantidad; i++)
            {
                DetallePedido detalle = pedido.Detalles.Obtener(i);
                Venta venta = new Venta(pedido.CodigoSedeOrigen, detalle.CodigoProducto, detalle.Cantidad, detalle.PrecioUnitario, fecha);
                venta.IdPedido = pedido.Id;
                Registrar(venta);
            }
        }

        public ListaDinamica<Venta> ObtenerTodas()
        {
            ListaDinamica<Venta> copia = new ListaDinamica<Venta>();
            for (int i = 0; i < ventas.Cantidad; i++)
            {
                copia.Agregar(ventas.Obtener(i));
            }
            return copia;
        }

        public decimal TotalIngresos()
        {
            decimal total = 0;
            for (int i = 0; i < ventas.Cantidad; i++)
            {
                total += ventas.Obtener(i).MontoTotal;
            }
            return total;
        }
    }
}
