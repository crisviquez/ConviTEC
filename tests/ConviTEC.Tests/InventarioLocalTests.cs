using System;
using ConviTEC.Estructuras;
using ConviTEC.Logica;
using ConviTEC.Modelo;
using Xunit;

namespace ConviTEC.Tests
{
    public class InventarioLocalTests
    {
        private Producto CrearProducto(string codigo)
        {
            return new Producto(codigo, "Producto " + codigo, "Descripcion", "Bebidas", 1000m);
        }

        [Fact]
        public void Reservar_RebajaLoDisponible()
        {
            InventarioLocal inventario = new InventarioLocal();
            inventario.RegistrarProducto(CrearProducto("CAF01"), 10);

            bool resultado = inventario.Reservar("CAF01", 4);

            Assert.True(resultado);
            Assert.Equal(6, inventario.Consultar("CAF01").Disponible);
            Assert.Equal(10, inventario.Consultar("CAF01").Cantidad);
        }

        [Fact]
        public void Reservar_SinDisponibilidad_DevuelveFalse()
        {
            InventarioLocal inventario = new InventarioLocal();
            inventario.RegistrarProducto(CrearProducto("CAF01"), 3);

            Assert.False(inventario.Reservar("CAF01", 5));
            Assert.Equal(0, inventario.Consultar("CAF01").Reservada);
        }

        [Fact]
        public void LiberarReserva_DevuelveLasUnidades()
        {
            InventarioLocal inventario = new InventarioLocal();
            inventario.RegistrarProducto(CrearProducto("CAF01"), 10);
            inventario.Reservar("CAF01", 4);

            inventario.LiberarReserva("CAF01", 4);

            Assert.Equal(10, inventario.Consultar("CAF01").Disponible);
        }

        [Fact]
        public void ConfirmarReserva_RebajaLaCantidadTotal()
        {
            InventarioLocal inventario = new InventarioLocal();
            inventario.RegistrarProducto(CrearProducto("CAF01"), 10);
            inventario.Reservar("CAF01", 4);

            inventario.ConfirmarReserva("CAF01", 4);

            Assert.Equal(6, inventario.Consultar("CAF01").Cantidad);
            Assert.Equal(0, inventario.Consultar("CAF01").Reservada);
        }

        [Fact]
        public void ProductoInexistente_LanzaError()
        {
            InventarioLocal inventario = new InventarioLocal();
            bool lanzo = false;
            try
            {
                inventario.Reservar("NOEXISTE", 1);
            }
            catch (ArgumentException)
            {
                lanzo = true;
            }
            Assert.True(lanzo);
            Assert.Null(inventario.Consultar("NOEXISTE"));
        }

        [Fact]
        public void CantidadInvalida_LanzaError()
        {
            InventarioLocal inventario = new InventarioLocal();
            inventario.RegistrarProducto(CrearProducto("CAF01"), 10);
            bool lanzo = false;
            try
            {
                inventario.AgregarUnidades("CAF01", 0);
            }
            catch (ArgumentException)
            {
                lanzo = true;
            }
            Assert.True(lanzo);
        }

        [Fact]
        public void RegistrarProductoDuplicado_SumaCantidad()
        {
            InventarioLocal inventario = new InventarioLocal();
            inventario.RegistrarProducto(CrearProducto("CAF01"), 5);
            inventario.RegistrarProducto(CrearProducto("CAF01"), 3);

            Assert.Equal(1, inventario.CantidadProductos);
            Assert.Equal(8, inventario.Consultar("CAF01").Cantidad);
        }

        [Fact]
        public void ListarOrdenado_DevuelveOrdenPorCodigo()
        {
            InventarioLocal inventario = new InventarioLocal();
            inventario.RegistrarProducto(CrearProducto("C"), 1);
            inventario.RegistrarProducto(CrearProducto("A"), 1);
            inventario.RegistrarProducto(CrearProducto("B"), 1);

            ListaDinamica<ItemInventario> lista = inventario.ListarOrdenado();

            Assert.Equal("A", lista.Obtener(0).Producto.Codigo);
            Assert.Equal("B", lista.Obtener(1).Producto.Codigo);
            Assert.Equal("C", lista.Obtener(2).Producto.Codigo);
        }
    }
}
