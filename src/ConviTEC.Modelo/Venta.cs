using System;

namespace ConviTEC.Modelo
{
    public class Venta
    {
        public string CodigoSede { get; set; }
        public string CodigoProducto { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public DateTime FechaVenta { get; set; }

        // Pedido entregado que generó la venta. Vacío si fue una venta directa en mostrador.
        public string IdPedido { get; set; }

        public Venta(string codigoSede, string codigoProducto, int cantidad, decimal precioUnitario, DateTime fechaVenta)
        {
            CodigoSede = codigoSede;
            CodigoProducto = codigoProducto;
            Cantidad = cantidad;
            PrecioUnitario = precioUnitario;
            FechaVenta = fechaVenta;
            IdPedido = "";
        }

        public decimal MontoTotal
        {
            get { return Cantidad * PrecioUnitario; }
        }
    }
}
