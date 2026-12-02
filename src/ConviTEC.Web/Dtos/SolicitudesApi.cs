namespace ConviTEC.Web.Dtos
{
    // Lo que el frontend envía a la API. Se usan arreglos (permitidos) y se pasan de inmediato a ListaDinamica.

    public class LineaPedidoSolicitud
    {
        public string CodigoProducto { get; set; }
        public int Cantidad { get; set; }
    }

    public class PedidoSolicitud
    {
        public string Destino { get; set; }
        public LineaPedidoSolicitud[] Productos { get; set; }
    }

    public class UnidadesSolicitud
    {
        public string CodigoProducto { get; set; }
        public int Cantidad { get; set; }
    }

    public class ProductoNuevoSolicitud
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Categoria { get; set; }
        public decimal Precio { get; set; }
        public int Cantidad { get; set; }
    }
}
