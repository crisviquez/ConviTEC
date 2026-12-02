using System;
using ConviTEC.Estructuras;
using ConviTEC.Logica;
using ConviTEC.Modelo;
using Xunit;

namespace ConviTEC.Tests
{
    public class ModeloVentasTests
    {
        private Pedido CrearPedido(string id)
        {
            Pedido pedido = new Pedido(id, "LIB", "Canas");
            pedido.Detalles.Agregar(new DetallePedido("CAF01", 2, 1000m));
            pedido.Detalles.Agregar(new DetallePedido("PAN01", 1, 500m));
            return pedido;
        }

        [Fact]
        public void Registrar_VentaValida_SeAgregaYSumaIngresos()
        {
            RegistroVentas registro = new RegistroVentas();
            registro.Registrar(new Venta("LIB", "CAF01", 2, 1000m, DateTime.Now));
            Assert.Equal(1, registro.Cantidad);
            Assert.Equal(2000m, registro.TotalIngresos());
        }

        [Fact]
        public void TotalIngresos_SinVentas_EsCero()
        {
            RegistroVentas registro = new RegistroVentas();
            Assert.Equal(0m, registro.TotalIngresos());
            Assert.Equal(0, registro.ObtenerTodas().Cantidad);
        }

        [Fact]
        public void Registrar_VentaNula_LanzaError()
        {
            RegistroVentas registro = new RegistroVentas();
            bool lanzo = false;
            try
            {
                registro.Registrar(null);
            }
            catch (ArgumentNullException)
            {
                lanzo = true;
            }
            Assert.True(lanzo);
        }

        [Fact]
        public void Registrar_CantidadCero_LanzaError()
        {
            RegistroVentas registro = new RegistroVentas();
            bool lanzo = false;
            try
            {
                registro.Registrar(new Venta("LIB", "CAF01", 0, 1000m, DateTime.Now));
            }
            catch (ArgumentException)
            {
                lanzo = true;
            }
            Assert.True(lanzo);
            Assert.Equal(0, registro.Cantidad);
        }

        [Fact]
        public void Registrar_PrecioNegativo_LanzaError()
        {
            RegistroVentas registro = new RegistroVentas();
            bool lanzo = false;
            try
            {
                registro.Registrar(new Venta("LIB", "CAF01", 1, -5m, DateTime.Now));
            }
            catch (ArgumentException)
            {
                lanzo = true;
            }
            Assert.True(lanzo);
        }

        [Fact]
        public void Registrar_CodigoProductoVacioONulo_LanzaError()
        {
            RegistroVentas registro = new RegistroVentas();
            bool lanzoVacio = false;
            bool lanzoNulo = false;
            try
            {
                registro.Registrar(new Venta("LIB", "", 1, 100m, DateTime.Now));
            }
            catch (ArgumentException)
            {
                lanzoVacio = true;
            }
            try
            {
                registro.Registrar(new Venta("LIB", null, 1, 100m, DateTime.Now));
            }
            catch (ArgumentException)
            {
                lanzoNulo = true;
            }
            Assert.True(lanzoVacio);
            Assert.True(lanzoNulo);
        }

        [Fact]
        public void RegistrarPedidoEntregado_PedidoPendiente_LanzaError()
        {
            RegistroVentas registro = new RegistroVentas();
            bool lanzo = false;
            try
            {
                registro.RegistrarPedidoEntregado(CrearPedido("P1"), DateTime.Now);
            }
            catch (InvalidOperationException)
            {
                lanzo = true;
            }
            Assert.True(lanzo);
            Assert.Equal(0, registro.Cantidad);
        }

        [Fact]
        public void RegistrarPedidoEntregado_CreaUnaVentaPorDetalle()
        {
            RegistroVentas registro = new RegistroVentas();
            Pedido pedido = CrearPedido("P1");
            pedido.Estado = EstadoPedido.Entregado;

            registro.RegistrarPedidoEntregado(pedido, DateTime.Now);

            Assert.Equal(2, registro.Cantidad);
            Assert.Equal(2500m, registro.TotalIngresos());
        }

        [Fact]
        public void Pedido_AgregarSedeParticipante_NoDuplica()
        {
            Pedido pedido = new Pedido("P1", "LIB", "Canas");
            pedido.AgregarSedeParticipante("SJO");
            pedido.AgregarSedeParticipante("SJO");
            pedido.AgregarSedeParticipante("ALA");
            Assert.Equal(2, pedido.SedesParticipantes.Cantidad);
        }

        [Fact]
        public void Pedido_AgregarSedeParticipante_CodigoVacio_LanzaError()
        {
            Pedido pedido = new Pedido("P1", "LIB", "Canas");
            bool lanzo = false;
            try
            {
                pedido.AgregarSedeParticipante("");
            }
            catch (ArgumentException)
            {
                lanzo = true;
            }
            Assert.True(lanzo);
        }

        [Fact]
        public void Pedido_MontoTotal_SumaDetallesYVacioEsCero()
        {
            Assert.Equal(2500m, CrearPedido("P1").MontoTotal);
            Assert.Equal(0m, new Pedido("P2", "LIB", "Canas").MontoTotal);
        }

        [Fact]
        public void GestorPedidos_CancelarInexistente_LanzaError()
        {
            GestorPedidos gestor = new GestorPedidos();
            bool lanzo = false;
            try
            {
                gestor.Cancelar("NOEXISTE");
            }
            catch (InvalidOperationException)
            {
                lanzo = true;
            }
            Assert.True(lanzo);
        }

        [Fact]
        public void GestorPedidos_Cancelar_SacaDePendientesYMarcaCancelado()
        {
            GestorPedidos gestor = new GestorPedidos();
            gestor.Agregar(CrearPedido("P1"));

            Pedido cancelado = gestor.Cancelar("P1");

            Assert.Equal(EstadoPedido.Cancelado, cancelado.Estado);
            Assert.Equal(0, gestor.CantidadPendientes);
            Assert.Equal(1, gestor.CantidadHistorial);
        }
    }
}
