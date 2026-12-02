using ConviTEC.Estructuras;
using ConviTEC.Grado;
using ConviTEC.Logica;
using ConviTEC.Mensajeria;
using ConviTEC.Modelo;
using Xunit;

namespace ConviTEC.Tests
{
    // Flujo completo de "Realizar un pedido" con varias sedes conectadas por mensajes.
    public class GestorPedidosDistribuidosTests
    {
        private Grafo grafo;
        private SedeDePrueba liberia;
        private SedeDePrueba sanJose;
        private SedeDePrueba alajuela;

        public GestorPedidosDistribuidosTests()
        {
            grafo = RedDePrueba.CrearGrafo();
            BusMemoria bus = new BusMemoria();
            liberia = new SedeDePrueba(bus, "LIB", "Liberia", "Liberia (Sede)", grafo);
            sanJose = new SedeDePrueba(bus, "SJO", "San José", "San José (Sede)", grafo);
            alajuela = new SedeDePrueba(bus, "ALA", "Alajuela", "Alajuela (Sede)", grafo);
            liberia.Registrar(RedDePrueba.Cafe(), 20);
            liberia.Registrar(RedDePrueba.Agua(), 40);
            sanJose.Registrar(RedDePrueba.Leche(), 30);
            sanJose.Registrar(RedDePrueba.Cafe(), 50);
            alajuela.Registrar(RedDePrueba.Leche(), 18);
            liberia.Procesador.AnunciarInicio();
            sanJose.Procesador.AnunciarInicio();
            alajuela.Procesador.AnunciarInicio();
        }

        [Fact]
        public void PedidoSoloLocal_SeAceptaYQuedaPendiente()
        {
            ResultadoPedido resultado = liberia.Pedidos.RealizarPedido("Cañas", liberia.Linea("AGU01", 4));

            Assert.True(resultado.Aceptado);
            Assert.Equal(EstadoPedido.Pendiente, resultado.Pedido.Estado);
            Assert.Equal("LIB-0001", resultado.Pedido.Id);
            Assert.Equal(36, liberia.Sede.Inventario.Consultar("AGU01").Cantidad);
            Assert.Equal(1, liberia.Sede.Pedidos.CantidadPendientes);
            Assert.Equal(36, sanJose.Global.Consultar("AGU01").ObtenerCantidad("LIB"));
        }

        [Fact]
        public void PedidoConProductosDeOtraSede_SeConfirmaEnAmbas()
        {
            // Pedido registrado en Guanacaste con un producto que solo está en San José y Alajuela.
            ListaDinamica<DetallePedido> lineas = liberia.Linea("LEC01", 6);
            lineas.Agregar(new DetallePedido("CAF01", 25, 0));
            ResultadoPedido resultado = liberia.Pedidos.RealizarPedido("canas", lineas);

            Assert.True(resultado.Aceptado);
            Assert.Equal("Cañas", resultado.Pedido.CodigoDestino);
            Assert.Equal(24, sanJose.Sede.Inventario.Consultar("LEC01").Cantidad);
            Assert.Equal(45, sanJose.Sede.Inventario.Consultar("CAF01").Cantidad);
            Assert.Equal(0, liberia.Sede.Inventario.Consultar("CAF01").Cantidad);
            Assert.Equal(0, sanJose.Sede.Inventario.Consultar("LEC01").Reservada);
            Assert.True(resultado.Pedido.SedesParticipantes.BuscarIndice("SJO") >= 0);
            Assert.True(resultado.Pedido.SedesParticipantes.BuscarIndice("LIB") >= 0);
            // San José no guarda el pedido de Liberia: solo modificó su inventario.
            Assert.Equal(0, sanJose.Sede.Pedidos.CantidadHistorial);
        }

        [Fact]
        public void DestinoInalcanzable_CancelaElPedidoYLiberaTodasLasReservas()
        {
            ListaDinamica<DetallePedido> lineas = liberia.Linea("LEC01", 3);
            lineas.Agregar(new DetallePedido("AGU01", 2, 0));
            ResultadoPedido resultado = liberia.Pedidos.RealizarPedido("Cartago", lineas);

            Assert.False(resultado.Aceptado);
            Assert.Equal(EstadoPedido.Cancelado, resultado.Pedido.Estado);
            Assert.Contains("ruta", resultado.Pedido.Motivo);
            Assert.Equal(30, sanJose.Sede.Inventario.Consultar("LEC01").Cantidad);
            Assert.Equal(0, sanJose.Sede.Inventario.Consultar("LEC01").Reservada);
            Assert.Equal(40, liberia.Sede.Inventario.Consultar("AGU01").Cantidad);
            Assert.Equal(0, liberia.Sede.Inventario.Consultar("AGU01").Reservada);
            Assert.Equal(0, liberia.Sede.Pedidos.CantidadPendientes);
            Assert.Equal(1, liberia.Sede.Pedidos.CantidadHistorial);
        }

