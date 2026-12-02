using System;
using ConviTEC.Estructuras;
using ConviTEC.Modelo;

namespace ConviTEC.Logica
{
    // Copia local del inventario de todas las sedes. Se actualiza con los mensajes de sincronización.
    public class InventarioGlobal
    {
        private ArbolAVL<ProductoGlobal> productos;

        public InventarioGlobal()
        {
            productos = new ArbolAVL<ProductoGlobal>();
        }

        public int CantidadProductos
        {
            get { return productos.Cantidad; }
        }

        // Registra lo disponible de un producto en una sede (crea el producto si es nuevo).
        public void ActualizarExistencia(Producto producto, string codigoSede, int disponible)
        {
            if (producto == null)
            {
                throw new ArgumentNullException("producto");
            }
            if (codigoSede == null || codigoSede.Length == 0)
            {
                throw new ArgumentException("El código de sede no puede estar vacío.", "codigoSede");
            }
            if (disponible < 0)
            {
                throw new ArgumentException("La cantidad no puede ser negativa.", "disponible");
            }

            ProductoGlobal global = productos.Buscar(producto.Codigo);
            if (global == null)
            {
                global = new ProductoGlobal(producto);
                productos.Insertar(producto.Codigo, global);
            }
            else
            {
                global.Producto = producto;
            }
            global.ActualizarExistencia(codigoSede, disponible);
        }

        // Copia lo disponible de un inventario local (sirve para la propia sede).
        public void ActualizarDesdeInventario(string codigoSede, InventarioLocal inventario)
        {
            if (inventario == null)
            {
                throw new ArgumentNullException("inventario");
            }
            ListaDinamica<ItemInventario> items = inventario.ListarOrdenado();
            for (int i = 0; i < items.Cantidad; i++)
            {
                ItemInventario item = items.Obtener(i);
                ActualizarExistencia(item.Producto, codigoSede, item.Disponible);
            }
        }

        // Devuelve null si el producto no está en el catálogo global.
        public ProductoGlobal Consultar(string codigo)
        {
            return productos.Buscar(codigo);
        }

        // Ya viene ordenado por código gracias al recorrido en orden del AVL.
        public ListaDinamica<ProductoGlobal> ListarCatalogo()
        {
            return productos.ObtenerValoresEnOrden();
        }

        // Códigos de las sedes que tienen al menos la cantidad pedida. Lista vacía si no hay ninguna.
        public ListaDinamica<string> SedesConDisponibilidad(string codigo, int cantidad)
        {
            if (cantidad <= 0)
            {
                throw new ArgumentException("La cantidad debe ser mayor que cero.", "cantidad");
            }

            ListaDinamica<string> sedes = new ListaDinamica<string>();
            ProductoGlobal global = productos.Buscar(codigo);
            if (global == null)
            {
                return sedes;
            }

            for (int i = 0; i < global.Existencias.Cantidad; i++)
            {
                ExistenciaSede existencia = global.Existencias.Obtener(i);
                if (existencia.Cantidad >= cantidad)
                {
                    sedes.Agregar(existencia.CodigoSede);
                }
            }
            return sedes;
        }
    }
}
