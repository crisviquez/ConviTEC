using System;

namespace ConviTEC.Modelo
{
    // Rendimiento = monto de venta (colones) / tiempo de traslado (minutos).
    public class RendimientoPedido : IComparable<RendimientoPedido>
    {
        public Pedido Pedido { get; set; }
        public decimal Monto { get; set; }
        public int TiempoTraslado { get; set; }
        public decimal Rendimiento { get; set; }

        public RendimientoPedido(Pedido pedido)
        {
            if (pedido == null)
            {
                throw new ArgumentNullException("pedido");
            }
            Pedido = pedido;
            Monto = pedido.MontoTotal;
            TiempoTraslado = pedido.TiempoTraslado;

            if (TiempoTraslado <= 0)
            {
                // Sin traslado no se puede dividir: se considera el mejor rendimiento posible.
                Rendimiento = decimal.MaxValue;
            }
            else
            {
                Rendimiento = Monto / TiempoTraslado;
            }
        }

        // Orden ascendente por rendimiento; si empatan, por id del pedido.
        public int CompareTo(RendimientoPedido otro)
        {
            if (otro == null)
            {
                return 1;
            }
            int comparacion = Rendimiento.CompareTo(otro.Rendimiento);
            if (comparacion != 0)
            {
                return comparacion;
            }
            return string.CompareOrdinal(Pedido.Id, otro.Pedido.Id);
        }
    }
}