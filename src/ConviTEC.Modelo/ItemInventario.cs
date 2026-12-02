using System;

namespace ConviTEC.Modelo
{
    public class ItemInventario : IComparable<ItemInventario>
    {
        public Producto Producto { get; set; }
        public int Cantidad { get; set; }
        public int Reservada { get; set; }

        public ItemInventario(Producto producto, int cantidad)
        {
            Producto = producto;
            Cantidad = cantidad;
            Reservada = 0;
        }

        public int Disponible
        {
            get { return Cantidad - Reservada; }
        }

        // Necesario para que MergeSort pueda ordenar items de inventario.
        public int CompareTo(ItemInventario otro)
        {
            if (otro == null)
            {
                return 1;
            }
            return string.CompareOrdinal(Producto.Codigo, otro.Producto.Codigo);
        }
    }
}
