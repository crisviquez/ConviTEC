using System;
using ConviTEC.Estructuras;
using Xunit;

namespace ConviTEC.Tests
{
    public class ListaDinamicaCasosTests
    {
        [Fact]
        public void EliminarEn_QuitaElementoYCorreLosDemas()
        {
            ListaDinamica<int> lista = new ListaDinamica<int>();
            lista.Agregar(1);
            lista.Agregar(2);
            lista.Agregar(3);

            lista.EliminarEn(1);

            Assert.Equal(2, lista.Cantidad);
            Assert.Equal(1, lista.Obtener(0));
            Assert.Equal(3, lista.Obtener(1));
        }

        [Fact]
        public void EliminarEn_ListaVacia_LanzaError()
        {
            ListaDinamica<int> lista = new ListaDinamica<int>();
            bool lanzo = false;
            try
            {
                lista.EliminarEn(0);
            }
            catch (ArgumentOutOfRangeException)
            {
                lanzo = true;
            }
            Assert.True(lanzo);
        }

        [Fact]
        public void BuscarIndice_ExistenteInexistenteYDuplicado()
        {
            ListaDinamica<string> lista = new ListaDinamica<string>();
            lista.Agregar("A");
            lista.Agregar("B");
            lista.Agregar("A");

            Assert.Equal(0, lista.BuscarIndice("A"));
            Assert.Equal(1, lista.BuscarIndice("B"));
            Assert.Equal(-1, lista.BuscarIndice("Z"));
        }

        [Fact]
        public void Establecer_IndiceInvalido_LanzaError()
        {
            ListaDinamica<int> lista = new ListaDinamica<int>();
            lista.Agregar(1);
            bool lanzo = false;
            try
            {
                lista.Establecer(5, 9);
            }
            catch (ArgumentOutOfRangeException)
            {
                lanzo = true;
            }
            Assert.True(lanzo);
            Assert.Equal(1, lista.Obtener(0));
        }
    }
}