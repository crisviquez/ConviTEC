using System;
using ConviTEC.Estructuras;
using ConviTEC.Modelo;

namespace ConviTEC.Logica
{
    public class InventarioLocal
    {
        private ArbolAVL<ItemInventario> items;

        public InventarioLocal()
        {
            items = new ArbolAVL<ItemInventario>();
        }

        public int CantidadProductos
        {
            get { return items.Cantidad; }
        }

        public void RegistrarProducto(Producto producto, int cantidadInicial)
        {
            if (producto == null)
            {
                throw new ArgumentNullException("producto");
            }
            if (cantidadInicial < 0)
            {
                throw new ArgumentException("La cantidad no puede ser negativa.", "cantidadInicial");
            }

            ItemInventario existente = items.Buscar(producto.Codigo);
            if (existente == null)
            {
                items.Insertar(producto.Codigo, new ItemInventario(producto, cantidadInicial));
            }
            else
            {
                existente.Cantidad += cantidadInicial;
            }
        }

        // Devuelve null si el producto no está en la sede.
        public ItemInventario Consultar(string codigo)
        {
            return items.Buscar(codigo);
        }

        public void AgregarUnidades(string codigo, int cantidad)
        {
            ValidarCantidadPositiva(cantidad);
            ItemInventario item = ObtenerObligatorio(codigo);
            item.Cantidad += cantidad;
        }

        // Reserva unidades para un pedido. Devuelve false si no hay disponibilidad.
        public bool Reservar(string codigo, int cantidad)
        {
            ValidarCantidadPositiva(cantidad);
            ItemInventario item = ObtenerObligatorio(codigo);
            if (item.Disponible < cantidad)
            {
                return false;
            }
            item.Reservada += cantidad;
            return true;
        }

        public void LiberarReserva(string codigo, int cantidad)
        {
            ValidarCantidadPositiva(cantidad);
            ItemInventario item = ObtenerObligatorio(codigo);
            if (item.Reservada < cantidad)
            {
                throw new InvalidOperationException("No hay suficientes unidades reservadas para liberar.");
            }
            item.Reservada -= cantidad;
        }

        // Al confirmar un pedido, las unidades reservadas salen del inventario.
        public void ConfirmarReserva(string codigo, int cantidad)
        {
            ValidarCantidadPositiva(cantidad);
            ItemInventario item = ObtenerObligatorio(codigo);
            if (item.Reservada < cantidad)
            {
                throw new InvalidOperationException("No hay suficientes unidades reservadas para confirmar.");
            }
            item.Reservada -= cantidad;
            item.Cantidad -= cantidad;
        }

        // Descuenta unidades libres (ventas directas en mostrador).
        public void Descontar(string codigo, int cantidad)
        {
            ValidarCantidadPositiva(cantidad);
            ItemInventario item = ObtenerObligatorio(codigo);
            if (item.Disponible < cantidad)
            {
                throw new InvalidOperationException("No hay suficientes unidades disponibles.");
            }
            item.Cantidad -= cantidad;
        }

        // Lista los items ordenados por código de producto.
        public ListaDinamica<ItemInventario> ListarOrdenado()
        {
            ListaDinamica<ItemInventario> lista = items.ObtenerValoresEnOrden();
            MergeSort.Ordenar(lista);
            return lista;
        }

        private ItemInventario ObtenerObligatorio(string codigo)
        {
            ItemInventario item = items.Buscar(codigo);
            if (item == null)
            {
                throw new ArgumentException("El producto no existe en esta sede: " + codigo, "codigo");
            }
            return item;
        }

        private void ValidarCantidadPositiva(int cantidad)
        {
            if (cantidad <= 0)
            {
                throw new ArgumentException("La cantidad debe ser mayor que cero.", "cantidad");
            }
        }
    }
}
