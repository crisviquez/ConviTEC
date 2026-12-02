using System;
using System.Collections.Generic;

namespace ConviTEC.Persistencia
{
    // Clases solo para leer y escribir JSON. System.Text.Json necesita List<T>;
    // al cargar, los datos se pasan de inmediato a las estructuras propias.

    public class ItemInventarioDto
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Categoria { get; set; }
        public decimal Precio { get; set; }
        public int Cantidad { get; set; }
        public int Reservada { get; set; }
    }

    public class DetallePedidoDto
    {
        public string CodigoProducto { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
    }

    public class PedidoDto
    {
        public string Id { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string Estado { get; set; }
        public string CodigoSedeOrigen { get; set; }
        public string CodigoDestino { get; set; }
        public int TiempoTraslado { get; set; }
        public string Motivo { get; set; }
        public List<string> SedesParticipantes { get; set; }
        public List<DetallePedidoDto> Detalles { get; set; }

        public PedidoDto()
        {
            SedesParticipantes = new List<string>();
            Detalles = new List<DetallePedidoDto>();
        }
    }

    public class VentaDto
    {
        public string CodigoSede { get; set; }
        public string CodigoProducto { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public DateTime FechaVenta { get; set; }
        public string IdPedido { get; set; }
    }
}
