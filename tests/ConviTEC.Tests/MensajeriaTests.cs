using System;
using ConviTEC.Estructuras;
using ConviTEC.Grado;
using ConviTEC.Mensajeria;
using ConviTEC.Modelo;
using Xunit;

namespace ConviTEC.Tests
{
    // Comunicación entre sedes por paso de mensajes (bus en memoria, mismo formato JSON que la red).
    public class MensajeriaTests
    {
        private BusMemoria bus;
        private SedeDePrueba liberia;
        private SedeDePrueba sanJose;
        private SedeDePrueba alajuela;

        public MensajeriaTests()
        {
            Grafo grafo = RedDePrueba.CrearGrafo();
            bus = new BusMemoria();
            liberia = new SedeDePrueba(bus, "LIB", "Liberia", "Liberia (Sede)", grafo);
            sanJose = new SedeDePrueba(bus, "SJO", "San José", "San José (Sede)", grafo);
            alajuela = new SedeDePrueba(bus, "ALA", "Alajuela", "Alajuela (Sede)", grafo);
            liberia.Registrar(RedDePrueba.Cafe(), 20);
            sanJose.Registrar(RedDePrueba.Leche(), 30);
            sanJose.Registrar(RedDePrueba.Cafe(), 50);
            alajuela.Registrar(RedDePrueba.Leche(), 18);
        }

        private ListaDinamica<SolicitudReservaMensaje> Solicitud(string idPedido, string proveedor, string codigo, int cantidad)
        {
            ListaDinamica<DetallePedido> detalles = new ListaDinamica<DetallePedido>();
            detalles.Agregar(new DetallePedido(codigo, cantidad, 1250m));
            SolicitudReservaMensaje solicitud = new SolicitudReservaMensaje();
            solicitud.IdPedido = idPedido;
            solicitud.CodigoSedeSolicitante = "LIB";
            solicitud.CodigoSedeProveedor = proveedor;
            solicitud.Detalles = ConversorDetalles.A_Mensajes(detalles);
            ListaDinamica<SolicitudReservaMensaje> lista = new ListaDinamica<SolicitudReservaMensaje>();
            lista.Agregar(solicitud);
            return lista;
        }

        [Fact]
        public void AnunciarInicio_LasDemasSedesRecibenElInventario()
        {
            liberia.Procesador.AnunciarInicio();
            sanJose.Procesador.AnunciarInicio();

            ProductoGlobal leche = liberia.Global.Consultar("LEC01");
            Assert.NotNull(leche);
            Assert.Equal(30, leche.ObtenerCantidad("SJO"));
            Assert.Equal(20, sanJose.Global.Consultar("CAF01").ObtenerCantidad("LIB"));
            // Alajuela también pidió sincronización a todas cuando San José arrancó.
            Assert.Equal(30, alajuela.Global.Consultar("LEC01").ObtenerCantidad("SJO"));
        }

        [Fact]
        public void ReservaAceptadaYConfirmada_DescuentaSoloEnLaSedeProveedora()
        {
            liberia.Coordinador.Iniciar("LIB-0001", Solicitud("LIB-0001", "SJO", "LEC01", 5));
            ResultadoReservaDistribuida resultado = liberia.Coordinador.EsperarRespuestas("LIB-0001", 500);

            Assert.True(resultado.TodasAceptadas);
            Assert.Equal(5, sanJose.Sede.Inventario.Consultar("LEC01").Reservada);
            // La sincronización llega a las demás con lo disponible (30 - 5).
            Assert.Equal(25, liberia.Global.Consultar("LEC01").ObtenerCantidad("SJO"));

            liberia.Coordinador.Confirmar("LIB-0001");
            Assert.Equal(25, sanJose.Sede.Inventario.Consultar("LEC01").Cantidad);
            Assert.Equal(0, sanJose.Sede.Inventario.Consultar("LEC01").Reservada);
            Assert.Null(liberia.Sede.Inventario.Consultar("LEC01"));
        }

        [Fact]
        public void ReservaCancelada_LiberaLasUnidades()
        {
            liberia.Coordinador.Iniciar("LIB-0002", Solicitud("LIB-0002", "SJO", "LEC01", 5));
            liberia.Coordinador.EsperarRespuestas("LIB-0002", 500);
            liberia.Coordinador.Cancelar("LIB-0002", "Sin ruta");

            Assert.Equal(30, sanJose.Sede.Inventario.Consultar("LEC01").Cantidad);
            Assert.Equal(0, sanJose.Sede.Inventario.Consultar("LEC01").Reservada);
            Assert.Equal(30, liberia.Global.Consultar("LEC01").ObtenerCantidad("SJO"));
        }

        [Fact]
        public void ReservaRechazada_SinDisponibilidad_NoReservaNada()
        {
            liberia.Coordinador.Iniciar("LIB-0003", Solicitud("LIB-0003", "ALA", "LEC01", 100));
            ResultadoReservaDistribuida resultado = liberia.Coordinador.EsperarRespuestas("LIB-0003", 500);

            Assert.False(resultado.TodasAceptadas);
            Assert.False(resultado.TiempoAgotado);
            Assert.Contains("ALA", resultado.Motivo);
            Assert.Equal(0, alajuela.Sede.Inventario.Consultar("LEC01").Reservada);
        }

