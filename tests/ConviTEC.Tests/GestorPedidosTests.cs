using System;
using ConviTEC.Estructuras;
using ConviTEC.Logica;
using ConviTEC.Modelo;
using Xunit;

namespace ConviTEC.Tests
{
    public class GestorPedidosTests
    {
        private Pedido CrearPedido(string id, string destino)
        {
            Pedido pedido = new Pedido(id, "LIB", destino);
            pedido.Detalles.Agregar(new DetallePedido("CAF01", 2, 1000m));
            return pedido;
        }

        [Fact]
        public void Agregar_PedidoPendiente_QuedaEnPendientesEHistorial()
        {
            GestorPedidos gestor = new GestorPedidos();
            gestor.Agregar(CrearPedido("P1", "Canas"));

            Assert.Equal(1, gestor.CantidadPendientes);
            Assert.Equal(1, gestor.CantidadHistorial);
            Assert.NotNull(gestor.Buscar("P1"));
        }

        [Fact]
        public void Agregar_PedidoCancelado_SoloQuedaEnHistorial()
        {
            GestorPedidos gestor = new GestorPedidos();
            Pedido pedido = CrearPedido("P1", "Canas");
            pedido.Estado = EstadoPedido.Cancelado;
            gestor.Agregar(pedido);

            Assert.Equal(0, gestor.CantidadPendientes);
            Assert.Equal(1, gestor.CantidadHistorial);
        }

        [Fact]
        public void Agregar_IdDuplicado_LanzaError()
        {
            GestorPedidos gestor = new GestorPedidos();
            gestor.Agregar(CrearPedido("P1", "Canas"));
            bool lanzo = false;
            try
            {
                gestor.Agregar(CrearPedido("P1", "Heredia"));
            }
            catch (InvalidOperationException)
            {
                lanzo = true;
            }
            Assert.True(lanzo);
        }

        [Fact]
        public void Buscar_IdInexistenteOVacio_DevuelveNull()
        {
            GestorPedidos gestor = new GestorPedidos();
            Assert.Null(gestor.Buscar("NOEXISTE"));
            Assert.Null(gestor.Buscar(""));
            Assert.Null(gestor.Buscar(null));
        }

        [Fact]
        public void MarcarEntregado_SacaDePendientesYGuardaTiempo()
        {
            GestorPedidos gestor = new GestorPedidos();
            gestor.Agregar(CrearPedido("P1", "Canas"));

            Pedido entregado = gestor.MarcarEntregado("P1", 65);

            Assert.Equal(EstadoPedido.Entregado, entregado.Estado);
            Assert.Equal(65, entregado.TiempoTraslado);
            Assert.Equal(0, gestor.CantidadPendientes);
            Assert.Equal(1, gestor.ObtenerEntregados().Cantidad);
        }

        [Fact]
        public void MarcarEntregado_PedidoNoPendiente_LanzaError()
        {
            GestorPedidos gestor = new GestorPedidos();
            bool lanzo = false;
            try
            {
                gestor.MarcarEntregado("P1", 10);
            }
            catch (InvalidOperationException)
            {
                lanzo = true;
            }
            Assert.True(lanzo);
        }

        [Fact]
        public void ObtenerPendientesPorDestino_FiltraYAceptaVacio()
        {
            GestorPedidos gestor = new GestorPedidos();
            gestor.Agregar(CrearPedido("P1", "Canas"));
            gestor.Agregar(CrearPedido("P2", "Heredia"));
            gestor.Agregar(CrearPedido("P3", "Canas"));

            Assert.Equal(2, gestor.ObtenerPendientesPorDestino("Canas").Cantidad);
            Assert.Equal(0, gestor.ObtenerPendientesPorDestino("Limon").Cantidad);
        }

        [Fact]
        public void GenerarId_UsaCodigoDeSedeYConsecutivo()
        {
            GestorPedidos gestor = new GestorPedidos();
            Assert.Equal("LIB-0001", gestor.GenerarId("LIB"));
            gestor.Agregar(CrearPedido("LIB-0001", "Canas"));
            Assert.Equal("LIB-0002", gestor.GenerarId("LIB"));
        }
    }
}
