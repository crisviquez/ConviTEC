using System;
using ConviTEC.Estructuras;
using ConviTEC.Logica;
using ConviTEC.Modelo;
using Xunit;

namespace ConviTEC.Tests
{
    public class AsignadorProveedoresTests
    {
        private InventarioLocal local;
        private InventarioGlobal global;
        private AsignadorProveedores asignador;

        public AsignadorProveedoresTests()
        {
            local = new InventarioLocal();
            local.RegistrarProducto(RedDePrueba.Cafe(), 20);
            global = new InventarioGlobal();
            global.ActualizarDesdeInventario("LIB", local);
            global.ActualizarExistencia(RedDePrueba.Cafe(), "SJO", 50);
            global.ActualizarExistencia(RedDePrueba.Cafe(), "ALA", 12);
            global.ActualizarExistencia(RedDePrueba.Leche(), "ALA", 18);
            global.ActualizarExistencia(RedDePrueba.Leche(), "SJO", 30);
            asignador = new AsignadorProveedores("LIB", local, global);
        }

        private ListaDinamica<DetallePedido> Lineas(string codigo, int cantidad)
        {
            ListaDinamica<DetallePedido> lineas = new ListaDinamica<DetallePedido>();
            lineas.Agregar(new DetallePedido(codigo, cantidad, 0));
            return lineas;
        }

        [Fact]
        public void Asignar_AlcanzaEnLaSedeLocal_NoUsaOtrasSedes()
        {
            AsignacionProveedores asignacion = asignador.Asignar(asignador.NormalizarSolicitud(Lineas("CAF01", 5)));

            Assert.True(asignacion.Completa);
            Assert.Equal(1, asignacion.Sedes.Cantidad);
            Assert.Equal("LIB", asignacion.Sedes.Obtener(0));
        }

        [Fact]
        public void Asignar_NoAlcanzaLocal_CompletaConLaSedeQueMasTiene()
        {
            AsignacionProveedores asignacion = asignador.Asignar(asignador.NormalizarSolicitud(Lineas("CAF01", 25)));

            Assert.True(asignacion.Completa);
            Assert.Equal(20, asignacion.ObtenerDetallesDe("LIB").Obtener(0).Cantidad);
            Assert.Equal(5, asignacion.ObtenerDetallesDe("SJO").Obtener(0).Cantidad);
            Assert.Equal(0, asignacion.ObtenerDetallesDe("ALA").Cantidad);
        }

        [Fact]
        public void Asignar_ProductoQueLaSedeNoTiene_SePideAOtraSede()
        {
            AsignacionProveedores asignacion = asignador.Asignar(asignador.NormalizarSolicitud(Lineas("LEC01", 40)));

            Assert.True(asignacion.Completa);
            Assert.Equal(30, asignacion.ObtenerDetallesDe("SJO").Obtener(0).Cantidad);
            Assert.Equal(10, asignacion.ObtenerDetallesDe("ALA").Obtener(0).Cantidad);
        }

        [Fact]
        public void Asignar_NoAlcanzaEnTodaLaRed_QuedaIncompletaConMotivo()
        {
            AsignacionProveedores asignacion = asignador.Asignar(asignador.NormalizarSolicitud(Lineas("LEC01", 100)));

            Assert.False(asignacion.Completa);
            Assert.Contains("LEC01", asignacion.Motivo);
        }

        [Fact]
        public void NormalizarSolicitud_ProductosRepetidos_SeUnenYTomanElPrecioDelCatalogo()
        {
            ListaDinamica<DetallePedido> lineas = Lineas("CAF01", 2);
            lineas.Agregar(new DetallePedido("CAF01", 3, 0));
            lineas.Agregar(new DetallePedido("LEC01", 1, 0));

            ListaDinamica<DetallePedido> resultado = asignador.NormalizarSolicitud(lineas);

            Assert.Equal(2, resultado.Cantidad);
            Assert.Equal(5, resultado.Obtener(0).Cantidad);
            Assert.Equal(3500m, resultado.Obtener(0).PrecioUnitario);
            Assert.Equal(1250m, resultado.Obtener(1).PrecioUnitario);
        }

        [Fact]
        public void NormalizarSolicitud_Vacia_LanzaExcepcion()
        {
            bool lanzo = false;
            try
            {
                asignador.NormalizarSolicitud(new ListaDinamica<DetallePedido>());
            }
            catch (ArgumentException)
            {
                lanzo = true;
            }
            Assert.True(lanzo);
        }

        [Fact]
        public void NormalizarSolicitud_CantidadCero_LanzaExcepcion()
        {
            bool lanzo = false;
            try
            {
                asignador.NormalizarSolicitud(Lineas("CAF01", 0));
            }
            catch (ArgumentException)
            {
                lanzo = true;
            }
            Assert.True(lanzo);
        }

        [Fact]
        public void NormalizarSolicitud_ProductoInexistente_LanzaExcepcion()
        {
            bool lanzo = false;
            try
            {
                asignador.NormalizarSolicitud(Lineas("NOEXISTE", 1));
            }
            catch (ArgumentException)
            {
                lanzo = true;
            }
            Assert.True(lanzo);
        }
    }
}
