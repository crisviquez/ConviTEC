using System;
using ConviTEC.Estructuras;
using ConviTEC.Logica;
using ConviTEC.Modelo;
using Xunit;

namespace ConviTEC.Tests
{
    public class InventarioGlobalTests
    {
        private Producto CrearProducto(string codigo)
        {
            return new Producto(codigo, "Producto " + codigo, "Descripcion", "Bebidas", 1000m);
        }

        [Fact]
        public void ActualizarExistencia_DosSedes_SumaTotal()
        {
            InventarioGlobal global = new InventarioGlobal();
            global.ActualizarExistencia(CrearProducto("CAF01"), "LIB", 5);
            global.ActualizarExistencia(CrearProducto("CAF01"), "SJO", 7);

            ProductoGlobal producto = global.Consultar("CAF01");

            Assert.Equal(1, global.CantidadProductos);
            Assert.Equal(12, producto.CantidadTotal);
            Assert.Equal(7, producto.ObtenerCantidad("SJO"));
        }

        [Fact]
        public void ActualizarExistencia_MismaSede_ReemplazaCantidad()
        {
            InventarioGlobal global = new InventarioGlobal();
            global.ActualizarExistencia(CrearProducto("CAF01"), "LIB", 5);
            global.ActualizarExistencia(CrearProducto("CAF01"), "LIB", 2);

            Assert.Equal(2, global.Consultar("CAF01").CantidadTotal);
            Assert.Equal(1, global.Consultar("CAF01").Existencias.Cantidad);
        }

        [Fact]
        public void Consultar_Inexistente_DevuelveNullYSedeSinReporteDaCero()
        {
            InventarioGlobal global = new InventarioGlobal();
            Assert.Null(global.Consultar("NOEXISTE"));

            global.ActualizarExistencia(CrearProducto("CAF01"), "LIB", 5);
            Assert.Equal(0, global.Consultar("CAF01").ObtenerCantidad("ALA"));
        }

        [Fact]
        public void ListarCatalogo_VacioYOrdenadoPorCodigo()
        {
            InventarioGlobal global = new InventarioGlobal();
            Assert.Equal(0, global.ListarCatalogo().Cantidad);

            global.ActualizarExistencia(CrearProducto("C"), "LIB", 1);
            global.ActualizarExistencia(CrearProducto("A"), "LIB", 1);
            global.ActualizarExistencia(CrearProducto("B"), "LIB", 1);

            ListaDinamica<ProductoGlobal> lista = global.ListarCatalogo();
            Assert.Equal("A", lista.Obtener(0).Producto.Codigo);
            Assert.Equal("C", lista.Obtener(2).Producto.Codigo);
        }

        [Fact]
        public void SedesConDisponibilidad_FiltraPorCantidad()
        {
            InventarioGlobal global = new InventarioGlobal();
            global.ActualizarExistencia(CrearProducto("CAF01"), "LIB", 2);
            global.ActualizarExistencia(CrearProducto("CAF01"), "SJO", 10);

            ListaDinamica<string> sedes = global.SedesConDisponibilidad("CAF01", 5);

            Assert.Equal(1, sedes.Cantidad);
            Assert.Equal("SJO", sedes.Obtener(0));
            Assert.Equal(0, global.SedesConDisponibilidad("CAF01", 50).Cantidad);
            Assert.Equal(0, global.SedesConDisponibilidad("NOEXISTE", 1).Cantidad);
        }

        [Fact]
        public void SedesConDisponibilidad_CantidadInvalida_LanzaError()
        {
            InventarioGlobal global = new InventarioGlobal();
            bool lanzo = false;
            try
            {
                global.SedesConDisponibilidad("CAF01", 0);
            }
            catch (ArgumentException)
            {
                lanzo = true;
            }
            Assert.True(lanzo);
        }

        [Fact]
        public void ActualizarExistencia_DatosInvalidos_LanzaError()
        {
            InventarioGlobal global = new InventarioGlobal();
            bool lanzoNegativa = false;
            bool lanzoSedeVacia = false;
            bool lanzoNulo = false;
            try
            {
                global.ActualizarExistencia(CrearProducto("CAF01"), "LIB", -1);
            }
            catch (ArgumentException)
            {
                lanzoNegativa = true;
            }
            try
            {
                global.ActualizarExistencia(CrearProducto("CAF01"), "", 1);
            }
            catch (ArgumentException)
            {
                lanzoSedeVacia = true;
            }
            try
            {
                global.ActualizarExistencia(null, "LIB", 1);
            }
            catch (ArgumentNullException)
            {
                lanzoNulo = true;
            }
            Assert.True(lanzoNegativa);
            Assert.True(lanzoSedeVacia);
            Assert.True(lanzoNulo);
        }

        [Fact]
        public void ActualizarDesdeInventario_UsaLoDisponibleNoLoReservado()
        {
            InventarioLocal inventario = new InventarioLocal();
            inventario.RegistrarProducto(CrearProducto("CAF01"), 10);
            inventario.Reservar("CAF01", 4);
            InventarioGlobal global = new InventarioGlobal();

            global.ActualizarDesdeInventario("LIB", inventario);

            Assert.Equal(6, global.Consultar("CAF01").ObtenerCantidad("LIB"));
        }
    }
}
