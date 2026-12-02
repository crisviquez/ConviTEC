using System;
using ConviTEC.Grado;
using ConviTEC.Logica;
using ConviTEC.Modelo;
using Xunit;

namespace ConviTEC.Tests
{
    public class GestorRecorridosTests
    {
        private SedeLocal CrearSedeConPedidos()
        {
            SedeLocal sede = new SedeLocal(new Sede("SJO", "San José"));
            sede.Pedidos.Agregar(RedDePrueba.CrearPedido("SJO-0001", "SJO", "Cartago", 6500m));
            sede.Pedidos.Agregar(RedDePrueba.CrearPedido("SJO-0002", "SJO", "Heredia", 2000m));
            sede.Pedidos.Agregar(RedDePrueba.CrearPedido("SJO-0003", "SJO", "Cartago", 1000m));
            return sede;
        }

        private GestorRecorridos CrearGestor(SedeLocal sede)
        {
            return new GestorRecorridos(sede, RedDePrueba.CrearGrafo(), "San José (Sede)", null);
        }

        [Fact]
        public void RecorridoCompleto_EntregaTodoRegistraVentasYTiempoTotal()
        {
            SedeLocal sede = CrearSedeConPedidos();
            GestorRecorridos gestor = CrearGestor(sede);

            RecorridoEntrega recorrido = gestor.IniciarRecorrido(new DateTime(2026, 11, 25, 9, 0, 0));
            Assert.Equal(GestorRecorridos.SalidaManana, recorrido.Salida);

            ParadaRealizada primera = gestor.EntregarSiguiente(DateTime.Now);
            Assert.Equal("Heredia", primera.Destino);
            Assert.Equal(20, primera.MinutosAcumulados);
            Assert.Equal("Heredia", gestor.UbicacionActual);

            ParadaRealizada segunda = gestor.EntregarSiguiente(DateTime.Now);
            Assert.Equal("Cartago", segunda.Destino);
            Assert.Equal(2, segunda.IdsPedidos.Cantidad);
            Assert.Equal(85, segunda.MinutosAcumulados);

            Assert.Equal(EstadoRecorrido.Finalizado, recorrido.Estado);
            Assert.Equal(85, recorrido.TiempoTotal);
            Assert.Null(gestor.RecorridoActual);
            Assert.Equal("San José (Sede)", gestor.UbicacionActual);

            Assert.Equal(0, sede.Pedidos.CantidadPendientes);
            Assert.Equal(3, sede.Ventas.Cantidad);
            Assert.Equal(85, sede.Pedidos.Buscar("SJO-0001").TiempoTraslado);
            Assert.Equal(20, sede.Pedidos.Buscar("SJO-0002").TiempoTraslado);
            Assert.Equal("SJO-0001", sede.Ventas.ObtenerTodas().Obtener(1).IdPedido);
        }

        [Fact]
        public void PeoresPedidos_UsanElTiempoDelRecorrido()
        {
            SedeLocal sede = CrearSedeConPedidos();
            GestorRecorridos gestor = CrearGestor(sede);
            gestor.IniciarRecorrido(DateTime.Now);
            gestor.EntregarSiguiente(DateTime.Now);
            gestor.EntregarSiguiente(DateTime.Now);

            // SJO-0003: 1000 / 85 es el peor rendimiento.
            Assert.Equal("SJO-0003", sede.Estadisticas.PeoresPedidos(1).Obtener(0).Pedido.Id);
        }

        [Fact]
        public void IniciarRecorrido_SinPendientes_LanzaExcepcion()
        {
            SedeLocal sede = new SedeLocal(new Sede("SJO", "San José"));
            GestorRecorridos gestor = CrearGestor(sede);
            bool lanzo = false;
            try
            {
                gestor.IniciarRecorrido(DateTime.Now);
            }
            catch (InvalidOperationException)
            {
                lanzo = true;
            }
            Assert.True(lanzo);
        }

        [Fact]
        public void IniciarRecorrido_DosVeces_LanzaExcepcion()
        {
            GestorRecorridos gestor = CrearGestor(CrearSedeConPedidos());
            gestor.IniciarRecorrido(DateTime.Now);
            bool lanzo = false;
            try
            {
                gestor.IniciarRecorrido(DateTime.Now);
            }
            catch (InvalidOperationException)
            {
                lanzo = true;
            }
            Assert.True(lanzo);
        }

        [Fact]
        public void EntregarSiguiente_SinRecorrido_LanzaExcepcion()
        {
            GestorRecorridos gestor = CrearGestor(CrearSedeConPedidos());
            bool lanzo = false;
            try
            {
                gestor.EntregarSiguiente(DateTime.Now);
            }
            catch (InvalidOperationException)
            {
                lanzo = true;
            }
            Assert.True(lanzo);
        }

        [Fact]
        public void FinalizarRecorrido_DejaLosPendientesParaLaSiguienteSalida()
        {
            SedeLocal sede = CrearSedeConPedidos();
            GestorRecorridos gestor = CrearGestor(sede);
            gestor.IniciarRecorrido(DateTime.Now);
            gestor.EntregarSiguiente(DateTime.Now);
            RecorridoEntrega recorrido = gestor.FinalizarRecorrido(DateTime.Now);

            Assert.Equal(EstadoRecorrido.Finalizado, recorrido.Estado);
            Assert.Equal(2, sede.Pedidos.CantidadPendientes);
            Assert.Equal(1, gestor.ObtenerRecorridos().Cantidad);
        }

        [Fact]
        public void ProximaSalida_SegunLaHora()
        {
            Assert.Equal("11:00", GestorRecorridos.ProximaSalida(new DateTime(2026, 1, 1, 8, 30, 0)));
            Assert.Equal("15:00", GestorRecorridos.ProximaSalida(new DateTime(2026, 1, 1, 11, 30, 0)));
            Assert.Equal("11:00 (mañana)", GestorRecorridos.ProximaSalida(new DateTime(2026, 1, 1, 16, 0, 0)));
        }

        [Fact]
        public void PlanCompleto_NoEntregaNada()
        {
            SedeLocal sede = CrearSedeConPedidos();
            GestorRecorridos gestor = CrearGestor(sede);
            ResultadoPlanEntrega plan = gestor.PlanCompleto();

            Assert.Equal(85, plan.TiempoTotal);
            Assert.Equal(3, sede.Pedidos.CantidadPendientes);
        }
    }
}