        [Fact]
        public void ReservaDeProductoInexistente_SeRechaza()
        {
            liberia.Coordinador.Iniciar("LIB-0004", Solicitud("LIB-0004", "ALA", "NOEXISTE", 1));
            ResultadoReservaDistribuida resultado = liberia.Coordinador.EsperarRespuestas("LIB-0004", 500);

            Assert.False(resultado.TodasAceptadas);
        }

        [Fact]
        public void SedeApagada_SeAgotaElTiempoYNoSeConfirma()
        {
            sanJose.Transporte.Apagar();
            liberia.Coordinador.Iniciar("LIB-0005", Solicitud("LIB-0005", "SJO", "LEC01", 5));
            ResultadoReservaDistribuida resultado = liberia.Coordinador.EsperarRespuestas("LIB-0005", 200);

            Assert.False(resultado.TodasAceptadas);
            Assert.True(resultado.TiempoAgotado);
            Assert.Contains("SJO", resultado.Motivo);
        }

        [Fact]
        public void RespuestaTardia_DePedidoYaCancelado_SeCancelaEnElProveedor()
        {
            // San José reserva, pero su respuesta se pierde (Liberia está apagada).
            liberia.Transporte.Apagar();
            liberia.Coordinador.Iniciar("LIB-0006", Solicitud("LIB-0006", "SJO", "LEC01", 5));
            Assert.Equal(5, sanJose.Sede.Inventario.Consultar("LEC01").Reservada);

            ResultadoReservaDistribuida resultado = liberia.Coordinador.EsperarRespuestas("LIB-0006", 100);
            Assert.True(resultado.TiempoAgotado);
            liberia.Coordinador.Cancelar("LIB-0006", "Tiempo agotado");

            // Llega la respuesta tardía: el coordinador manda a liberar la reserva.
            liberia.Transporte.Encender();
            RespuestaReservaMensaje tardia = new RespuestaReservaMensaje();
            tardia.IdPedido = "LIB-0006";
            tardia.CodigoSedeProveedor = "SJO";
            tardia.CodigoSedeSolicitante = "LIB";
            tardia.Aceptada = true;
            tardia.Detalles = Solicitud("LIB-0006", "SJO", "LEC01", 5).Obtener(0).Detalles;
            sanJose.Transporte.Publicar(TiposMensaje.RespuestaReserva, tardia, "LIB");

            Assert.Equal(0, sanJose.Sede.Inventario.Consultar("LEC01").Reservada);
        }

        [Fact]
        public void Coordinador_PedidoRepetido_LanzaExcepcion()
        {
            liberia.Coordinador.Iniciar("LIB-0007", Solicitud("LIB-0007", "SJO", "LEC01", 1));
            bool lanzo = false;
            try
            {
                liberia.Coordinador.Iniciar("LIB-0007", Solicitud("LIB-0007", "SJO", "LEC01", 1));
            }
            catch (InvalidOperationException)
            {
                lanzo = true;
            }
            Assert.True(lanzo);
        }

        [Fact]
        public void Procesar_TipoDesconocido_LanzaExcepcion()
        {
            Mensaje mensaje = new Mensaje();
            mensaje.Tipo = "Inventado";
            mensaje.Contenido = "{}";
            bool lanzo = false;
            try
            {
                liberia.Procesador.Procesar(mensaje);
            }
            catch (InvalidOperationException)
            {
                lanzo = true;
            }
            Assert.True(lanzo);
        }

        [Fact]
        public void Sincronizacion_DeLaPropiaSede_SeIgnora()
        {
            SincronizarInventarioMensaje falso = new SincronizarInventarioMensaje();
            falso.CodigoSede = "LIB";
            falso.CodigoProducto = "CAF01";
            falso.Nombre = "Café";
            falso.Disponible = 999;
            sanJose.Transporte.Publicar(TiposMensaje.SincronizarInventario, falso, "LIB");

            Assert.Equal(20, liberia.Global.Consultar("CAF01").ObtenerCantidad("LIB"));
        }

        [Fact]
        public void ConversorDetalles_IdaYVuelta_ConservaLosDatos()
        {
            ListaDinamica<DetallePedido> detalles = new ListaDinamica<DetallePedido>();
            detalles.Agregar(new DetallePedido("CAF01", 3, 3500m));
            ListaDinamica<DetallePedido> vuelta = ConversorDetalles.A_Detalles(ConversorDetalles.A_Mensajes(detalles));

            Assert.Equal(1, vuelta.Cantidad);
            Assert.Equal("CAF01", vuelta.Obtener(0).CodigoProducto);
            Assert.Equal(3, vuelta.Obtener(0).Cantidad);
            Assert.Equal(3500m, vuelta.Obtener(0).PrecioUnitario);
            Assert.Equal(0, ConversorDetalles.A_Detalles(null).Cantidad);
        }
    }
}
