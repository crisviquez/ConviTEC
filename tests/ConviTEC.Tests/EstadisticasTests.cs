using System;
using ConviTEC.Estructuras;
using ConviTEC.Logica;
using ConviTEC.Modelo;
using Xunit;

namespace ConviTEC.Tests
{
    public class EstadisticasTests
    {
        private Pedido CrearPedido(string id, decimal precio)
        {
            Pedido pedido = new Pedido(id, "LIB", "Canas");
            pedido.Detalles.Agregar(new DetallePedido("CAF01", 1, precio));
            return pedido;
        }

        [Fact]
        public void ProductoEstrella_SinVentas_DevuelveNull()
        {
            SedeLocal sede = new SedeLocal(new Sede("LIB", "Liberia"));
            Assert.Null(sede.Estadisticas.ProductoEstrella());
        }

        [Fact]
        public void ProductoEstrella_EsElDeMayorIngreso()
        {
            SedeLocal sede = new SedeLocal(new Sede("LIB", "Liberia"));
            sede.Ventas.Registrar(new Venta("LIB", "CAF01", 2, 1000m, DateTime.Now));
            sede.Ventas.Registrar(new Venta("LIB", "PAN01", 1, 5000m, DateTime.Now));
            sede.Ventas.Registrar(new Venta("LIB", "CAF01", 1, 1000m, DateTime.Now));

            IngresoProducto estrella = sede.Estadisticas.ProductoEstrella();

            Assert.Equal("PAN01", estrella.CodigoProducto);
            Assert.Equal(5000m, estrella.Ingreso);
        }

        [Fact]
        public void PeoresPedidos_SinPedidosEntregados_DevuelveListaVacia()
        {
            SedeLocal sede = new SedeLocal(new Sede("LIB", "Liberia"));
            Assert.Equal(0, sede.Estadisticas.PeoresPedidos(3).Cantidad);
        }

        [Fact]
        public void PeoresPedidos_OrdenaDelMenorAlMayorRendimiento()
        {
            SedeLocal sede = new SedeLocal(new Sede("LIB", "Liberia"));
            sede.Pedidos.Agregar(CrearPedido("A", 1000m));
            sede.Pedidos.Agregar(CrearPedido("B", 500m));
            sede.Pedidos.Agregar(CrearPedido("C", 3000m));
            sede.EntregarPedido("A", 10);
            sede.EntregarPedido("B", 50);
            sede.EntregarPedido("C", 30);

            ListaDinamica<RendimientoPedido> peores = sede.Estadisticas.PeoresPedidos(2);

            Assert.Equal(2, peores.Cantidad);
            Assert.Equal("B", peores.Obtener(0).Pedido.Id);
            Assert.Equal("A", peores.Obtener(1).Pedido.Id);
        }

        [Fact]
        public void PeoresPedidos_TiempoCero_NoDivideEntreCero()
        {
            SedeLocal sede = new SedeLocal(new Sede("LIB", "Liberia"));
            sede.Pedidos.Agregar(CrearPedido("A", 1000m));
            sede.Pedidos.Agregar(CrearPedido("B", 1000m));
            sede.EntregarPedido("A", 0);
            sede.EntregarPedido("B", 20);

            ListaDinamica<RendimientoPedido> peores = sede.Estadisticas.PeoresPedidos(2);

            Assert.Equal("B", peores.Obtener(0).Pedido.Id);
            Assert.Equal("A", peores.Obtener(1).Pedido.Id);
        }

        [Fact]
        public void PeoresPedidos_CantidadInvalida_LanzaError()
        {
            SedeLocal sede = new SedeLocal(new Sede("LIB", "Liberia"));
            bool lanzo = false;
            try
            {
                sede.Estadisticas.PeoresPedidos(0);
            }
            catch (ArgumentException)
            {
                lanzo = true;
            }
            Assert.True(lanzo);
        }

        [Fact]
        public void EntregarPedido_RegistraLasVentasDelPedido()
        {
            SedeLocal sede = new SedeLocal(new Sede("LIB", "Liberia"));
            sede.Pedidos.Agregar(CrearPedido("A", 1000m));

            sede.EntregarPedido("A", 15);

            Assert.Equal(1, sede.Ventas.Cantidad);
            Assert.Equal(1000m, sede.Ventas.TotalIngresos());
        }
    }
}
