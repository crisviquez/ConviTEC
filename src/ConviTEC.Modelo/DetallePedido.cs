namespace ConviTEC.Modelo
{
    public class DetallePedido
    {
        public string CodigoProducto { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }

        public DetallePedido(string codigoProducto, int cantidad, decimal precioUnitario)
        {
            CodigoProducto = codigoProducto;
            Cantidad = cantidad;
            PrecioUnitario = precioUnitario;
        }

        public decimal MontoTotal
        {
            get { return Cantidad * PrecioUnitario; }
        }
    }
}
