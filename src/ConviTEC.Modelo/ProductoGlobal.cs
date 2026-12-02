using System;
using ConviTEC.Estructuras;

namespace ConviTEC.Modelo
{
    public class ExistenciaSede
    {
        public string CodigoSede { get; set; }
        public int Cantidad { get; set; }

        public ExistenciaSede(string codigoSede, int cantidad)
        {
            CodigoSede = codigoSede;
            Cantidad = cantidad;
        }
    }

    // Un producto del catálogo global con lo que cada sede dijo tener disponible.
    public class ProductoGlobal
    {
        public Producto Producto { get; set; }
        public ListaDinamica<ExistenciaSede> Existencias { get; set; }

        public ProductoGlobal(Producto producto)
        {
            if (producto == null)
            {
                throw new ArgumentNullException("producto");
            }
            Producto = producto;
            Existencias = new ListaDinamica<ExistenciaSede>();
        }

        public int CantidadTotal
        {
            get
            {
                int total = 0;
                for (int i = 0; i < Existencias.Cantidad; i++)
                {
                    total += Existencias.Obtener(i).Cantidad;
                }
                return total;
            }
        }

        // Si la sede ya estaba, reemplaza su cantidad; si no, la agrega.
        public void ActualizarExistencia(string codigoSede, int cantidad)
        {
            for (int i = 0; i < Existencias.Cantidad; i++)
            {
                ExistenciaSede existencia = Existencias.Obtener(i);
                if (existencia.CodigoSede == codigoSede)
                {
                    existencia.Cantidad = cantidad;
                    return;
                }
            }
            Existencias.Agregar(new ExistenciaSede(codigoSede, cantidad));
        }

        // Devuelve 0 si la sede no reportó este producto.
        public int ObtenerCantidad(string codigoSede)
        {
            for (int i = 0; i < Existencias.Cantidad; i++)
            {
                ExistenciaSede existencia = Existencias.Obtener(i);
                if (existencia.CodigoSede == codigoSede)
                {
                    return existencia.Cantidad;
                }
            }
            return 0;
        }
    }
}
