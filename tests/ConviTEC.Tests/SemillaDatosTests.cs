using System;
using System.IO;
using ConviTEC.Logica;
using ConviTEC.Modelo;
using ConviTEC.Persistencia;
using Xunit;

namespace ConviTEC.Tests
{
    public class SemillaDatosTests
    {
        private string CrearCarpetaTemporal()
        {
            return Path.Combine(Path.GetTempPath(), "convitec_" + Guid.NewGuid().ToString());
        }

        private void BorrarCarpeta(string carpeta)
        {
            if (Directory.Exists(carpeta) == true)
            {
                Directory.Delete(carpeta, true);
            }
        }

        private string FilaCafe(int cantidad)
        {
            return "[{\"Codigo\":\"CAF01\",\"Nombre\":\"Cafe\",\"Descripcion\":\"d\",\"Categoria\":\"c\",\"Precio\":1,\"Cantidad\":" + cantidad + ",\"Reservada\":0}]";
        }

        [Fact]
        public void SembrarInventario_SedeSinDatos_CopiaYSePuedeCargar()
        {
            string raiz = CrearCarpetaTemporal();
            try
            {
                string carpetaSede = Path.Combine(raiz, "data", "LIB");
                string carpetaEjemplo = Path.Combine(raiz, "ejemplo", "LIB");
                ArchivoJson.Escribir(Path.Combine(carpetaEjemplo, "inventario.json"), FilaCafe(20));

                bool copio = SemillaDatos.SembrarInventario(carpetaSede, carpetaEjemplo);

                Assert.True(copio);
                InventarioLocal inventario = new AlmacenSede(carpetaSede).CargarInventario();
                Assert.Equal(20, inventario.Consultar("CAF01").Cantidad);
            }
            finally
            {
                BorrarCarpeta(raiz);
            }
        }

        [Fact]
        public void SembrarInventario_SedeConDatos_NoSobrescribe()
        {
            string raiz = CrearCarpetaTemporal();
            try
            {
                string carpetaSede = Path.Combine(raiz, "data", "LIB");
                string carpetaEjemplo = Path.Combine(raiz, "ejemplo", "LIB");
                ArchivoJson.Escribir(Path.Combine(carpetaEjemplo, "inventario.json"), FilaCafe(20));
                ArchivoJson.Escribir(Path.Combine(carpetaSede, "inventario.json"), FilaCafe(3));

                bool copio = SemillaDatos.SembrarInventario(carpetaSede, carpetaEjemplo);

                Assert.False(copio);
                InventarioLocal inventario = new AlmacenSede(carpetaSede).CargarInventario();
                Assert.Equal(3, inventario.Consultar("CAF01").Cantidad);
            }
            finally
            {
                BorrarCarpeta(raiz);
            }
        }

        [Fact]
        public void SembrarInventario_SinArchivoDeEjemplo_DevuelveFalse()
        {
            string raiz = CrearCarpetaTemporal();
            try
            {
                string carpetaSede = Path.Combine(raiz, "data", "LIB");
                string carpetaEjemplo = Path.Combine(raiz, "ejemplo", "LIB");

                Assert.False(SemillaDatos.SembrarInventario(carpetaSede, carpetaEjemplo));
                Assert.Equal(0, new AlmacenSede(carpetaSede).CargarInventario().CantidadProductos);
            }
            finally
            {
                BorrarCarpeta(raiz);
            }
        }

        [Fact]
        public void SembrarInventario_CarpetasVacias_LanzaError()
        {
            bool lanzoSede = false;
            bool lanzoEjemplo = false;
            try
            {
                SemillaDatos.SembrarInventario("", "ejemplo");
            }
            catch (ArgumentException)
            {
                lanzoSede = true;
            }
            try
            {
                SemillaDatos.SembrarInventario("data", null);
            }
            catch (ArgumentException)
            {
                lanzoEjemplo = true;
            }
            Assert.True(lanzoSede);
            Assert.True(lanzoEjemplo);
        }
    }
}
