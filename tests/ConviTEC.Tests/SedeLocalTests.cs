using System;
using ConviTEC.Estructuras;
using ConviTEC.Logica;
using ConviTEC.Modelo;
using Xunit;

namespace ConviTEC.Tests
{
    public class SedeLocalTests
    {
        private SedeLocal CrearSede()
        {
            SedeLocal sede = new SedeLocal(new Sede("LIB", "Liberia"));
            sede.Inventario.RegistrarProducto(new Producto("CAF01", "Cafe", "Cafe molido", "Bebidas", 1000m), 10);
            sede.Inventario.RegistrarProducto(new Producto("PAN01", "Pan", "Pan dulce", "Comida", 500m), 1);
            return sede;
        }

        private Pedido CrearPedido(string id, string codigo, int cantidad)
        {
            Pedido pedido = new Pedido(id, "LIB", "Canas");
            pedido.Detalles.Agregar(new DetallePedido(codigo, cantidad, 1000m));
            return pedido;
        }

        [Fact]
        public void ReservarDetalles_TodoDisponible_ReservaTodo()
        {
            SedeLocal sede = CrearSede();
            Pedido pedido = CrearPedido("P1", "CAF01", 4);

            bool resultado = sede.ReservarDetalles(pedido.Detalles);

            Assert.True(resultado);
            Assert.Equal(4, sede.Inventario.Consultar("CAF01").Reservada);
        }

        [Fact]
        public void ReservarDetalles_UnoSinStock_NoReservaNada()
        {
            SedeLocal sede = CrearSede();
            Pedido pedido = CrearPedido("P1", "CAF01", 5);
            pedido.Detalles.Agregar(new DetallePedido("PAN01", 3, 500m));

            bool resultado = sede.ReservarDetalles(pedido.Detalles);

            Assert.False(resultado);
            Assert.Equal(0, sede.Inventario.Consultar("CAF01").Reservada);
            Assert.Equal(0, sede.Inventario.Consultar("PAN01").Reservada);
        }

        [Fact]
        public void ReservarDetalles_ProductoInexistente_DevuelveFalseYLiberaLoReservado()
        {
            SedeLocal sede = CrearSede();
            Pedido pedido = CrearPedido("P1", "CAF01", 2);
            pedido.Detalles.Agregar(new DetallePedido("NOEXISTE", 1, 100m));

            bool resultado = sede.ReservarDetalles(pedido.Detalles);

            Assert.False(resultado);
            Assert.Equal(0, sede.Inventario.Consultar("CAF01").Reservada);
        }

        [Fact]
        public void ReservarDetalles_ListaVacia_DevuelveTrue()
        {
            SedeLocal sede = CrearSede();
            Assert.True(sede.ReservarDetalles(new ListaDinamica<DetallePedido>()));
        }

        [Fact]
        public void AceptarPedido_RebajaInventarioYQuedaPendiente()
        {
            SedeLocal sede = CrearSede();
            Pedido pedido = CrearPedido("P1", "CAF01", 4);
            sede.ReservarDetalles(pedido.Detalles);

            sede.AceptarPedido(pedido, pedido.Detalles);

            Assert.Equal(6, sede.Inventario.Consultar("CAF01").Cantidad);
            Assert.Equal(0, sede.Inventario.Consultar("CAF01").Reservada);
            Assert.Equal(1, sede.Pedidos.CantidadPendientes);
        }

        [Fact]
        public void AceptarPedido_PedidoNoPendiente_LanzaError()
        {
            SedeLocal sede = CrearSede();
            Pedido pedido = CrearPedido("P1", "CAF01", 1);
            pedido.Estado = EstadoPedido.Cancelado;
            bool lanzo = false;
            try
            {
                sede.AceptarPedido(pedido, pedido.Detalles);
            }
            catch (InvalidOperationException)
            {
                lanzo = true;
            }
            Assert.True(lanzo);
        }

        [Fact]
        public void RegistrarPedidoCancelado_LiberaReservasYQuedaEnHistorial()
        {
            SedeLocal sede = CrearSede();
            Pedido pedido = CrearPedido("P1", "CAF01", 4);
            sede.ReservarDetalles(pedido.Detalles);

            sede.RegistrarPedidoCancelado(pedido, pedido.Detalles);

            Assert.Equal(10, sede.Inventario.Consultar("CAF01").Disponible);
            Assert.Equal(EstadoPedido.Cancelado, pedido.Estado);
            Assert.Equal(0, sede.Pedidos.CantidadPendientes);
            Assert.Equal(1, sede.Pedidos.CantidadHistorial);
        }

        [Fact]
        public void VenderDirecto_DescuentaInventarioYRegistraVenta()
        {
            SedeLocal sede = CrearSede();

            Venta venta = sede.VenderDirecto("CAF01", 3, DateTime.Now);

            Assert.Equal(3000m, venta.MontoTotal);
            Assert.Equal("LIB", venta.CodigoSede);
            Assert.Equal(7, sede.Inventario.Consultar("CAF01").Cantidad);
            Assert.Equal(1, sede.Ventas.Cantidad);
        }

        [Fact]
        public void VenderDirecto_SinStock_NoRegistraNada()
        {
            SedeLocal sede = CrearSede();
            bool lanzo = false;
            try
            {
                sede.VenderDirecto("PAN01", 5, DateTime.Now);
            }
            catch (InvalidOperationException)
            {
                lanzo = true;
            }
            Assert.True(lanzo);
            Assert.Equal(1, sede.Inventario.Consultar("PAN01").Cantidad);
            Assert.Equal(0, sede.Ventas.Cantidad);
        }

        [Fact]
        public void VenderDirecto_ProductoInexistenteOCantidadInvalida_LanzaError()
        {
            SedeLocal sede = CrearSede();
            bool lanzoInexistente = false;
            bool lanzoCantidad = false;
            try
            {
                sede.VenderDirecto("NOEXISTE", 1, DateTime.Now);
            }
            catch (ArgumentException)
            {
                lanzoInexistente = true;
            }
            try
            {
                sede.VenderDirecto("CAF01", 0, DateTime.Now);
            }
            catch (ArgumentException)
            {
                lanzoCantidad = true;
            }
            Assert.True(lanzoInexistente);
            Assert.True(lanzoCantidad);
            Assert.Equal(10, sede.Inventario.Consultar("CAF01").Cantidad);
        }
                [Fact]
        public void VenderDirecto_PrecioNegativo_DevuelveLasUnidades()
        {
            SedeLocal sede = new SedeLocal(new Sede("LIB", "Liberia"));
            sede.Inventario.RegistrarProducto(new Producto("RAR01", "Raro", "Precio malo", "Otros", -5m), 4);
            bool lanzo = false;
            try
            {
                sede.VenderDirecto("RAR01", 2, DateTime.Now);
            }
            catch (ArgumentException)
            {
                lanzo = true;
            }
            Assert.True(lanzo);
            Assert.Equal(4, sede.Inventario.Consultar("RAR01").Cantidad);
            Assert.Equal(0, sede.Ventas.Cantidad);
        }
    }
}
