namespace ConviTEC.Modelo
{
    // Acumula las ventas de un producto (para calcular el producto estrella).
    public class IngresoProducto
    {
        public string CodigoProducto { get; set; }
        public int UnidadesVendidas { get; set; }
        public decimal Ingreso { get; set; }

        public IngresoProducto(string codigoProducto)
        {
            CodigoProducto = codigoProducto;
            UnidadesVendidas = 0;
            Ingreso = 0;
        }

        public void Sumar(int cantidad, decimal monto)
        {
            UnidadesVendidas += cantidad;
            Ingreso += monto;
        }
    }
}