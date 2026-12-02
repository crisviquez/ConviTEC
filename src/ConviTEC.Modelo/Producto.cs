using System;

namespace ConviTEC.Modelo
{
    public class Producto : IComparable<Producto>
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Categoria { get; set; }
        public decimal Precio { get; set; }

        public Producto(string codigo, string nombre, string descripcion, string categoria, decimal precio)
        {
            Codigo = codigo;
            Nombre = nombre;
            Descripcion = descripcion;
            Categoria = categoria;
            Precio = precio;
        }

        public int CompareTo(Producto otro)
        {
            if (otro == null)
            {
                return 1;
            }
            return string.CompareOrdinal(Codigo, otro.Codigo);
        }
    }
}
