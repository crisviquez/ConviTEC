using System;
using ConviTEC.Estructuras;
using ConviTEC.Grado;
using ConviTEC.Modelo;
using Xunit;

namespace ConviTEC.Tests
{
    public class PlanificadorEntregasTests
    {
        private ListaDinamica<Pedido> Pedidos(params string[] destinos)
        {
            ListaDinamica<Pedido> lista = new ListaDinamica<Pedido>();
            for (int i = 0; i < destinos.Length; i++)
            {
                lista.Agregar(RedDePrueba.CrearPedido("P" + (i + 1), "SJO", destinos[i], 1000m));
            }
            return lista;
        }

        [Fact]
        public void Planificar_EligeSiempreElDestinoMasCercanoYRecalcula()
        {
            PlanificadorEntregas planificador = new PlanificadorEntregas(RedDePrueba.CrearGrafo());
            ResultadoPlanEntrega plan = planificador.Planificar("SJO", Pedidos("Limón (Sede)", "Cartago", "Heredia"));

            // SJO -> Heredia (20) -> Cartago (20 + 45 = 65) -> Limón (15 + 45 + 75 = 135).
            Assert.Equal(3, plan.Paradas.Cantidad);
            Assert.Equal("Heredia", plan.Paradas.Obtener(0).Destino);
            Assert.Equal(20, plan.Paradas.Obtener(0).MinutosDesdeUbicacionAnterior);
            Assert.Equal("Cartago", plan.Paradas.Obtener(1).Destino);
            Assert.Equal(65, plan.Paradas.Obtener(1).MinutosDesdeUbicacionAnterior);
            Assert.Equal("Limón (Sede)", plan.Paradas.Obtener(2).Destino);
            Assert.Equal(135, plan.Paradas.Obtener(2).MinutosDesdeUbicacionAnterior);
            Assert.Equal(220, plan.TiempoTotal);
            Assert.Equal(220, plan.Paradas.Obtener(2).MinutosAcumulados);
        }

        [Fact]
        public void Planificar_PedidosAlMismoDestino_SeEntreganEnUnaVisita()
        {
            PlanificadorEntregas planificador = new PlanificadorEntregas(RedDePrueba.CrearGrafo());
            ResultadoPlanEntrega plan = planificador.Planificar("SJO", Pedidos("Cartago", "cartago", "Heredia"));

            Assert.Equal(2, plan.Paradas.Cantidad);
            Assert.Equal(2, plan.Paradas.Obtener(1).Pedidos.Cantidad);
        }

        [Fact]
        public void Planificar_DestinosInalcanzables_QuedanSeparados()
        {
            PlanificadorEntregas planificador = new PlanificadorEntregas(RedDePrueba.CrearGrafo());
            ResultadoPlanEntrega plan = planificador.Planificar("LIB", Pedidos("Cañas", "Cartago", "Marte"));

            Assert.Equal(1, plan.Paradas.Cantidad);
            Assert.Equal(65, plan.TiempoTotal);
            Assert.Equal(2, plan.PedidosInalcanzables.Cantidad);
        }

        [Fact]
        public void Planificar_SinPedidos_PlanVacio()
        {
            PlanificadorEntregas planificador = new PlanificadorEntregas(RedDePrueba.CrearGrafo());
            ResultadoPlanEntrega plan = planificador.Planificar("SJO", new ListaDinamica<Pedido>());

            Assert.Equal(0, plan.Paradas.Cantidad);
            Assert.Equal(0, plan.TiempoTotal);
        }

        [Fact]
        public void Planificar_NoModificaLaListaRecibida()
        {
            PlanificadorEntregas planificador = new PlanificadorEntregas(RedDePrueba.CrearGrafo());
            ListaDinamica<Pedido> pendientes = Pedidos("Cartago", "Heredia");
            planificador.Planificar("SJO", pendientes);

            Assert.Equal(2, pendientes.Cantidad);
            Assert.Equal(EstadoPedido.Pendiente, pendientes.Obtener(0).Estado);
        }

        [Fact]
        public void CalcularSiguienteParada_IncluyeElCamino()
        {
            PlanificadorEntregas planificador = new PlanificadorEntregas(RedDePrueba.CrearGrafo());
            ParadaEntrega parada = planificador.CalcularSiguienteParada("ALA", Pedidos("Cartago"));

            Assert.Equal("Cartago", parada.Destino);
            Assert.Equal(80, parada.MinutosDesdeUbicacionAnterior);
            Assert.Equal(3, parada.Camino.Cantidad);
            Assert.Equal("San José (Sede)", parada.Camino.Obtener(1));
        }

        [Fact]
        public void CalcularSiguienteParada_SinAlcanzables_DevuelveNull()
        {
            PlanificadorEntregas planificador = new PlanificadorEntregas(RedDePrueba.CrearGrafo());

            Assert.Null(planificador.CalcularSiguienteParada("LIB", Pedidos("Cartago")));
            Assert.Null(planificador.CalcularSiguienteParada("LIB", new ListaDinamica<Pedido>()));
        }

        [Fact]
        public void Constructor_GrafoNulo_LanzaExcepcion()
        {
            bool lanzo = false;
            try
            {
                new PlanificadorEntregas(null);
            }
            catch (ArgumentNullException)
            {
                lanzo = true;
            }
            Assert.True(lanzo);
        }
    }
}