        [Fact]
        public void SinDisponibilidadEnLaRed_SeRechazaSinReservar()
        {
            ResultadoPedido resultado = liberia.Pedidos.RealizarPedido("Cañas", liberia.Linea("LEC01", 500));

            Assert.False(resultado.Aceptado);
            Assert.Equal(EstadoPedido.Cancelado, resultado.Pedido.Estado);
            Assert.Equal(0, sanJose.Sede.Inventario.Consultar("LEC01").Reservada);
        }

        [Fact]
        public void ProveedorRechaza_CancelaYLiberaLaParteQueSiSeReservo()
        {
            // La copia global de Liberia cree que Alajuela tiene 18, pero alguien ya las vendió.
            alajuela.Sede.Inventario.Descontar("LEC01", 18);
            ResultadoPedido resultado = liberia.Pedidos.RealizarPedido("Cañas", liberia.Linea("LEC01", 40));

            Assert.False(resultado.Aceptado);
            Assert.Equal(0, sanJose.Sede.Inventario.Consultar("LEC01").Reservada);
            Assert.Equal(30, sanJose.Sede.Inventario.Consultar("LEC01").Cantidad);
        }

        [Fact]
        public void EntradasInvalidas_SeRechazanConExplicacion()
        {
            Assert.False(liberia.Pedidos.RealizarPedido("Marte", liberia.Linea("AGU01", 1)).Aceptado);
            Assert.False(liberia.Pedidos.RealizarPedido("", liberia.Linea("AGU01", 1)).Aceptado);
            Assert.False(liberia.Pedidos.RealizarPedido("Cañas", liberia.Linea("AGU01", 0)).Aceptado);
            Assert.False(liberia.Pedidos.RealizarPedido("Cañas", liberia.Linea("NOEXISTE", 1)).Aceptado);
            Assert.False(liberia.Pedidos.RealizarPedido("Cañas", new ListaDinamica<DetallePedido>()).Aceptado);
            Assert.Equal(40, liberia.Sede.Inventario.Consultar("AGU01").Cantidad);
        }

        [Fact]
        public void SinMensajeria_SoloSePuedenUsarProductosLocales()
        {
            SedeLocal sola = new SedeLocal(new Sede("LIB", "Liberia"));
            sola.Inventario.RegistrarProducto(RedDePrueba.Agua(), 10);
            InventarioGlobal global = new InventarioGlobal();
            global.ActualizarDesdeInventario("LIB", sola.Inventario);
            global.ActualizarExistencia(RedDePrueba.Leche(), "SJO", 30);
            GestorPedidosDistribuidos gestor = new GestorPedidosDistribuidos(sola, global, grafo, "Liberia (Sede)", null, null, 500);

            Assert.True(gestor.RealizarPedido("Cañas", liberia.Linea("AGU01", 2)).Aceptado);
            ResultadoPedido conLeche = gestor.RealizarPedido("Cañas", liberia.Linea("LEC01", 2));
            Assert.False(conLeche.Aceptado);
            Assert.Contains("mensajería", conLeche.Mensaje);
        }

        [Fact]
        public void IdsDePedido_NoSeRepitenAunqueHayaRechazos()
        {
            ResultadoPedido primero = liberia.Pedidos.RealizarPedido("Cañas", liberia.Linea("AGU01", 1));
            ResultadoPedido rechazado = liberia.Pedidos.RealizarPedido("Cartago", liberia.Linea("AGU01", 1));
            ResultadoPedido tercero = liberia.Pedidos.RealizarPedido("Cañas", liberia.Linea("AGU01", 1));

            Assert.Equal("LIB-0001", primero.Pedido.Id);
            Assert.Equal("LIB-0002", rechazado.Pedido.Id);
            Assert.Equal("LIB-0003", tercero.Pedido.Id);
        }
    }
}
